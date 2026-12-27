namespace Calendario.Models;

public class ImportProgress
{
    public string CurrentFile { get; set; } = string.Empty;

    public int TotalFiles { get; set; }

    public int ProcessedFiles { get; set; }

    public int ImportedFiles { get; set; }

    public int SkippedFiles { get; set; }

    public int FailedFiles { get; set; }

    public double Percentage =>
        TotalFiles == 0
            ? 0
            : (double)ProcessedFiles / TotalFiles * 100;
}