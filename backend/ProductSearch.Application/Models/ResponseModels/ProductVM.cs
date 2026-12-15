using ProductSearch.Domain.Entities;

namespace ProductSearch.Application.Models.ResponseModels;

/// <summary>A product as the frontend sees it (no embedding: 768 numbers the browser doesn't need).</summary>
public class ProductVM
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public static ProductVM FromEntity(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Category = product.Category,
        Brand = product.Brand,
        Description = product.Description,
        Price = product.Price,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt,
    };
}
