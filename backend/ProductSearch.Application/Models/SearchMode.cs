namespace ProductSearch.Application.Models;

public enum SearchMode
{
    /// <summary>Compares meanings (embeddings). "keep my drink hot" finds a thermos.</summary>
    Semantic,

    /// <summary>Old-style text matching (ILIKE). Only finds products that contain the typed words.</summary>
    Keyword,
}
