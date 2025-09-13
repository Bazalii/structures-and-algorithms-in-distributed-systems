using Lucene.Net.Analysis;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Index;
using Lucene.Net.Search;
using Lucene.Net.Store;
using Lucene.Net.Util;
using TextSearch.Infrastructure.Factories;
using TextSearch.Services;


namespace TextSearch.Infrastructure.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddLucene(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var indexName = configuration["LuceneIndexName"]!;

        var indexWriter = LuceneObjectsFactory.CreateIndexWriter(indexName);

        services.AddSingleton(indexWriter);
        services.AddSingleton<ILuceneIndex, LuceneIndex>();

        return services;
    }
}