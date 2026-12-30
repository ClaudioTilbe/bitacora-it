using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;
using Calendario.Helpers;
using Calendario.Models;
using Calendario.Services;

namespace Calendario.Views;

public partial class MainWindow : Window
{
    #region Fields

    private DateTime _selectedDate = DateTime.Today;

    private readonly FileService _fileService = new();

    private readonly ImportService _importService = new();

    private readonly SearchService _searchService = new();

    private CancellationTokenSource? _searchCancellation;

    private bool _isImporting;

    private bool _isSearching;

    private bool _isSearchVisible;

    private bool _isNavigating;

    private bool _isClosing;

    private bool _allowClose;

    private bool _ignoreCalendarSelection;

    #endregion

    #region Initialization

    public MainWindow()
    {
        InitializeComponent();

        _synchronizationService =
            new SynchronizationService(_fileService);

        RegisterEvents();

        Toolbar.SetDarkMode(
            ThemeService.IsDarkMode);

        NoteEditor.IsReadOnly = true;

        Loaded += OnWindowLoaded;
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

        // Automatic saving.

        _autoSaveService.SaveRequested +=
            OnAutoSaveRequested;

        // Synchronization.

        _synchronizationService.SnapshotReceived +=
            OnSnapshotReceived;

        _synchronizationService.SynchronizationFailed +=
            OnSynchronizationFailed;

        // Window events.

        Activated += OnWindowActivated;

        Closing += OnWindowClosing;

        Closed += OnWindowClosed;
    }

    private async void OnWindowLoaded(
        object sender,
        RoutedEventArgs e)
    {
        Loaded -= OnWindowLoaded;

        await NavigateToDateAsync(
            DateTime.Today,
            createIfMissing: true);
    }

    #endregion

    #region Calendar Navigation

    private async void OnDateSelected(
        object? sender,
        DateTime date)
    {
        if (_ignoreCalendarSelection)
            return;

        if (_isNavigating ||
            _isImporting ||
            _isClosing)
        {
            SelectCalendarDate(_selectedDate);

            return;
        }

        if (_isSearchVisible)
            CloseSearch();

        await NavigateToDateAsync(
            date.Date,
            createIfMissing: date.Date == DateTime.Today);
    }

    private async void OnTodayRequested(
        object? sender,
        EventArgs e)
    {
        if (_isNavigating ||
            _isImporting ||
            _isClosing)
        {
            return;
        }

        if (_isSearchVisible)
            CloseSearch();

        await NavigateToDateAsync(
            DateTime.Today,
            createIfMissing: true);
    }

    private async Task<bool> NavigateToDateAsync(
        DateTime date,
        bool createIfMissing = false)
    {
        if (_isNavigating ||
            _isClosing ||
            _isImporting)
        {
            return false;
        }

        date = date.Date;

        _isNavigating = true;

        MonthlyCalendar.IsEnabled = false;

        Today.IsEnabled = false;

        NoteEditor.IsReadOnly = true;

        _autoSaveService.Pause();

        _synchronizationService.Stop();

        try
        {
            // Save the current document before changing dates.

            if (_currentSnapshot is not null)
            {
                bool saved =
                    await SavePendingChangesAsync();

                if (!saved)
                {
                    SelectCalendarDate(_selectedDate);

                    StatusBar.SetStatus(
                        "Resolvé los cambios pendientes antes de continuar.");

                    return false;
                }
            }

            bool loaded = await LoadEntryAsync(
                date,
                createIfMissing);

            if (!loaded)
            {
                SelectCalendarDate(_selectedDate);

                return false;
            }

            SelectCalendarDate(date);

            return true;
        }
        finally
        {
            _isNavigating = false;

            MonthlyCalendar.IsEnabled = true;

            Today.IsEnabled = true;

            NoteEditor.IsReadOnly =
                _currentSnapshot is null;

            if (_currentSnapshot is not null)
            {
                if (!_hasConflict)
                    _autoSaveService.Resume();

                if (!_synchronizationService.IsRunning)
                {
                    _synchronizationService.Start(
                        _selectedDate);
                }
            }

            RestoreEditorFocus();
        }
    }

    private void SelectCalendarDate(DateTime date)
    {
        _ignoreCalendarSelection = true;

        try
        {
            MonthlyCalendar.SelectDate(date);

            DayHeader.SetDate(date);
        }
        finally
        {
            _ignoreCalendarSelection = false;
        }
    }

    #endregion

    #region Focus Management

    private void RestoreEditorFocus()
    {
        if (_isImporting ||
            _isSearchVisible ||
            _isClosing)
        {
            return;
        }

        Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            new Action(() =>
            {
                if (_isImporting ||
                    _isSearchVisible ||
                    _isClosing ||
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

    #region Search

    private void OnSearchRequested(
        object? sender,
        EventArgs e)
    {
        if (_isImporting ||
            _isNavigating ||
            _isClosing)
        {
            return;
        }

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

        if (_hasConflict)
        {
            StatusBar.ShowConflict();
        }
        else if (_autoSaveService.HasPendingChanges)
        {
            StatusBar.ShowPendingChanges();
        }
        else
        {
            StatusBar.SetStatus("Listo");
        }

        RestoreEditorFocus();
    }

    private async void OnSearchExecuteRequested(
        object? sender,
        SearchRequest request)
    {
        if (_isSearching ||
            _isImporting ||
            _isNavigating ||
            _isClosing)
        {
            return;
        }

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
            Dictionary<DateTime, string> pendingEntries =
                new();

            // Include the current unsaved document.

            if (_currentSnapshot is not null &&
                _autoSaveService.HasPendingChanges)
            {
                pendingEntries[_selectedDate] =
                    NoteEditor.Text;
            }

            var progress = new Progress<SearchProgress>(
                value =>
                {
                    if (!_isSearchVisible ||
                        !_isSearching ||
                        _isClosing ||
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

            SearchResponse response =
                await _searchService.SearchAsync(
                    request.Query,
                    pendingEntries,
                    progress,
                    cancellation.Token,
                    request.AllowPartialMatch);

            cancellation.Token.ThrowIfCancellationRequested();

            if (_isSearchVisible && !_isClosing)
            {
                SearchPanel.ShowResults(response);

                StatusBar.CompleteSearch(response);
            }
        }
        catch (OperationCanceledException)
        {
            if (_isSearchVisible && !_isClosing)
            {
                SearchPanel.ShowCancelled();

                StatusBar.SetStatus(
                    "Búsqueda cancelada");
            }
        }
        catch (Exception ex)
        {
            if (_isSearchVisible && !_isClosing)
            {
                SearchPanel.ShowError(ex.Message);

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

    private async void OnSearchResultSelected(
        object? sender,
        SearchResult result)
    {
        CloseSearch();

        bool loaded = await NavigateToDateAsync(
            result.Date.Date);

        if (loaded)
        {
            StatusBar.SetStatus(
                $"Anotación del {result.Date:dd/MM/yyyy}");
        }
    }

    #endregion

    #region Signatures

    private void OnSignaturesRequested(
        object? sender,
        EventArgs e)
    {
        if (_isClosing || _isNavigating)
            return;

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
        if (_isImporting ||
            _isSearching ||
            _isNavigating ||
            _isClosing)
        {
            return;
        }

        OpenFolderDialog dialog = new()
        {
            Title = "Seleccionar carpeta del calendario anterior",

            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        string sourceDirectory = dialog.FolderName;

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

        if (_isSearchVisible)
            CloseSearch();

        _isImporting = true;

        Toolbar.SetImportEnabled(false);

        MonthlyCalendar.IsEnabled = false;

        Today.IsEnabled = false;

        NoteEditor.IsReadOnly = true;

        _autoSaveService.Pause();

        _synchronizationService.Stop();

        try
        {
            bool saved = await SavePendingChangesAsync();

            if (!saved)
            {
                StatusBar.SetStatus(
                    "No se puede importar con cambios pendientes.");

                return;
            }

            StatusBar.BeginImport();

            var progress = new Progress<ImportProgress>(
                StatusBar.UpdateImportProgress);

            ImportResult result =
                await _importService.ImportAsync(
                    sourceDirectory,
                    progress);

            StatusBar.CompleteImport(result);

            await LoadEntryAsync(_selectedDate);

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

            MonthlyCalendar.IsEnabled = true;

            Today.IsEnabled = true;

            NoteEditor.IsReadOnly =
                _currentSnapshot is null;

            StatusBar.HideImportProgress();

            if (_currentSnapshot is not null)
            {
                if (!_hasConflict)
                    _autoSaveService.Resume();

                _synchronizationService.Start(
                    _selectedDate);
            }

            RestoreEditorFocus();
        }
    }

    #endregion

    #region Window Lifecycle

    private async void OnWindowClosing(
        object? sender,
        CancelEventArgs e)
    {
        if (_allowClose)
            return;

        e.Cancel = true;

        if (_isClosing)
            return;

        if (_isImporting ||
            _isNavigating ||
            _isLoadingEntry)
        {
            MessageBox.Show(
                this,
                "Debe esperar a que finalice la operación actual.",
                "Operación en curso",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        _isClosing = true;

        NoteEditor.IsReadOnly = true;

        _autoSaveService.Pause();

        _synchronizationService.Stop();

        _searchCancellation?.Cancel();

        try
        {
            bool saved = await SavePendingChangesAsync();

            if (!saved)
            {
                bool recovered = await SaveRecoveryAsync();

                if (!recovered)
                {
                    MessageBox.Show(
                        this,
                        "No se pudieron guardar las anotaciones " +
                        "ni generar una copia local.\n\n" +
                        "La aplicación permanecerá abierta.",
                        "Error de guardado",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    return;
                }

                MessageBoxResult confirmation = MessageBox.Show(
                    this,
                    "No se pudieron guardar todos los cambios " +
                    "en el almacenamiento compartido.\n\n" +
                    "Se ha conservado un borrador local.\n\n" +
                    "¿Desea cerrar la aplicación igualmente?",
                    "Cambios pendientes",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

                if (confirmation != MessageBoxResult.Yes)
                    return;
            }

            _allowClose = true;

            // Avoid calling Close inside the original Closing event.

            Dispatcher.BeginInvoke(
                DispatcherPriority.Normal,
                new Action(Close));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"No se pudo completar el cierre.\n\n{ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            if (!_allowClose)
            {
                _isClosing = false;

                NoteEditor.IsReadOnly =
                    _currentSnapshot is null;

                if (_currentSnapshot is not null)
                {
                    if (!_hasConflict)
                        _autoSaveService.Resume();

                    _synchronizationService.Start(
                        _selectedDate);
                }

                RestoreEditorFocus();
            }
        }
    }

    private void OnWindowClosed(
        object? sender,
        EventArgs e)
    {
        _autoSaveService.Dispose();

        _synchronizationService.Dispose();

        _searchCancellation?.Cancel();
    }

    #endregion
}