using System;
using System.IO;
using System.Text;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Services;

public sealed class BackupService
{
    #region Fields

    private static readonly Encoding Utf8 =
        new UTF8Encoding(false);

    #endregion

    #region Backup Management

    public string? CreateBackup(
        EntrySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        if (!snapshot.Exists)
            return null;

        if (snapshot.Content.Length == 0)
            return null;

        PathHelper.EnsureBackupDirectory(
            snapshot.Date);

        string backupPath =
            PathHelper.GetBackupPath(snapshot.Date);

        byte[] content =
            Utf8.GetBytes(snapshot.Content);

        using FileStream stream = new(
            backupPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        stream.Write(content);

        stream.Flush(flushToDisk: true);

        return backupPath;
    }

    #endregion
}