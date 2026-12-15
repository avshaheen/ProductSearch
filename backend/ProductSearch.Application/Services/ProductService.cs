using Microsoft.EntityFrameworkCore;
using Pgvector;
using ProductSearch.Application.Exceptions;
using ProductSearch.Application.Models.RequestModels;
using ProductSearch.Application.Models.ResponseModels;
using ProductSearch.DataAccess;
using ProductSearch.Domain.Entities;

namespace ProductSearch.Application.Services;

/// <summary>
/// The product catalog. This is the "indexing" side: every time a product is saved,
/// its text is turned into an embedding and stored next to it.
/// </summary>
public interface IProductService
{
    Task<List<ProductVM>> GetAllAsync(string? category, CancellationToken cancellationToken);

    Task<ProductVM> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<List<string>> GetCategoriesAsync(CancellationToken cancellationToken);

    Task<ProductVM> CreateAsync(SaveProductVM model, CancellationToken cancellationToken);

    Task<ProductVM> UpdateAsync(Guid id, SaveProductVM model, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Adds the example products from SampleProducts.cs (skips names that already exist).</summary>
    Task<int> AddSamplesAsync(CancellationToken cancellationToken);
}

public class ProductService : IProductService
{
    private readonly AppDbContext dbContext;
    private readonly IEmbeddingService embeddingService;
    private readonly ILogger<ProductService> logger;

    public ProductService(AppDbContext dbContext, IEmbeddingService embeddingService, ILogger<ProductService> logger)
    {
        this.dbContext = dbContext;
        this.embeddingService = embeddingService;
        this.logger = logger;
    }

    public async Task<List<ProductVM>> GetAllAsync(string? category, CancellationToken cancellationToken)
    {
        var query = dbContext.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category == category);
        }

        // Select only what the page needs: the embedding (768 numbers) stays in the database.
        return await query
            .OrderBy(p => p.Category).ThenBy(p => p.Name)
            .Select(p => new ProductVM
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Brand = p.Brand,
                Description = p.Description,
                Price = p.Price,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductVM> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw AppException.NotFound("Product not found.");

        return ProductVM.FromEntity(product);
    }

    public async Task<List<string>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductVM> CreateAsync(SaveProductVM model, CancellationToken cancellationToken)
    {
        var product = NewProduct(model);

        // Make the embedding first: if Ollama is down, nothing is saved.
        var embeddings = await embeddingService.CreateProductEmbeddingsAsync([BuildEmbeddingText(product)], cancellationToken);
        product.Embedding = new Vector(embeddings[0]);

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ProductVM.FromEntity(product);
    }

    public async Task<ProductVM> UpdateAsync(Guid id, SaveProductVM model, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw AppException.NotFound("Product not found.");

        product.Name = model.Name.Trim();
        product.Category = model.Category.Trim();
        product.Brand = model.Brand.Trim();
        product.Description = model.Description.Trim();
        product.Price = model.Price;
        product.UpdatedAt = DateTime.UtcNow;

        // The text may have changed, so the embedding is made again.
        var embeddings = await embeddingService.CreateProductEmbeddingsAsync([BuildEmbeddingText(product)], cancellationToken);
        product.Embedding = new Vector(embeddings[0]);

        await dbContext.SaveChangesAsync(cancellationToken);
        return ProductVM.FromEntity(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await dbContext.Products
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted == 0)
        {
            throw AppException.NotFound("Product not found.");
        }
    }

    public async Task<int> AddSamplesAsync(CancellationToken cancellationToken)
    {
        var existingNames = await dbContext.Products.Select(p => p.Name).ToListAsync(cancellationToken);

        var products = SampleProducts.All
            .Where(s => !existingNames.Contains(s.Name))
            .Select(NewProduct)
            .ToList();

        if (products.Count == 0)
        {
            return 0;
        }

        // One call for all products (sent to Ollama in batches of 16) instead of one call each.
        var embeddings = await embeddingService.CreateProductEmbeddingsAsync(
            products.Select(BuildEmbeddingText).ToList(), cancellationToken);

        for (var i = 0; i < products.Count; i++)
        {
            products[i].Embedding = new Vector(embeddings[i]);
        }

        dbContext.Products.AddRange(products);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Added {Count} sample products", products.Count);
        return products.Count;
    }

    /// <summary>
    /// The text that is turned into the embedding. Everything that describes WHAT the product is
    /// goes in; the price does not (numbers like "79" don't carry meaning for an embedding model,
    /// so price is handled by a normal filter instead).
    /// </summary>
    private static string BuildEmbeddingText(Product product)
        => $"{product.Name}. Category: {product.Category}. Brand: {product.Brand}. {product.Description}";

    private static Product NewProduct(SaveProductVM model)
    {
        var now = DateTime.UtcNow;
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Category = model.Category.Trim(),
            Brand = model.Brand.Trim(),
            Description = model.Description.Trim(),
            Price = model.Price,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }
}
