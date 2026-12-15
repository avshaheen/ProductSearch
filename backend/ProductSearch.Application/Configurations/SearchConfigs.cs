using System.ComponentModel.DataAnnotations;

namespace ProductSearch.Application.Configurations;

/// <summary>Settings from the "Search" section of appsettings.json.</summary>
public class SearchConfigs
{
    public const string SectionName = "Search";

    /// <summary>How many results when the request doesn't say.</summary>
    [Range(1, 100)]
    public int DefaultTake { get; set; } = 12;

    /// <summary>The most results one request may ask for.</summary>
    [Range(1, 200)]
    public int MaxTake { get; set; } = 50;

    /// <summary>
    /// Products further away than this (cosine distance: 0 = same meaning, 1 = unrelated) are not shown.
    /// Without it, a search for "pizza" would still return the 12 "least unrelated" products.
    /// </summary>
    [Range(0.05, 1.0)]
    public double MaxDistance { get; set; } = 0.65;

    /// <summary>How many "similar products" to show for one product.</summary>
    [Range(1, 20)]
    public int SimilarTake { get; set; } = 4;
}
