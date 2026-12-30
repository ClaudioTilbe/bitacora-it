using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Services;

public class FileService
{
    #region Constants

    private const int MinimumProtectedLength = 100;

    private const double MaximumReductionRatio = 0.50;

    #endregion

    #region Fields

    private static readonly Encoding Utf8 =
        new UTF8Encoding(
            encoderShouldEmitUTF8Identifier: false,
            throwOnInvalidBytes: true);

    private readonly EntryLockService _lockService = new();

    private readonly BackupService _backupService = new();

    #endregion

    #region Entry Verification

    public bool EntryExists(DateTime date)
    {
        string path = PathHelper.GetEntryPath(date);

        return File.Exists(path);
    }

    #endregion

    #region Entry Creation

    public Task<EntrySnapshot> EnsureEntryExistsAsync(
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return EnsureEntryExists(date);
            },
            cancellationToken);
    }

    private EntrySnapshot EnsureEntryExists(DateTime date)
    {
        date = date.Date;

        // Create year and month directories if necessary.

        PathHelper.EnsureEntryDirectory(date);

        string path = PathHelper.GetEntryPath(date);

        // Preserve existing content.

        EntrySnapshot snapshot = ReadSnapshot(date);

        if (snapshot.Exists)
            return snapshot;

        // Obtain exclusive access before creating the file.

        using EntryLockService.EntryLock? entryLock =
            _lockService.TryAcquire(date);

        if (entryLock is null)
        {
            throw new IOException(
                "Otro usuario está creando o modificando esta fecha.");
        }

        entryLock.Validate(date);

        // Check again after acquiring the lock.

        snapshot = ReadSnapshot(date);

        if (snapshot.Exists)
            return snapshot;

        // Create an empty file without overwriting existing data.

        using (FileStream stream = new(
            path,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.Read))
        {
            stream.Flush(flushToDisk: true);
        }

        return ReadSnapshot(date);
    }

    #endregion

    #region Entry Reading

    public string ReadEntry(DateTime date)
    {
        return ReadSnapshot(date).Content;
    }

    public Task<EntrySnapshot> ReadSnapshotAsync(
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return ReadSnapshot(date);
            },
            cancellationToken);
    }

    private EntrySnapshot ReadSnapshot(DateTime date)
    {
        date = date.Date;

        string path = PathHelper.GetEntryPath(date);

        try
        {
            using FileStream stream = new(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);

            using StreamReader reader = new(
                stream,
                Utf8,
                detectEncodingFromByteOrderMarks: true);

            string content = reader.ReadToEnd();

            return new EntrySnapshot
            {
                Date = date,

                Content = content,

                Exists = true,

                LastWriteTimeUtc =
                    File.GetLastWriteTimeUtc(path)
            };
        }
        catch (FileNotFoundException)
        {
            return CreateEmptySnapshot(date);
        }
        catch (DirectoryNotFoundException)
        {
            // Verify that the storage location is accessible.

            _ = File.GetAttributes(
                PathHelper.BaseDirectory);

            return CreateEmptySnapshot(date);
        }
    }

    private static EntrySnapshot CreateEmptySnapshot(
        DateTime date)
    {
        return new EntrySnapshot
        {
            Date = date.Date,

            Content = string.Empty,

            Exists = false,

            LastWriteTimeUtc = null
        };
    }

    #endregion

    #region Entry Import

    public bool WriteEntry(
        DateTime date,
        string content,
        bool overwrite = true)
    {
        ArgumentNullException.ThrowIfNull(content);

        date = date.Date;

        // Existing documents require version-controlled saving.

        if (overwrite && EntryExists(date))
        {
            throw new InvalidOperationException(
                "Para modificar una anotación existente debe " +
                "utilizar SaveEntryAsync con su versión original.");
        }

        // Avoid unnecessary locks during import.

        if (!overwrite && EntryExists(date))
            return false;

        using EntryLockService.EntryLock? entryLock =
            _lockService.TryAcquire(date);

        if (entryLock is null)
        {
            throw new IOException(
                "La fecha está siendo utilizada por otro usuario.");
        }

        entryLock.Validate(date);

        // Check again after acquiring the lock.

        EntrySnapshot current = ReadSnapshot(date);

        if (current.Exists)
        {
            if (!overwrite)
                return false;

            throw new InvalidOperationException(
                "La anotación ya existe. Utilice SaveEntryAsync.");
        }

        PathHelper.EnsureEntryDirectory(date);

        try
        {
            WriteEntrySafely(
                entryLock,
                current,
                content);

            return true;
        }
        catch (IOException)
            when (!overwrite && EntryExists(date))
        {
            return false;
        }
    }

    #endregion

    #region Entry Saving

    public Task<EntrySaveResult> SaveEntryAsync(
        EntrySnapshot original,
        string content,
        bool confirmDestructiveChange = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(original);

        ArgumentNullException.ThrowIfNull(content);

        return Task.Run(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return SaveEntry(
                    original,
                    content,
                    confirmDestructiveChange);
            },
            cancellationToken);
    }

    private EntrySaveResult SaveEntry(
        EntrySnapshot original,
        string content,
        bool confirmDestructiveChange)
    {
        DateTime date = original.Date.Date;

        try
        {
            // Obtain exclusive write access.

            using EntryLockService.EntryLock? entryLock =
                _lockService.TryAcquire(date);

            if (entryLock is null)
            {
                return new EntrySaveResult
                {
                    Date = date,

                    Status = EntrySaveStatus.Locked,

                    ErrorMessage =
                        "Otro usuario está utilizando esta anotación."
                };
            }

            return SaveUnderLock(
                entryLock,
                original,
                content,
                confirmDestructiveChange);
        }
        catch (UnauthorizedAccessException ex)
        {
            return CreateErrorResult(
                date,
                EntrySaveStatus.AccessDenied,
                ex.Message);
        }
        catch (EntryConflictException ex)
        {
            return new EntrySaveResult
            {
                Date = date,

                Status = EntrySaveStatus.Conflict,

                Snapshot = ex.CurrentSnapshot,

                ErrorMessage = ex.Message
            };
        }
        catch (IOException ex)
        {
            return CreateErrorResult(
                date,
                EntrySaveStatus.StorageUnavailable,
                ex.Message);
        }
        catch (Exception ex)
        {
            return CreateErrorResult(
                date,
                EntrySaveStatus.Error,
                ex.Message);
        }
    }

    private EntrySaveResult SaveUnderLock(
        EntryLockService.EntryLock entryLock,
        EntrySnapshot original,
        string content,
        bool confirmDestructiveChange)
    {
        DateTime date = original.Date.Date;

        entryLock.Validate(date);

        // Read the latest stored version.

        EntrySnapshot current = ReadSnapshot(date);

        // Avoid unnecessary writes.

        if (current.Exists &&
            string.Equals(
                current.Content,
                content,
                StringComparison.Ordinal))
        {
            return new EntrySaveResult
            {
                Date = date,

                Status = EntrySaveStatus.Unchanged,

                Snapshot = current
            };
        }

        // Detect changes made by other users.

        if (HasExternalChanges(original, current))
        {
            return new EntrySaveResult
            {
                Date = date,

                Status = EntrySaveStatus.Conflict,

                Snapshot = current,

                ErrorMessage =
                    "Otro usuario modificó esta anotación."
            };
        }

        // Prevent accidental content deletion.

        if (!confirmDestructiveChange &&
            IsDestructiveChange(
                current.Content,
                content))
        {
            return new EntrySaveResult
            {
                Date = date,

                Status = EntrySaveStatus.DestructiveChange,

                Snapshot = current,

                ErrorMessage =
                    "Se detectó una eliminación importante de contenido."
            };
        }

        // Ensure the destination directory exists.

        PathHelper.EnsureEntryDirectory(date);

        // Preserve the previous document.

        _backupService.CreateBackup(current);

        // Write the new document.

        WriteEntrySafely(
            entryLock,
            current,
            content);

        // Verify the result.

        EntrySnapshot saved = ReadSnapshot(date);

        if (!saved.Exists ||
            !string.Equals(
                saved.Content,
                content,
                StringComparison.Ordinal))
        {
            return new EntrySaveResult
            {
                Date = date,

                Status = EntrySaveStatus.Conflict,

                Snapshot = saved,

                ErrorMessage =
                    "No se pudo verificar el contenido guardado."
            };
        }

        return new EntrySaveResult
        {
            Date = date,

            Status = EntrySaveStatus.Saved,

            Snapshot = saved
        };
    }

    #endregion

    #region Safe Writing

    private void WriteEntrySafely(
        EntryLockService.EntryLock entryLock,
        EntrySnapshot current,
        string content)
    {
        DateTime date = current.Date.Date;

        string destinationPath =
            PathHelper.GetEntryPath(date);

        string temporaryPath =
            PathHelper.GetTemporaryEntryPath(date);

        try
        {
            // Encode the document using UTF-8 without BOM.

            byte[] bytes = Utf8.GetBytes(content);

            // Write the complete content to a temporary file.

            using (FileStream stream = new(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                stream.Write(bytes);

                stream.Flush(flushToDisk: true);
            }

            // Verify that the lock is still valid.

            entryLock.Validate(date);

            // Check for unexpected external modifications.

            EntrySnapshot latest = ReadSnapshot(date);

            if (HasExternalChanges(current, latest))
            {
                throw new EntryConflictException(
                    latest,
                    "El contenido cambió durante el guardado.");
            }

            // Replace the existing document or create a new one.

            if (current.Exists)
            {
                File.Replace(
                    temporaryPath,
                    destinationPath,
                    null);
            }
            else
            {
                File.Move(
                    temporaryPath,
                    destinationPath,
                    overwrite: false);
            }
        }
        finally
        {
            TryDeleteTemporaryFile(temporaryPath);
        }
    }

    private static void TryDeleteTemporaryFile(
        string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Temporary file cleanup can be retried later.
        }
        catch (UnauthorizedAccessException)
        {
            // Preserve the original operation result.
        }
    }

    #endregion

    #region Change Detection

    public static bool HasExternalChanges(
        EntrySnapshot original,
        EntrySnapshot current)
    {
        ArgumentNullException.ThrowIfNull(original);

        ArgumentNullException.ThrowIfNull(current);

        return original.Date.Date != current.Date.Date ||
               original.Exists != current.Exists ||
               !string.Equals(
                   original.Content,
                   current.Content,
                   StringComparison.Ordinal);
    }

    public static bool IsDestructiveChange(
        string originalContent,
        string newContent)
    {
        if (string.IsNullOrEmpty(originalContent))
            return false;

        // Protect against complete deletion.

        if (string.IsNullOrWhiteSpace(newContent))
            return true;

        // Ignore small documents.

        if (originalContent.Length < MinimumProtectedLength)
            return false;

        double reductionRatio =
            1.0 - (double)newContent.Length /
            originalContent.Length;

        return reductionRatio >= MaximumReductionRatio;
    }

    #endregion

    #region Error Handling

    private static EntrySaveResult CreateErrorResult(
        DateTime date,
        EntrySaveStatus status,
        string message)
    {
        return new EntrySaveResult
        {
            Date = date,

            Status = status,

            ErrorMessage = message
        };
    }

    private sealed class EntryConflictException : IOException
    {
        public EntrySnapshot CurrentSnapshot { get; }

        public EntryConflictException(
            EntrySnapshot currentSnapshot,
            string message)
            : base(message)
        {
            CurrentSnapshot = currentSnapshot;
        }
    }

    #endregion
}