using System;
using System.IO;
using System.Globalization;

namespace Calendario.Helpers;

public static class PathHelper
{
    #region Base Directories

    public static string BaseDirectory =>
        AppContext.BaseDirectory;

    public static string DataDirectory =>
        Path.Combine(BaseDirectory, "Data");

    public static string EntriesDirectory =>
        Path.Combine(DataDirectory, "Entries");

    public static string BackupsDirectory =>
        Path.Combine(BaseDirectory, "Backups");

    public static string LocksDirectory =>
        Path.Combine(DataDirectory, "Locks");

    #endregion

    #region Local Directories

    public static string LocalSettingsDirectory =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "Calendario");

    public static string SignaturesFilePath =>
        Path.Combine(
            LocalSettingsDirectory,
            "signatures.json");

    public static string RecoveryDirectory =>
        Path.Combine(
            LocalSettingsDirectory,
            "Recovery");

    #endregion

    #region Entries

    public static string GetEntryDirectory(DateTime date)
    {
        return Path.Combine(
            EntriesDirectory,
            date.ToString("yyyy", CultureInfo.InvariantCulture),
            date.ToString("MM", CultureInfo.InvariantCulture));
    }

    public static string GetEntryPath(DateTime date)
    {
        return Path.Combine(
            GetEntryDirectory(date),
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".txt");
    }

    public static string GetTemporaryEntryPath(DateTime date)
    {
        return Path.Combine(
            GetEntryDirectory(date),
            $"{date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}" +
            $".{Guid.NewGuid():N}.tmp");
    }

    #endregion

    #region Locks

    public static string GetLockPath(DateTime date)
    {
        return Path.Combine(
            LocksDirectory,
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".lock");
    }

    #endregion

    #region Backups

    public static string GetBackupDirectory(DateTime date)
    {
        return Path.Combine(
            BackupsDirectory,
            date.ToString("yyyy", CultureInfo.InvariantCulture),
            date.ToString("MM", CultureInfo.InvariantCulture),
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    public static string GetBackupPath(DateTime date)
    {
        string timestamp = DateTime.UtcNow.ToString(
            "yyyyMMdd-HHmmss-fff",
            CultureInfo.InvariantCulture);

        return Path.Combine(
            GetBackupDirectory(date),
            $"{timestamp}-{Guid.NewGuid():N}.txt");
    }

    #endregion

    #region Recovery

    public static string GetRecoveryPath(DateTime date)
    {
        return Path.Combine(
            RecoveryDirectory,
            date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".json");
    }

    #endregion

    #region Directory Management

    public static void EnsureEntryDirectory(DateTime date)
    {
        Directory.CreateDirectory(GetEntryDirectory(date));
    }

    public static void EnsureLocksDirectory()
    {
        Directory.CreateDirectory(LocksDirectory);
    }

    public static void EnsureBackupDirectory(DateTime date)
    {
        Directory.CreateDirectory(GetBackupDirectory(date));
    }

    public static void EnsureRecoveryDirectory()
    {
        Directory.CreateDirectory(RecoveryDirectory);
    }

    #endregion
}