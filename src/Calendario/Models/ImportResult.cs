using System.Collections.Generic;

namespace Calendario.Models;

public class ImportResult
{
    public int TotalFiles { get; set; }

    public int ImportedFiles { get; set; }

    public int SkippedFiles { get; set; }

    public int FailedFiles { get; set; }

    public List<string> Errors { get; } = new();
}