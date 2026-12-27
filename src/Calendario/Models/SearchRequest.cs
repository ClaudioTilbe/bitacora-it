namespace Calendario.Models;

public class SearchRequest
{
    public string Query { get; set; } = string.Empty;

    public bool AllowPartialMatch { get; set; }
}