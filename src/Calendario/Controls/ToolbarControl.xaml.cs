using System;
using System.Windows;
using System.Windows.Controls;

namespace Calendario.Controls;

public partial class ToolbarControl : UserControl
{
    #region Events

    public event EventHandler? SearchRequested;

    public event EventHandler? SignaturesRequested;

    public event EventHandler? ImportRequested;

    public event EventHandler? AboutRequested;

    public event EventHandler<bool>? ThemeChangeRequested;

    #endregion

    #region Initialization

    public ToolbarControl()
    {
        InitializeComponent();
    }

    #endregion

    #region Public Methods

    public void SetImportEnabled(bool enabled)
    {
        ImportButton.IsEnabled = enabled;
    }

    public void SetDarkMode(bool darkMode)
    {
        ThemeSwitch.IsChecked = darkMode;
    }

    #endregion

    #region Button Events

    private void SearchButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        SearchRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void SignaturesButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        SignaturesRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void ImportButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ImportRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void AboutButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        AboutRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void ThemeSwitch_Click(
        object sender,
        RoutedEventArgs e)
    {
        bool darkMode = ThemeSwitch.IsChecked == true;

        ThemeChangeRequested?.Invoke(
            this,
            darkMode);
    }

    #endregion
}