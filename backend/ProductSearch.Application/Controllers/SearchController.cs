using Microsoft.AspNetCore.Mvc;
using ProductSearch.Application.Models.RequestModels;
using ProductSearch.Application.Models.ResponseModels;
using ProductSearch.Application.Services;

namespace ProductSearch.Application.Controllers;

/// <summary>The search box. Used by the "Search" page.</summary>
[Route("api/[controller]")]
[ApiController]
public class SearchController : ControllerBase
{
    private readonly ISearchService searchService;

    public SearchController(ISearchService searchService)
    {
        this.searchService = searchService;
    }

    // GET api/search?q=keep my coffee hot&mode=Semantic&category=Home %26 Kitchen&maxPrice=150&take=12
    [HttpGet]
    public Task<SearchResponseVM> Search([FromQuery] SearchRequestVM request, CancellationToken cancellationToken)
        => searchService.SearchAsync(request, cancellationToken);
}
