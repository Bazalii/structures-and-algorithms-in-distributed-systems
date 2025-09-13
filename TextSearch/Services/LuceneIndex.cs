using Lucene.Net.Documents;
using Lucene.Net.Index;
using Lucene.Net.Search;

namespace TextSearch.Services;

public class LuceneIndex(
    IndexWriter indexWriter)
    : ILuceneIndex
{
    public void Write(IReadOnlyDictionary<string, string> document)
    {
        var luceneDocument = new Document();

        foreach (var (key, value) in document)
        {
            luceneDocument.Add(new TextField(key, value, Field.Store.YES));
        }

        indexWriter.AddDocument(luceneDocument);
        indexWriter.Commit();
    }

    public IReadOnlyDictionary<string, string>[] Read(
        IReadOnlyDictionary<string, string[]> terms,
        Occur occurOperator,
        int limit)
    {
        var luceneQuery = BuildMultiFieldQueryFromTerms(terms, occurOperator);

        var reader = indexWriter.GetReader(applyAllDeletes: true);
        var indexSearcher = new IndexSearcher(reader);

        var foundDocuments = indexSearcher
            .Search(luceneQuery, n: limit)
            .ScoreDocs
            .Select(scoreDoc => indexSearcher.Doc(scoreDoc.Doc))
            .ToArray();

        return GetActualDocuments(foundDocuments);
    }

    private static Query BuildMultiFieldQueryFromTerms(
        IReadOnlyDictionary<string, string[]> fieldTerms,
        Occur occurOperator)
    {
        var finalQuery = new BooleanQuery();

        foreach (var (field, terms) in fieldTerms)
        {
            var fieldQuery = new BooleanQuery();

            foreach (var term in terms)
            {
                var termQuery = new TermQuery(new Term(field, term));
                fieldQuery.Add(termQuery, Occur.SHOULD);
            }

            finalQuery.Add(fieldQuery, occurOperator);
        }

        return finalQuery;
    }

    private Dictionary<string, string>[] GetActualDocuments(Document[] documents) =>
        documents
            .Select(document => document.Fields.ToDictionary(
                field => field.Name,
                field => field.GetStringValue()))
            .ToArray();
}