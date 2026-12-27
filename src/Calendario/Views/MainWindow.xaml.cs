using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;
using Calendario.Helpers;
using Calendario.Models;
using Calendario.Services;

namespace Calendario.Views;

public partial class MainWindow : Window
{
    #region Constants

    private const string RepositoryUrl =
        "https://github.com/ClaudioTilbe/TU-REPOSITORIO";

    #endregion

    #region Fields

    private DateTime _selectedDate = DateTime.Today;

    private readonly Dictionary<DateTime, string> _entries = new();

    private readonly FileService _fileService = new();

    private readonly ImportService _importService = new();

    private readonly SearchService _searchService = new();

    private CancellationTokenSource? _searchCancellation;

    private bool _isImporting;

    private bool _isSearching;

    private bool _isSearchVisible;

    #endregion

    #region Initialization

    public MainWindow()
    {
        InitializeComponent();

        RegisterEvents();

        InitializeCalendar();

        // Synchronize the theme switch with the active theme.

        Toolbar.SetDarkMode(ThemeService.IsDarkMode);
    }

    private void RegisterEvents()
    {
        // Calendar events.

        MonthlyCalendar.DateSelected += OnDateSelected;

        Today.TodayRequested += OnTodayRequested;

        NoteEditor.ContentChanged += OnContentChanged;

        // Toolbar events.

        Toolbar.SearchRequested += OnSearchRequested;

        Toolbar.SignaturesRequested += OnSignaturesRequested;

        Toolbar.ThemeChangeRequested += OnThemeChangeRequested;

        Toolbar.ImportRequested += OnImportRequested;

        Toolbar.AboutRequested += OnAboutRequested;

        // Search events.

        SearchPanel.SearchRequested += OnSearchExecuteRequested;

        SearchPanel.CancelRequested += OnSearchCancelRequested;

        SearchPanel.CloseRequested += OnSearchCloseRequested;

        SearchPanel.ResultSelected += OnSearchResultSelected;

        // Window events.

        Closing += OnWindowClosing;
    }

    private void InitializeCalendar()
    {
        _selectedDate = DateTime.Today;

        MonthlyCalendar.SelectDate(_selectedDate);

        DayHeader.SetDate(_selectedDate);

        LoadEntry(_selectedDate);

        StatusBar.SetStatus("Listo");
    }

    #endregion

    #region Calendar Navigation

    private void OnDateSelected(
        object? sender,
        DateTime date)
    {
        _selectedDate = date.Date;

        DayHeader.SetDate(_selectedDate);

        LoadEntry(_selectedDate);

        // Restore editor focus after calendar interaction.

        RestoreEditorFocus();
    }

    private void OnTodayRequested(
        object? sender,
        EventArgs e)
    {
        if (_isSearchVisible)
            CloseSearch();

        if (_selectedDate == DateTime.Today)
        {
            MonthlyCalendar.SelectDate(DateTime.Today);

            RestoreEditorFocus();

            return;
        }

        MonthlyCalendar.SelectDate(DateTime.Today);
    }

    #endregion

    #region Focus Management

    private void RestoreEditorFocus()
    {
        if (_isImporting || _isSearchVisible)
            return;

        // Wait until WPF finishes processing calendar events.

        Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            new Action(() =>
            {
                // Check the current application state again.

                if (_isImporting ||
                    _isSearchVisible ||
                    !IsActive ||
                    !NoteEditor.IsVisible ||
                    !NoteEditor.IsEnabled ||
                    NoteEditor.IsReadOnly)
                {
                    return;
                }

                NoteEditor.FocusEditor();
            }));
    }

    #endregion

    #region Note Editor

    private void OnContentChanged(
        object? sender,
        string content)
    {
        _entries[_selectedDate] = content;

        StatusBar.SetStatus("Cambios en memoria");
    }

    private void LoadEntry(DateTime date)
    {
        try
        {
            // Check for temporary changes in memory.

            if (_entries.TryGetValue(
                date.Date,
                out string? content))
            {
                NoteEditor.SetText(content);

                return;
            }

            // Read the stored text file.

            content = _fileService.ReadEntry(date);

            NoteEditor.SetText(content);
        }
        catch (Exception ex)
        {
            NoteEditor.SetText(string.Empty);

            StatusBar.SetStatus(
                $"Error de lectura: {ex.Message}");
        }
    }

    #endregion

    #region Search

    private void OnSearchRequested(
        object? sender,
        EventArgs e)
    {
        if (_isImporting)
            return;

        if (_isSearchVisible)
        {
            CloseSearch();

            return;
        }

        OpenSearch();
    }

    private void OpenSearch()
    {
        _isSearchVisible = true;

        NoteEditor.Visibility = Visibility.Collapsed;

        SearchPanel.Visibility = Visibility.Visible;

        SearchPanel.FocusSearch();

        StatusBar.SetStatus("Modo búsqueda");
    }

    private void CloseSearch()
    {
        _searchCancellation?.Cancel();

        _isSearchVisible = false;

        SearchPanel.Visibility = Visibility.Collapsed;

        NoteEditor.Visibility = Visibility.Visible;

        StatusBar.HideSearchProgress();

        StatusBar.SetStatus("Listo");

        // Restore editor focus.

        RestoreEditorFocus();
    }

    private async void OnSearchExecuteRequested(
        object? sender,
        SearchRequest request)
    {
        if (_isSearching || _isImporting)
            return;

        _isSearching = true;

        CancellationTokenSource cancellation = new();

        _searchCancellation = cancellation;

        Toolbar.SetImportEnabled(false);

        SearchPanel.BeginSearch(
            request.Query,
            request.AllowPartialMatch);

        StatusBar.BeginSearch();

        try
        {
            // Create a snapshot of unsaved entries.

            Dictionary<DateTime, string> pendingEntries =
                new(_entries);

            // Dispatch progress updates to the UI thread.

            var progress = new Progress<SearchProgress>(
                value =>
                {
                    if (!_isSearchVisible ||
                        !_isSearching ||
                        !ReferenceEquals(
                            _searchCancellation,
                            cancellation) ||
                        cancellation.IsCancellationRequested)
                    {
                        return;
                    }

                    SearchPanel.UpdateProgress(value);

                    StatusBar.UpdateSearchProgress(value);
                });

            // Execute search using the selected search mode.

            SearchResponse response =
                await _searchService.SearchAsync(
                    request.Query,
                    pendingEntries,
                    progress,
                    cancellation.Token,
                    request.AllowPartialMatch);

            cancellation.Token.ThrowIfCancellationRequested();

            // Display results.

            if (_isSearchVisible)
            {
                SearchPanel.ShowResults(response);

                StatusBar.CompleteSearch(response);
            }
        }
        catch (OperationCanceledException)
        {
            SearchPanel.ShowCancelled();

            if (_isSearchVisible)
            {
                StatusBar.SetStatus(
                    "Búsqueda cancelada");
            }
        }
        catch (Exception ex)
        {
            SearchPanel.ShowError(ex.Message);

            if (_isSearchVisible)
            {
                StatusBar.SetStatus(
                    "Error de búsqueda");
            }
        }
        finally
        {
            _isSearching = false;

            _searchCancellation = null;

            cancellation.Dispose();

            SearchPanel.EndSearch();

            Toolbar.SetImportEnabled(true);

            StatusBar.HideSearchProgress();
        }
    }

    private void OnSearchCancelRequested(
        object? sender,
        EventArgs e)
    {
        if (!_isSearching)
            return;

        _searchCancellation?.Cancel();

        StatusBar.SetStatus(
            "Cancelando búsqueda...");
    }

    private void OnSearchCloseRequested(
        object? sender,
        EventArgs e)
    {
        CloseSearch();
    }

    private void OnSearchResultSelected(
        object? sender,
        SearchResult result)
    {
        CloseSearch();

        DateTime date = result.Date.Date;

        // Navigate to the selected search result.

        if (_selectedDate != date)
        {
            MonthlyCalendar.SelectDate(date);
        }
        else
        {
            // Refresh the calendar when the date is already selected.

            MonthlyCalendar.SelectDate(date);

            LoadEntry(date);
        }

        StatusBar.SetStatus(
            $"Anotación del {date:dd/MM/yyyy}");
    }

    #endregion

    #region Signatures

    private void OnSignaturesRequested(
        object? sender,
        EventArgs e)
    {
        // Open the signature management window.

        SignaturesWindow window = new()
        {
            Owner = this
        };

        window.ShowDialog();

        RestoreEditorFocus();
    }

    #endregion

    #region Themes

    private void OnThemeChangeRequested(
        object? sender,
        bool darkMode)
    {
        // Apply the selected application theme.

        ThemeService.ApplyTheme(darkMode);
    }

    #endregion

    #region About

    private void OnAboutRequested(
        object? sender,
        EventArgs e)
    {
        AboutWindow window = new()
        {
            Owner = this
        };

        window.ShowDialog();

        RestoreEditorFocus();
    }

    #endregion

    #region Import

    private async void OnImportRequested(
        object? sender,
        EventArgs e)
    {
        // Prevent simultaneous operations.

        if (_isImporting || _isSearching)
            return;

        // Select source directory.

        OpenFolderDialog dialog = new()
        {
            Title = "Seleccionar carpeta del calendario anterior",
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        string sourceDirectory = dialog.FolderName;

        // Confirm import.

        MessageBoxResult confirmation = MessageBox.Show(
            this,
            $"Directorio de origen:\n{sourceDirectory}\n\n" +
            $"Directorio de destino:\n{PathHelper.EntriesDirectory}\n\n" +
            "Los archivos originales no serán modificados.\n" +
            "Las anotaciones existentes no serán sobrescritas.\n\n" +
            "¿Desea iniciar la importación?",
            "Importar anotaciones",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirmation != MessageBoxResult.Yes)
            return;

        // Close search panel before importing.

        if (_isSearchVisible)
            CloseSearch();

        _isImporting = true;

        Toolbar.SetImportEnabled(false);

        NoteEditor.IsReadOnly = true;

        StatusBar.BeginImport();

        try
        {
            // Dispatch progress updates to the UI thread.

            var progress = new Progress<ImportProgress>(
                StatusBar.UpdateImportProgress);

            ImportResult result =
                await _importService.ImportAsync(
                    sourceDirectory,
                    progress);

            StatusBar.CompleteImport(result);

            LoadEntry(_selectedDate);

            // Build result message.

            string message =
                $"Importación finalizada.\n\n" +
                $"Archivos encontrados: {result.TotalFiles}\n" +
                $"Archivos importados: {result.ImportedFiles}\n" +
                $"Archivos omitidos: {result.SkippedFiles}\n" +
                $"Archivos con errores: {result.FailedFiles}";

            if (result.Errors.Count > 0)
            {
                message += "\n\nDetalle de errores:\n";

                message += string.Join(
                    Environment.NewLine,
                    result.Errors.Take(10));

                if (result.Errors.Count > 10)
                {
                    message +=
                        $"\n... y {result.Errors.Count - 10} errores más.";
                }
            }

            MessageBox.Show(
                this,
                message,
                "Resultado de importación",
                MessageBoxButton.OK,
                result.FailedFiles > 0
                    ? MessageBoxImage.Warning
                    : MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            StatusBar.SetStatus("Error de importación");

            MessageBox.Show(
                this,
                $"No se pudo completar la importación.\n\n{ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            _isImporting = false;

            Toolbar.SetImportEnabled(true);

            NoteEditor.IsReadOnly = false;

            StatusBar.HideImportProgress();

            // Restore editor focus after importing.

            RestoreEditorFocus();
        }
    }

    #endregion

    #region Window Lifecycle

    private void OnWindowClosing(
        object? sender,
        CancelEventArgs e)
    {
        // Prevent closing during an import.

        if (_isImporting)
        {
            e.Cancel = true;

            MessageBox.Show(
                this,
                "Debe esperar a que finalice la importación.",
                "Importación en curso",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        // Cancel any active search.

        _searchCancellation?.Cancel();
    }

    #endregion
}