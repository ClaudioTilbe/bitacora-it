using System;
using System.Diagnostics;
using System.Windows;

namespace Calendario.Views;

public partial class AboutWindow : Window
{
    #region Constants

    private const string RepositoryUrl =
        "https://github.com/ClaudioTilbe/TU-REPOSITORIO";

    #endregion

    #region Initialization

    public AboutWindow()
    {
        InitializeComponent();
    }

    #endregion

    #region Button Events

    private void GitHubButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            // Open the repository in the default browser.

            Process.Start(
                new ProcessStartInfo
                {
                    FileName = RepositoryUrl,

                    UseShellExecute = true
                });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"No se pudo abrir el repositorio.\n\n{ex.Message}",
                "Calendario",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }

    #endregion
}