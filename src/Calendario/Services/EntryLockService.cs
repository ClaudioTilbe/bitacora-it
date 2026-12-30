using System;
using System.IO;
using Calendario.Helpers;

namespace Calendario.Services;

public sealed class EntryLockService
{
    #region Lock Management

    public EntryLock? TryAcquire(DateTime date)
    {
        PathHelper.EnsureLocksDirectory();

        string lockPath =
            PathHelper.GetLockPath(date);

        try
        {
            FileStream stream = new(
                lockPath,
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite,
                FileShare.None);

            return new EntryLock(
                date.Date,
                stream);
        }
        catch (IOException ex)
            when (IsSharingViolation(ex))
        {
            return null;
        }
    }

    #endregion

    #region Helpers

    private static bool IsSharingViolation(
        IOException exception)
    {
        int errorCode = exception.HResult & 0xFFFF;

        return errorCode == 32 ||
               errorCode == 33;
    }

    #endregion

    #region Entry Lock

    public sealed class EntryLock : IDisposable
    {
        private readonly FileStream _stream;

        private bool _disposed;

        public DateTime Date { get; }

        public bool IsDisposed => _disposed;

        internal EntryLock(
            DateTime date,
            FileStream stream)
        {
            Date = date;

            _stream = stream;
        }

        public void Validate(DateTime date)
        {
            ObjectDisposedException.ThrowIf(
                _disposed,
                this);

            if (Date != date.Date)
            {
                throw new InvalidOperationException(
                    "El bloqueo no corresponde a esta fecha.");
            }

            // Verify that the file handle remains usable.

            _ = _stream.Length;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            _stream.Dispose();
        }
    }

    #endregion
}