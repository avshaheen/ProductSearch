using System.ComponentModel.DataAnnotations;

namespace ProductSearch.Application.Models.RequestModels;

/// <summary>
/// The query string of GET api/search, for example:
/// /api/search?q=keep my coffee hot&amp;mode=Semantic&amp;category=Home &amp; Kitchen&amp;maxPrice=150
/// </summary>
public class SearchRequestVM
{
    /// <summary>What the shopper typed.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Q { get; set; } = string.Empty;

    public SearchMode Mode { get; set; } = SearchMode.Semantic;

    /// <summary>Optional filter: only this category.</summary>
    public string? Category { get; set; }

    /// <summary>Optional filter: price up to this.</summary>
    [Range(0, 99_999_999)]
    public decimal? MaxPrice { get; set; }

    /// <summary>How many results. Empty = Search:DefaultTake.</summary>
    [Range(1, 200)]
    public int? Take { get; set; }
}
