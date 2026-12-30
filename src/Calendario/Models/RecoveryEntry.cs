using System;

namespace Calendario.Models;

public sealed class RecoveryEntry
{
    public DateTime Date { get; set; }

    public string OriginalContent { get; set; } =
        string.Empty;

    public string PendingContent { get; set; } =
        string.Empty;

    public bool OriginalFileExists { get; set; }

    public DateTime SavedAtUtc { get; set; } =
        DateTime.UtcNow;
}