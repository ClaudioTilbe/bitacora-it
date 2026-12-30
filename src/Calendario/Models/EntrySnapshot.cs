using System;

namespace Calendario.Models;

public sealed record EntrySnapshot
{
    public required DateTime Date { get; init; }

    public required string Content { get; init; }

    public required bool Exists { get; init; }

    public DateTime? LastWriteTimeUtc { get; init; }

    public int CharacterCount =>
        Content.Length;
}