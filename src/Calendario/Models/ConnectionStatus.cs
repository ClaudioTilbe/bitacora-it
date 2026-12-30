namespace Calendario.Models;

public enum ConnectionStatus
{
    NotInitialized,

    Connecting,

    Connected,

    Disconnected,

    ReadOnly,

    Locked,

    Conflict,

    Error
}