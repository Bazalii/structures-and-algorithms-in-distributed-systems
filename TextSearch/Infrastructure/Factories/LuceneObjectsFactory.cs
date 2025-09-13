using Lucene.Net.Analysis;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Index;
using Lucene.Net.Store;
using Lucene.Net.Util;
using LuceneDirectory = Lucene.Net.Store.Directory;
using OpenMode = Lucene.Net.Index.OpenMode;

namespace TextSearch.Infrastructure.Factories;

public static class LuceneObjectsFactory
{
    public static IndexWriter CreateIndexWriter(string indexName)
    {
        const LuceneVersion luceneVersion = LuceneVersion.LUCENE_48;

        var indexPath = Path.Combine(Environment.CurrentDirectory, indexName);

        LuceneDirectory indexDir = FSDirectory.Open(indexPath);

        Analyzer standardAnalyzer = new StandardAnalyzer(luceneVersion);

        var indexConfig = new IndexWriterConfig(luceneVersion, standardAnalyzer)
        {
            OpenMode = OpenMode.CREATE_OR_APPEND
        };

        return new IndexWriter(indexDir, indexConfig);
    }
}