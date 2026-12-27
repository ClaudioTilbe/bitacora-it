using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using Calendario.Models;

namespace Calendario.Controls;

public partial class StatusBarControl : UserControl
{
    public StatusBarControl()
    {
        InitializeComponent();
    }

    #region General Status

    public void SetConnectionStatus(bool connected)
    {
        ConnectionText.Text = connected
            ? "Conectado"
            : "Desconectado";

        ConnectionIndicator.SetResourceReference(
            Shape.FillProperty,
            connected ? "SuccessBrush" : "ErrorBrush");
    }

    public void SetStatus(string message)
    {
        StatusText.Text = message;
    }

    #endregion

    #region Import Progress

    public void BeginImport()
    {
        ImportPanel.Visibility = Visibility.Visible;

        ImportProgressBar.Value = 0;

        ImportFileText.Text = "Preparando importación...";

        ImportCounterText.Text = "0 / 0";

        ImportPercentageText.Text = "0%";

        SetStatus("Importando anotaciones...");
    }

    public void UpdateImportProgress(ImportProgress progress)
    {
        ImportFileText.Text =
            string.IsNullOrEmpty(progress.CurrentFile)
                ? "Preparando importación..."
                : $"Procesando: {progress.CurrentFile}";

        ImportCounterText.Text =
            $"{progress.ProcessedFiles} / {progress.TotalFiles}";

        ImportProgressBar.Value = progress.Percentage;

        ImportPercentageText.Text =
            $"{progress.Percentage:0}%";
    }

    public void CompleteImport(ImportResult result)
    {
        ImportProgressBar.Value = 100;

        ImportPercentageText.Text = "100%";

        ImportCounterText.Text =
            $"{result.TotalFiles} / {result.TotalFiles}";

        ImportFileText.Text = "Importación finalizada";

        SetStatus(
            $"Importados: {result.ImportedFiles} | " +
            $"Omitidos: {result.SkippedFiles} | " +
            $"Errores: {result.FailedFiles}");
    }

    public void HideImportProgress()
    {
        ImportPanel.Visibility = Visibility.Collapsed;
    }

    #endregion

    #region Search Progress

    public void BeginSearch()
    {
        ImportPanel.Visibility = Visibility.Visible;

        ImportProgressBar.Value = 0;

        ImportFileText.Text = "Preparando búsqueda...";

        ImportCounterText.Text = "0 / 0";

        ImportPercentageText.Text = "0%";

        SetStatus("Buscando anotaciones...");
    }

    public void UpdateSearchProgress(SearchProgress progress)
    {
        ImportFileText.Text =
            $"Buscando en: {progress.CurrentFile}";

        ImportCounterText.Text =
            $"{progress.ProcessedFiles} / {progress.TotalFiles}";

        ImportProgressBar.Value = progress.Percentage;

        ImportPercentageText.Text =
            $"{progress.Percentage:0}%";

        SetStatus(
            $"Resultados encontrados: {progress.FoundResults}");
    }

    public void CompleteSearch(SearchResponse response)
    {
        ImportProgressBar.Value = 100;

        ImportPercentageText.Text = "100%";

        ImportFileText.Text = "Búsqueda finalizada";

        ImportCounterText.Text =
            $"{response.TotalFiles} / {response.TotalFiles}";

        SetStatus(
            $"{response.FoundResults} anotaciones | " +
            $"{response.TotalMatches} coincidencias | " +
            $"{response.Errors.Count} errores");
    }

    public void HideSearchProgress()
    {
        ImportPanel.Visibility = Visibility.Collapsed;
    }

    #endregion
}