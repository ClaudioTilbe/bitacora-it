using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Services;

public sealed class RecoveryService
{
    #region Fields

    private static readonly Encoding Utf8 =
        new UTF8Encoding(false);

    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented = true
        };

    private readonly SemaphoreSlim _semaphore =
        new(1, 1);

    #endregion

    #region Recovery Saving

    public async Task SaveAsync(
        EntrySnapshot original,
        string pendingContent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(original);

        ArgumentNullException.ThrowIfNull(pendingContent);

        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            PathHelper.EnsureRecoveryDirectory();

            string path =
                PathHelper.GetRecoveryPath(original.Date);

            string temporaryPath = Path.Combine(
                PathHelper.RecoveryDirectory,
                $"{Guid.NewGuid():N}.tmp");

            RecoveryEntry recovery = new()
            {
                Date = original.Date.Date,

                OriginalContent = original.Content,

                PendingContent = pendingContent,

                OriginalFileExists = original.Exists,

                SavedAtUtc = DateTime.UtcNow
            };

            try
            {
                string json = JsonSerializer.Serialize(
                    recovery,
                    JsonOptions);

                await File.WriteAllTextAsync(
                    temporaryPath,
                    json,
                    Utf8,
                    cancellationToken);

                File.Move(
                    temporaryPath,
                    path,
                    overwrite: true);
            }
            finally
            {
                TryDeleteTemporaryFile(
                    temporaryPath);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    #endregion

    #region Recovery Reading

    public async Task<RecoveryEntry?> ReadAsync(
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            string path =
                PathHelper.GetRecoveryPath(date);

            string json;

            try
            {
                json = await File.ReadAllTextAsync(
                    path,
                    Utf8,
                    cancellationToken);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }

            RecoveryEntry? recovery =
                JsonSerializer.Deserialize<RecoveryEntry>(
                    json,
                    JsonOptions);

            if (recovery is null ||
                recovery.Date.Date != date.Date ||
                recovery.OriginalContent is null ||
                recovery.PendingContent is null)
            {
                throw new InvalidDataException(
                    "El archivo de recuperación no es válido.");
            }

            return recovery;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    #endregion

    #region Recovery Deletion

    public async Task DeleteAsync(
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            string path =
                PathHelper.GetRecoveryPath(date);

            try
            {
                File.Delete(path);
            }
            catch (DirectoryNotFoundException)
            {
                // No recovery directory exists.
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    #endregion

    #region Recovery Verification

    public bool Exists(DateTime date)
    {
        return File.Exists(
            PathHelper.GetRecoveryPath(date));
    }

    #endregion

    #region Temporary Files

    private static void TryDeleteTemporaryFile(
        string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Temporary cleanup can be retried later.
        }
        catch (UnauthorizedAccessException)
        {
            // Preserve the original operation result.
        }
    }

    #endregion
}