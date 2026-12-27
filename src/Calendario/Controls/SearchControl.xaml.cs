using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Documents;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Controls;

public partial class SearchControl : UserControl
{
    #region Fields

    private bool _isSearching;

    private bool _allowPartialMatch;

    private string _activeQuery = string.Empty;

    #endregion

    #region Events

    public event EventHandler<SearchRequest>? SearchRequested;

    public event EventHandler? CancelRequested;

    public event EventHandler? CloseRequested;

    public event EventHandler<SearchResult>? ResultSelected;

    #endregion

    #region Initialization

    public SearchControl()
    {
        InitializeComponent();
    }

    public void FocusSearch()
    {
        SearchInput.Focus();

        SearchInput.SelectAll();
    }

    #endregion

    #region Search Lifecycle

    public void BeginSearch(
        string query,
        bool allowPartialMatch = false)
    {
        _isSearching = true;

        _activeQuery = query;

        _allowPartialMatch = allowPartialMatch;

        SearchInput.IsEnabled = false;

        ClearButton.IsEnabled = false;

        PartialMatchButton.IsEnabled = false;

        SearchButtonText.Text = "Cancelar";

        SearchButtonIcon.Text = "\uE711";

        ResultsList.ItemsSource = null;

        ResultsInfoText.Text = "Buscando anotaciones...";

        EmptyStatePanel.Visibility = Visibility.Visible;

        EmptyStateTitle.Text = "Buscando...";

        EmptyStateDescription.Text =
            "Analizando las anotaciones del calendario.";
    }

    public void UpdateProgress(SearchProgress progress)
    {
        ResultsInfoText.Text =
            $"Procesados: {progress.ProcessedFiles} / " +
            $"{progress.TotalFiles} | " +
            $"Resultados: {progress.FoundResults}";
    }

    public void ShowResults(SearchResponse response)
    {
        ResultsList.ItemsSource = response.Results;

        ResultsInfoText.Text =
            $"{response.FoundResults} anotaciones encontradas | " +
            $"{response.TotalMatches} coincidencias";

        if (response.Errors.Count > 0)
        {
            ResultsInfoText.Text +=
                $" | {response.Errors.Count} errores de lectura";
        }

        if (response.FoundResults == 0)
        {
            EmptyStatePanel.Visibility = Visibility.Visible;

            EmptyStateTitle.Text = "Sin resultados";

            EmptyStateDescription.Text =
                "No se encontraron coincidencias para la búsqueda.";
        }
        else
        {
            EmptyStatePanel.Visibility = Visibility.Collapsed;
        }
    }

    public void ShowCancelled()
    {
        ResultsInfoText.Text = "Búsqueda cancelada.";

        EmptyStatePanel.Visibility = Visibility.Visible;

        EmptyStateTitle.Text = "Búsqueda cancelada";

        EmptyStateDescription.Text =
            "Puede iniciar una nueva búsqueda.";
    }

    public void ShowError(string message)
    {
        ResultsInfoText.Text = "Error durante la búsqueda.";

        EmptyStatePanel.Visibility = Visibility.Visible;

        EmptyStateTitle.Text = "No se pudo completar la búsqueda";

        EmptyStateDescription.Text = message;
    }

    public void EndSearch()
    {
        _isSearching = false;

        SearchInput.IsEnabled = true;

        ClearButton.IsEnabled = true;

        PartialMatchButton.IsEnabled = true;

        SearchButtonText.Text = "Buscar";

        SearchButtonIcon.Text = "\uE721";
    }

    #endregion

    #region Clear Search

    public void ClearSearch()
    {
        if (_isSearching)
            return;

        // Clear the active search.

        _activeQuery = string.Empty;

        SearchInput.Clear();

        // Clear search results.

        ResultsList.SelectedIndex = -1;

        ResultsList.ItemsSource = null;

        // Reset results information.

        ResultsInfoText.Text =
            "Ingrese un término de búsqueda.";

        // Restore the initial empty state.

        EmptyStatePanel.Visibility = Visibility.Visible;

        EmptyStateTitle.Text =
            "Buscar en el calendario";

        EmptyStateDescription.Text =
            "Encuentre información en sus anotaciones.";

        // Restore input focus.

        SearchInput.Focus();
    }

    #endregion

    #region Search Actions

    private void RequestSearch()
    {
        if (_isSearching)
        {
            CancelRequested?.Invoke(
                this,
                EventArgs.Empty);

            return;
        }

        string query = SearchInput.Text.Trim();

        if (string.IsNullOrWhiteSpace(query))
        {
            ResultsInfoText.Text =
                "Ingrese un término de búsqueda válido.";

            FocusSearch();

            return;
        }

        // Create a request using the selected search mode.

        SearchRequest request = new()
        {
            Query = query,

            AllowPartialMatch =
                PartialMatchButton.IsChecked == true
        };

        SearchRequested?.Invoke(this, request);
    }

    private void OpenSelectedResult()
    {
        if (ResultsList.SelectedItem is SearchResult result)
        {
            ResultSelected?.Invoke(this, result);
        }
    }

    #endregion

    #region Button Events

    private void SearchButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        RequestSearch();
    }

    private void ClearButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ClearSearch();
    }

    private void CloseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        CloseRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    #endregion

    #region Keyboard and Mouse Events

    private void SearchInput_KeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            RequestSearch();

            e.Handled = true;
        }
    }

    private void ResultsList_KeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            OpenSelectedResult();

            e.Handled = true;
        }
    }

    private void ResultsList_MouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(
                ResultsList,
                source) is ListBoxItem item &&
            item.Content is SearchResult result)
        {
            ResultSelected?.Invoke(this, result);

            e.Handled = true;
        }
    }

    #endregion

    #region Preview Events

    private void PreviewText_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is TextBlock textBlock)
        {
            HighlightPreview(textBlock);
        }
    }

    private void PreviewText_DataContextChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        if (sender is TextBlock textBlock)
        {
            HighlightPreview(textBlock);
        }
    }

    #endregion

    #region Search Highlighting

    private void HighlightPreview(TextBlock textBlock)
    {
        textBlock.Inlines.Clear();

        if (textBlock.DataContext is not SearchResult result)
            return;

        string content = result.Preview;

        if (string.IsNullOrWhiteSpace(_activeQuery))
        {
            textBlock.Inlines.Add(new Run(content));

            return;
        }

        int position = 0;

        while (position < content.Length)
        {
            // Find matches using the active search mode.

            int index = SearchHelper.FindIndex(
                content,
                _activeQuery,
                position,
                _allowPartialMatch);

            if (index < 0)
            {
                textBlock.Inlines.Add(
                    new Run(content[position..]));

                break;
            }

            if (index > position)
            {
                textBlock.Inlines.Add(
                    new Run(content.Substring(
                        position,
                        index - position)));
            }

            int length = Math.Min(
                _activeQuery.Length,
                content.Length - index);

            Run highlightedRun = new(
                content.Substring(index, length))
            {
                FontWeight = FontWeights.SemiBold
            };

            highlightedRun.SetResourceReference(
                TextElement.BackgroundProperty,
                "SearchHighlightBrush");

            highlightedRun.SetResourceReference(
                TextElement.ForegroundProperty,
                "SearchHighlightForegroundBrush");

            textBlock.Inlines.Add(highlightedRun);

            position = index + length;
        }
    }

    #endregion
}