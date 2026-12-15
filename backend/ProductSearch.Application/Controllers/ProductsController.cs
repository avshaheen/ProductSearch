using Microsoft.AspNetCore.Mvc;
using ProductSearch.Application.Models.RequestModels;
using ProductSearch.Application.Models.ResponseModels;
using ProductSearch.Application.Services;

namespace ProductSearch.Application.Controllers;

/// <summary>The product catalog. Used by the "Products" page.</summary>
[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService productService;
    private readonly ISearchService searchService;

    public ProductsController(IProductService productService, ISearchService searchService)
    {
        this.productService = productService;
        this.searchService = searchService;
    }

    // GET api/products?category=Electronics
    [HttpGet]
    public Task<List<ProductVM>> GetAll([FromQuery] string? category, CancellationToken cancellationToken)
        => productService.GetAllAsync(category, cancellationToken);

    // GET api/products/{id}
    [HttpGet("{id:guid}")]
    public Task<ProductVM> GetById(Guid id, CancellationToken cancellationToken)
        => productService.GetByIdAsync(id, cancellationToken);

    // GET api/products/categories
    [HttpGet("categories")]
    public Task<List<string>> GetCategories(CancellationToken cancellationToken)
        => productService.GetCategoriesAsync(cancellationToken);

    // GET api/products/{id}/similar
    [HttpGet("{id:guid}/similar")]
    public Task<List<SearchResultVM>> GetSimilar(Guid id, CancellationToken cancellationToken)
        => searchService.GetSimilarAsync(id, cancellationToken);

    // POST api/products
    [HttpPost]
    public Task<ProductVM> Create(SaveProductVM model, CancellationToken cancellationToken)
        => productService.CreateAsync(model, cancellationToken);

    // PUT api/products/{id}
    [HttpPut("{id:guid}")]
    public Task<ProductVM> Update(Guid id, SaveProductVM model, CancellationToken cancellationToken)
        => productService.UpdateAsync(id, model, cancellationToken);

    // DELETE api/products/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    // POST api/products/samples  -> adds the example products, returns how many were added
    [HttpPost("samples")]
    public async Task<object> AddSamples(CancellationToken cancellationToken)
        => new { added = await productService.AddSamplesAsync(cancellationToken) };
}
