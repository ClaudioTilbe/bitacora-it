namespace Calendario.Models;

public enum EntrySaveStatus
{
    Saved,

    Unchanged,

    Locked,

    Conflict,

    DestructiveChange,

    AccessDenied,

    StorageUnavailable,

    Error
}