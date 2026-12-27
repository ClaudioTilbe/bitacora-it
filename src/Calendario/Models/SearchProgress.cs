namespace Calendario.Models;

public class SearchProgress
{
    public string CurrentFile { get; set; } = string.Empty;

    public int TotalFiles { get; set; }

    public int ProcessedFiles { get; set; }

    public int FoundResults { get; set; }

    public double Percentage =>
        TotalFiles == 0
            ? 0
            : (double)ProcessedFiles / TotalFiles * 100;
}