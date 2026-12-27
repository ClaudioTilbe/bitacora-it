using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Services;

public class ImportService
{
    private readonly FileService _fileService = new();

    public Task<ImportResult> ImportAsync(
        string sourceDirectory,
        IProgress<ImportProgress>? progress = null)
    {
        var completion = new TaskCompletionSource<ImportResult>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        Thread thread = new(() =>
        {
            try
            {
                ImportResult result = Import(
                    sourceDirectory,
                    progress);

                completion.SetResult(result);
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Name = "CalendarImportThread";

        thread.Start();

        return completion.Task;
    }

    private ImportResult Import(
        string sourceDirectory,
        IProgress<ImportProgress>? progress)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            throw new DirectoryNotFoundException(
                "No se encontró el directorio de origen.");
        }

        string[] files = Directory
            .EnumerateFiles(
                sourceDirectory,
                "*",
                SearchOption.TopDirectoryOnly)
            .OrderBy(
                file => Path.GetFileName(file),
                StringComparer.Ordinal)
            .ToArray();

        ImportResult result = new()
        {
            TotalFiles = files.Length
        };

        int processedFiles = 0;

        ReportProgress(
            progress,
            result,
            string.Empty,
            processedFiles);

        foreach (string file in files)
        {
            string fileName = Path.GetFileName(file);

            ReportProgress(
                progress,
                result,
                fileName,
                processedFiles);

            try
            {
                bool validDate = DateTime.TryParseExact(
                    fileName,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date);

                if (!validDate)
                {
                    result.SkippedFiles++;
                    continue;
                }

                if (_fileService.EntryExists(date))
                {
                    result.SkippedFiles++;
                    continue;
                }

                string plainText =
                    RtfHelper.ConvertToPlainText(file);

                bool imported = _fileService.WriteEntry(
                    date,
                    plainText,
                    overwrite: false);

                if (imported)
                {
                    result.ImportedFiles++;
                }
                else
                {
                    result.SkippedFiles++;
                }
            }
            catch (Exception ex)
            {
                result.FailedFiles++;

                result.Errors.Add(
                    $"{fileName}: {ex.Message}");
            }
            finally
            {
                processedFiles++;

                ReportProgress(
                    progress,
                    result,
                    fileName,
                    processedFiles);
            }
        }

        return result;
    }

    private static void ReportProgress(
        IProgress<ImportProgress>? progress,
        ImportResult result,
        string currentFile,
        int processedFiles)
    {
        progress?.Report(new ImportProgress
        {
            CurrentFile = currentFile,
            TotalFiles = result.TotalFiles,
            ProcessedFiles = processedFiles,
            ImportedFiles = result.ImportedFiles,
            SkippedFiles = result.SkippedFiles,
            FailedFiles = result.FailedFiles
        });
    }
}