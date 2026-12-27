using System;
using System.Globalization;

namespace Calendario.Models;

public class SearchResult
{
    public DateTime Date { get; set; }

    public string FilePath { get; set; } = string.Empty;

    public string Preview { get; set; } = string.Empty;

    public int MatchCount { get; set; }

    public string DateText =>
        Date.ToString("dd/MM/yyyy");

    public string WeekdayText
    {
        get
        {
            CultureInfo culture = new("es-UY");

            return culture.TextInfo.ToTitleCase(
                Date.ToString("dddd", culture));
        }
    }

    public string MatchCountText =>
        MatchCount == 1
            ? "1 coincidencia"
            : $"{MatchCount} coincidencias";
}