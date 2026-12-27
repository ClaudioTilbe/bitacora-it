using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Calendario.Controls;

public partial class TodayControl : UserControl
{
    private readonly DispatcherTimer _timer;

    public event EventHandler? TodayRequested;

    public TodayControl()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(30)
        };

        _timer.Tick += (_, _) => UpdateDate();

        Loaded += (_, _) =>
        {
            UpdateDate();
            _timer.Start();
        };

        Unloaded += (_, _) => _timer.Stop();

        UpdateDate();
    }

    private void UpdateDate()
    {
        TodayDateText.Text =
            DateTime.Today.ToString("dd/MM/yyyy");
    }

    private void TodayButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        UpdateDate();

        TodayRequested?.Invoke(this, EventArgs.Empty);
    }
}