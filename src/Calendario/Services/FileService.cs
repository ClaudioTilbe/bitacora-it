using System;
using System.IO;
using System.Text;
using Calendario.Helpers;

namespace Calendario.Services;

public class FileService
{
    public bool EntryExists(DateTime date)
    {
        string path = PathHelper.GetEntryPath(date);

        return File.Exists(path);
    }

    public string ReadEntry(DateTime date)
    {
        string path = PathHelper.GetEntryPath(date);

        try
        {
            return File.ReadAllText(path, Encoding.UTF8);
        }
        catch (FileNotFoundException)
        {
            return string.Empty;
        }
        catch (DirectoryNotFoundException)
        {
            return string.Empty;
        }
    }

    public bool WriteEntry(
        DateTime date,
        string content,
        bool overwrite = true)
    {
        string directory = PathHelper.GetEntryDirectory(date);
        string path = PathHelper.GetEntryPath(date);

        Directory.CreateDirectory(directory);

        if (!overwrite && File.Exists(path))
            return false;

        string temporaryPath = Path.Combine(
            directory,
            $"{Guid.NewGuid():N}.tmp");

        try
        {
            File.WriteAllText(
                temporaryPath,
                content,
                new UTF8Encoding(false));

            try
            {
                File.Move(
                    temporaryPath,
                    path,
                    overwrite);
            }
            catch (IOException)
                when (!overwrite && File.Exists(path))
            {
                return false;
            }

            return true;
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}