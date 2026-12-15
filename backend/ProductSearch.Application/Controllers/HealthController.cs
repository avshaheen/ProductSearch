using ProductSearch.Application.Services;
using ProductSearch.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace ProductSearch.Application.Controllers;

/// <summary>Quick check that the database and Ollama can be reached. Open /api/health in the browser.</summary>
[Route("api/[controller]")]
[ApiController]
public class HealthController : ControllerBase
{
    private readonly AppDbContext dbContext;
    private readonly IEmbeddingService embeddingService;

    public HealthController(AppDbContext dbContext, IEmbeddingService embeddingService)
    {
        this.dbContext = dbContext;
        this.embeddingService = embeddingService;
    }

    // GET api/health
    [HttpGet]
    public async Task<object> Get(CancellationToken cancellationToken)
    {
        var databaseOk = await dbContext.Database.CanConnectAsync(cancellationToken);
        var ollamaOk = await embeddingService.IsAvailableAsync(cancellationToken);

        return new
        {
            database = databaseOk ? "OK" : "NOT REACHABLE - is PostgreSQL running?",
            ollama = ollamaOk ? "OK" : "NOT REACHABLE - is the Ollama app running?",
        };
    }
}
