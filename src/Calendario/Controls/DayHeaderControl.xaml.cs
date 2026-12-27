using System;
using System.Globalization;
using System.Windows.Controls;

namespace Calendario.Controls;

public partial class DayHeaderControl : UserControl
{
    private readonly CultureInfo _culture = new("es-UY");

    public DayHeaderControl()
    {
        InitializeComponent();

        SetDate(DateTime.Today);
    }

    public void SetDate(DateTime date)
    {
        DayNumberText.Text = date.Day.ToString("00");

        MonthYearText.Text = date
            .ToString("MMMM yyyy", _culture)
            .ToUpper(_culture);

        WeekdayText.Text = _culture.TextInfo.ToTitleCase(
            date.ToString("dddd", _culture));
    }
}