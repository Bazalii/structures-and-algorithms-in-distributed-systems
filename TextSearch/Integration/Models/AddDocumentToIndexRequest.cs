namespace TextSearch.Integration.Models;

public sealed record AddDocumentToIndexRequest
{
    public required Dictionary<string, string> Document { get; init; }
}