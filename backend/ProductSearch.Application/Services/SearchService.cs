using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using ProductSearch.Application.Configurations;
using ProductSearch.Application.Exceptions;
using ProductSearch.Application.Models;
using ProductSearch.Application.Models.RequestModels;
using ProductSearch.Application.Models.ResponseModels;
using ProductSearch.DataAccess;
using ProductSearch.Domain.Entities;

namespace ProductSearch.Application.Services;

/// <summary>
/// Finding products. Two ways, so you can compare them:
///   Semantic: question -> embedding -> products with the closest embeddings (pgvector)
///   Keyword:  products whose text contains the typed words (SQL ILIKE)
/// </summary>
public interface ISearchService
{
    Task<SearchResponseVM> SearchAsync(SearchRequestVM request, CancellationToken cancellationToken);

    /// <summary>"You may also like": products whose embedding is closest to this product's embedding.</summary>
    Task<List<SearchResultVM>> GetSimilarAsync(Guid productId, CancellationToken cancellationToken);
}

public class SearchService : ISearchService
{
    private readonly AppDbContext dbContext;
    private readonly IEmbeddingService embeddingService;
    private readonly SearchConfigs configs;
    private readonly ILogger<SearchService> logger;

    public SearchService(AppDbContext dbContext, IEmbeddingService embeddingService, IOptions<SearchConfigs> options, ILogger<SearchService> logger)
    {
        this.dbContext = dbContext;
        this.embeddingService = embeddingService;
        configs = options.Value;
        this.logger = logger;
    }

    public async Task<SearchResponseVM> SearchAsync(SearchRequestVM request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var text = request.Q.Trim();
        var take = Math.Min(request.Take ?? configs.DefaultTake, configs.MaxTake);

        // The same filters are used by both kinds of search.
        var products = ApplyFilters(dbContext.Products.AsNoTracking(), request);

        var results = request.Mode == SearchMode.Semantic
            ? await SemanticSearchAsync(products, text, take, cancellationToken)
            : await KeywordSearchAsync(products, text, take, cancellationToken);

        logger.LogInformation("{Mode} search \"{Query}\": {Count} results. Scores: {Scores}",
            request.Mode, text, results.Count, string.Join(", ", results.Select(r => r.Score?.ToString("0.000") ?? "-")));

        return new SearchResponseVM
        {
            Query = text,
            Mode = request.Mode,
            Results = results,
            ElapsedMs = stopwatch.ElapsedMilliseconds,
        };
    }

    public async Task<List<SearchResultVM>> GetSimilarAsync(Guid productId, CancellationToken cancellationToken)
    {
        // No AI call needed: the product's own embedding is the "question".
        var embedding = await dbContext.Products
            .Where(p => p.Id == productId)
            .Select(p => p.Embedding)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.NotFound("Product not found.");

        var rows = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id != productId)
            .Select(p => new { Product = p, Distance = p.Embedding.CosineDistance(embedding) })
            .OrderBy(x => x.Distance)
            .Take(configs.SimilarTake)
            .ToListAsync(cancellationToken);

        return rows.Select(x => ToResult(x.Product, x.Distance)).ToList();
    }

    /// <summary>Products closest in meaning to the text.</summary>
    private async Task<List<SearchResultVM>> SemanticSearchAsync(
        IQueryable<Product> products, string text, int take, CancellationToken cancellationToken)
    {
        // 1. What the shopper typed -> embedding
        var queryEmbedding = new Vector(await embeddingService.CreateQueryEmbeddingAsync(text, cancellationToken));

        // 2. PostgreSQL sorts the products by cosine distance to it (uses the HNSW index)
        var rows = await products
            .Select(p => new { Product = p, Distance = p.Embedding.CosineDistance(queryEmbedding) })
            .Where(x => x.Distance <= configs.MaxDistance) // drop products that are not about it at all
            .OrderBy(x => x.Distance)                       // closest meaning first
            .Take(take)
            .ToListAsync(cancellationToken);

        return rows.Select(x => ToResult(x.Product, x.Distance)).ToList();
    }

    /// <summary>Products whose name, brand, category or description contain EVERY typed word.</summary>
    private static async Task<List<SearchResultVM>> KeywordSearchAsync(
        IQueryable<Product> products, string text, int take, CancellationToken cancellationToken)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        foreach (var word in words)
        {
            var pattern = $"%{EscapeLike(word)}%";
            products = products.Where(p =>
                EF.Functions.ILike(p.Name, pattern, "\\") ||
                EF.Functions.ILike(p.Brand, pattern, "\\") ||
                EF.Functions.ILike(p.Category, pattern, "\\") ||
                EF.Functions.ILike(p.Description, pattern, "\\"));
        }

        var found = await products.OrderBy(p => p.Name).Take(take).ToListAsync(cancellationToken);
        return found.Select(p => new SearchResultVM { Product = ProductVM.FromEntity(p), Score = null }).ToList();
    }

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> products, SearchRequestVM request)
    {
        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var category = request.Category.Trim();
            products = products.Where(p => p.Category == category);
        }

        if (request.MaxPrice is not null)
        {
            var maxPrice = request.MaxPrice.Value;
            products = products.Where(p => p.Price <= maxPrice);
        }

        return products;
    }

    private static SearchResultVM ToResult(Product product, double distance) => new()
    {
        Product = ProductVM.FromEntity(product),
        Score = Math.Round(1 - distance, 3), // distance 0.2 -> score 0.8
    };

    /// <summary>In LIKE patterns % and _ are wildcards: escape them so they are searched as normal characters.</summary>
    private static string EscapeLike(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
