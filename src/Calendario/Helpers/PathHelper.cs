using System;
using System.IO;
using System.Globalization;

namespace Calendario.Helpers;

public static class PathHelper
{
    public static string BaseDirectory =>
        AppContext.BaseDirectory;

    public static string DataDirectory =>
        Path.Combine(BaseDirectory, "Data");

    public static string EntriesDirectory =>
        Path.Combine(DataDirectory, "Entries");

    public static string BackupsDirectory =>
        Path.Combine(BaseDirectory, "Backups");

    public static string LocalSettingsDirectory =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "Calendario");

    public static string SignaturesFilePath =>
    Path.Combine(
        LocalSettingsDirectory,
        "signatures.json");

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
}