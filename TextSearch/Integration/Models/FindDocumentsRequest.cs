using System.Text.Json.Serialization;
using Lucene.Net.Search;

namespace TextSearch.Integration.Models;

public sealed record FindDocumentsRequest
{
    public required Dictionary<string, string[]> Terms { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required Occur OccurenceOperator { get; init; }

    public required int Limit { get; init; }
}