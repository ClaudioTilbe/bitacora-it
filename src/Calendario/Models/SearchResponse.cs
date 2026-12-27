using System.Collections.Generic;

namespace Calendario.Models;

public class SearchResponse
{
    public List<SearchResult> Results { get; } = new();

    public List<string> Errors { get; } = new();

    public int TotalFiles { get; set; }

    public int TotalMatches { get; set; }

    public int FoundResults => Results.Count;
}