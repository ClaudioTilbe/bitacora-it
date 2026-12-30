using System;

namespace Calendario.Models;

public sealed record EntrySaveResult
{
    public required EntrySaveStatus Status { get; init; }

    public required DateTime Date { get; init; }

    public EntrySnapshot? Snapshot { get; init; }

    public string? ErrorMessage { get; init; }

    public bool Success =>
        Status == EntrySaveStatus.Saved ||
        Status == EntrySaveStatus.Unchanged;

    public bool HasConflict =>
        Status == EntrySaveStatus.Conflict;

    public bool RequiresConfirmation =>
        Status == EntrySaveStatus.DestructiveChange;

    public bool IsLocked =>
        Status == EntrySaveStatus.Locked;
}