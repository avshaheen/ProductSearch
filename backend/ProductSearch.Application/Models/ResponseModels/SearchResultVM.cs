namespace ProductSearch.Application.Models.ResponseModels;

/// <summary>One product found by a search.</summary>
public class SearchResultVM
{
    public ProductVM Product { get; set; } = null!;

    /// <summary>
    /// How close in meaning, from 0 to 1 (1 = same meaning). It is 1 - cosine distance.
    /// Null for keyword search, which has no "closeness".
    /// </summary>
    public double? Score { get; set; }
}

/// <summary>Returned by GET api/search.</summary>
public class SearchResponseVM
{
    public string Query { get; set; } = string.Empty;

    public SearchMode Mode { get; set; }

    public List<SearchResultVM> Results { get; set; } = [];

    /// <summary>How long the search took on the server, in milliseconds.</summary>
    public long ElapsedMs { get; set; }
}
