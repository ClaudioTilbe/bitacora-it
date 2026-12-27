using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace Calendario.Controls;

public partial class CalendarControl : UserControl
{
    #region Events

    public event EventHandler<DateTime>? DateSelected;

    #endregion

    #region Properties

    public DateTime SelectedDate =>
        MonthlyCalendar.SelectedDate ?? DateTime.Today;

    #endregion

    #region Initialization

    public CalendarControl()
    {
        InitializeComponent();

        RegisterEvents();

        SelectDate(DateTime.Today);
    }

    private void RegisterEvents()
    {
        MonthlyCalendar.AddHandler(
            Mouse.PreviewMouseUpEvent,
            new MouseButtonEventHandler(OnCalendarMouseUp),
            true);
    }

    #endregion

    #region Date Management

    public void SelectDate(DateTime date)
    {
        MonthlyCalendar.DisplayMode = CalendarMode.Month;

        MonthlyCalendar.DisplayDate = date.Date;

        MonthlyCalendar.SelectedDate = date.Date;
    }

    #endregion

    #region Calendar Events

    private void MonthlyCalendar_SelectedDatesChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (MonthlyCalendar.SelectedDate is DateTime date)
        {
            DateSelected?.Invoke(this, date.Date);
        }
    }

    private void OnCalendarMouseUp(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left)
            return;

        // Release mouse capture after calendar interaction.

        Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            new Action(() =>
            {
                if (Mouse.Captured is CalendarItem item &&
                    MonthlyCalendar.IsAncestorOf(item))
                {
                    item.ReleaseMouseCapture();
                }
            }));
    }

    #endregion
}