using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Calendario.Helpers;
using Calendario.Models;

namespace Calendario.Services;

public class SearchService
{
    #region Public Methods

    public Task<SearchResponse> SearchAsync(
        string query,
        IReadOnlyDictionary<DateTime, string>? pendingEntries = null,
        IProgress<SearchProgress>? progress = null,
        CancellationToken cancellationToken = default,
        bool allowPartialMatch = false)
    {
        return Task.Run(
            () => Search(
                query,
                pendingEntries,
                progress,
                cancellationToken,
                allowPartialMatch),
            cancellationToken);
    }

    #endregion

    #region Search Processing

    private SearchResponse Search(
        string query,
        IReadOnlyDictionary<DateTime, string>? pendingEntries,
        IProgress<SearchProgress>? progress,
        CancellationToken cancellationToken,
        bool allowPartialMatch)
    {
        SearchResponse response = new();

        query = query.Trim();

        if (string.IsNullOrWhiteSpace(query))
            return response;

        string directory = PathHelper.EntriesDirectory;

        Dictionary<DateTime, string> entries = new();

        // Discover stored entries.

        if (Directory.Exists(directory))
        {
            foreach (string file in Directory.EnumerateFiles(
                directory,
                "*.txt",
                SearchOption.AllDirectories))
            {
                cancellationToken.ThrowIfCancellationRequested();

                string fileName =
                    Path.GetFileNameWithoutExtension(file);

                bool validDate = DateTime.TryParseExact(
                    fileName,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date);

                if (validDate)
                {
                    entries[date.Date] = file;
                }
            }
        }

        // Include entries that have not yet been saved.

        if (pendingEntries is not null)
        {
            foreach (var entry in pendingEntries)
            {
                entries.TryAdd(
                    entry.Key.Date,
                    PathHelper.GetEntryPath(entry.Key));
            }
        }

        var orderedEntries = entries
            .OrderByDescending(entry => entry.Key)
            .ToArray();

        response.TotalFiles = orderedEntries.Length;

        int processedFiles = 0;

        // Process entries.

        foreach (var entry in orderedEntries)
        {
            cancellationToken.ThrowIfCancellationRequested();

            DateTime date = entry.Key;

            string file = entry.Value;

            string fileName = Path.GetFileName(file);

            try
            {
                string content;

                // Read pending or stored content.

                if (pendingEntries is not null &&
                    pendingEntries.TryGetValue(
                        date,
                        out string? pendingContent))
                {
                    content = pendingContent;
                }
                else
                {
                    content = File.ReadAllText(
                        file,
                        Encoding.UTF8);
                }

                // Count search matches using the selected search mode.

                int matchCount =
                    SearchHelper.CountMatches(
                        content,
                        query,
                        allowPartialMatch);

                // Create search result.

                if (matchCount > 0)
                {
                    SearchResult result = new()
                    {
                        Date = date,

                        FilePath = file,

                        Preview = SearchHelper.CreatePreview(
                            content,
                            query,
                            allowPartialMatch),

                        MatchCount = matchCount
                    };

                    response.Results.Add(result);

                    response.TotalMatches += matchCount;
                }
            }
            catch (IOException ex)
            {
                response.Errors.Add(
                    $"{fileName}: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                response.Errors.Add(
                    $"{fileName}: {ex.Message}");
            }

            processedFiles++;

            // Limit the number of UI updates.

            if (processedFiles % 10 == 0 ||
                processedFiles == response.TotalFiles ||
                processedFiles == 1)
            {
                progress?.Report(new SearchProgress
                {
                    CurrentFile = fileName,
                    TotalFiles = response.TotalFiles,
                    ProcessedFiles = processedFiles,
                    FoundResults = response.FoundResults
                });
            }
        }

        return response;
    }

    #endregion
}