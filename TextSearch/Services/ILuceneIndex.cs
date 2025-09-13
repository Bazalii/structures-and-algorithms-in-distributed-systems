using Lucene.Net.Search;

namespace TextSearch.Services;

public interface ILuceneIndex
{
    void Write(IReadOnlyDictionary<string, string> document);

    IReadOnlyDictionary<string, string>[] Read(
        IReadOnlyDictionary<string, string[]> terms,
        Occur occurOperator,
        int limit);
}