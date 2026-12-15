using Pgvector;

namespace ProductSearch.Domain.Entities;

/// <summary>
/// A product in the catalog.
/// Products are short, so each one gets ONE embedding (no chunks like in Chat with PDF).
/// </summary>
public class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>For example "Electronics", "Home & Kitchen", "Sports".</summary>
    public string Category { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    /// <summary>768 numbers that describe what the product IS (made from name, category, brand and description).</summary>
    public Vector Embedding { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
