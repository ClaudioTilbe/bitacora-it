using System;
using System.Globalization;

namespace Calendario.Helpers;

public static class SearchHelper
{
    private static readonly CompareInfo Comparer =
        CultureInfo.GetCultureInfo("es-UY").CompareInfo;

    private const CompareOptions Options =
        CompareOptions.IgnoreCase |
        CompareOptions.IgnoreNonSpace;

    #region Find

    public static int FindIndex(
        string content,
        string query,
        int startIndex = 0,
        bool allowPartialMatch = false)
    {
        if (string.IsNullOrEmpty(content) ||
            string.IsNullOrWhiteSpace(query))
        {
            return -1;
        }

        if (startIndex < 0 ||
            startIndex >= content.Length)
        {
            return -1;
        }

        int position = startIndex;

        while (position < content.Length)
        {
            int index = Comparer.IndexOf(
                content,
                query,
                position,
                Options);

            if (index < 0)
                return -1;

            // Accept any occurrence in partial match mode.

            if (allowPartialMatch)
                return index;

            // Validate word boundaries.

            if (IsWholeWord(content, index, query.Length))
                return index;

            position = index + 1;
        }

        return -1;
    }

    #endregion

    #region Word Boundaries

    private static bool IsWholeWord(
        string content,
        int index,
        int length)
    {
        int endIndex = index + length;

        if (endIndex > content.Length)
            return false;

        bool validStart =
            index == 0 ||
            !IsWordCharacter(content[index - 1]);

        bool validEnd =
            endIndex == content.Length ||
            !IsWordCharacter(content[endIndex]);

        return validStart && validEnd;
    }

    private static bool IsWordCharacter(char character)
    {
        UnicodeCategory category =
            char.GetUnicodeCategory(character);

        return char.IsLetterOrDigit(character) ||
               character == '_' ||
               category == UnicodeCategory.NonSpacingMark ||
               category == UnicodeCategory.SpacingCombiningMark ||
               category == UnicodeCategory.EnclosingMark;
    }

    #endregion

    #region Count Matches

    public static int CountMatches(
        string content,
        string query,
        bool allowPartialMatch = false)
    {
        if (string.IsNullOrEmpty(content) ||
            string.IsNullOrWhiteSpace(query))
        {
            return 0;
        }

        int count = 0;

        int position = 0;

        while (position < content.Length)
        {
            int index = FindIndex(
                content,
                query,
                position,
                allowPartialMatch);

            if (index < 0)
                break;

            count++;

            position = index + Math.Max(query.Length, 1);
        }

        return count;
    }

    #endregion

    #region Preview

    public static string CreatePreview(
        string content,
        string query,
        bool allowPartialMatch = false)
    {
        if (string.IsNullOrEmpty(content))
            return string.Empty;

        const int contextLength = 100;

        int index = FindIndex(
            content,
            query,
            0,
            allowPartialMatch);

        if (index < 0)
            return string.Empty;

        int start = Math.Max(
            0,
            index - contextLength);

        int end = Math.Min(
            content.Length,
            index + query.Length + contextLength);

        string preview = content.Substring(
            start,
            end - start);

        preview = preview
            .Replace("\r\n", " ")
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Replace("\t", " ");

        if (start > 0)
        {
            preview = "..." + preview;
        }

        if (end < content.Length)
        {
            preview += "...";
        }

        return preview;
    }

    #endregion
}