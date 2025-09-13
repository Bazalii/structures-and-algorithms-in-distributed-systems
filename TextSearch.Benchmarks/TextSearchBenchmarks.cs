using BenchmarkDotNet.Attributes;
using Lucene.Net.Search;
using TextSearch.Infrastructure.Factories;
using TextSearch.Services;

namespace TextSearch.Benchmarks;

[HtmlExporter]
[MinInvokeCount(3), InvocationCount(16)]
[MinWarmupCount(3), MaxWarmupCount(5)]
[MinIterationCount(3), MaxIterationCount(5)]
public class TextSearchBenchmarks
{
    private readonly LuceneIndex _luceneIndex;

    public static Dictionary<string, string>[] DocumentsForBenchmarks => DocumentsCreator.CreateDocuments(
        numberOfDocuments: 100, stringLength: 50, numberOfProperties: 10);

    public static object[][] ParametersForSearch => new object[][]
    {
        [new Dictionary<string, string[]> { { "field1", ["value1"] } }, Occur.SHOULD, 100],
        [new Dictionary<string, string[]> { { "field1", ["value1"] }, { "field2", ["123"] } }, Occur.MUST, 10],
    };

    public TextSearchBenchmarks()
    {
        const string indexName = "lucene-index";

        var indexWriter = LuceneObjectsFactory.CreateIndexWriter(indexName);
        _luceneIndex = new LuceneIndex(indexWriter);
    }

    [Benchmark]
    [ArgumentsSource(nameof(DocumentsForBenchmarks))]
    public void InsertionBenchmark(Dictionary<string, string> document)
    {
        _luceneIndex.Write(document);
    }

    [Benchmark]
    [ArgumentsSource(nameof(ParametersForSearch))]
    public IReadOnlyDictionary<string, string>[] SearchBenchmark(
        Dictionary<string, string[]> terms,
        Occur occurOperator,
        int limit)
    {
        return _luceneIndex.Read(terms, occurOperator, limit);
    }
}