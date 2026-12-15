using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using ProductSearch.Application.Configurations;

namespace ProductSearch.Application.Services;

/// <summary>
/// Turns text into embeddings. This app needs no chat model: search is "only" comparing embeddings.
/// The rest of the app only knows this interface (Dependency Inversion).
/// </summary>
public interface IEmbeddingService
{
    /// <summary>One embedding per product text, same order.</summary>
    Task<List<float[]>> CreateProductEmbeddingsAsync(List<string> texts, CancellationToken cancellationToken);

    /// <summary>The embedding of what the shopper typed.</summary>
    Task<float[]> CreateQueryEmbeddingAsync(string query, CancellationToken cancellationToken);

    /// <summary>Checks that Ollama is running.</summary>
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken);
}

/// <summary>IEmbeddingService implemented with Ollama running on this computer.</summary>
public class OllamaEmbeddingService : IEmbeddingService
{
    private const int BatchSize = 16;

    private readonly OllamaConfigs configs;
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator;

    public OllamaEmbeddingService(IHttpClientFactory httpClientFactory, IOptions<OllamaConfigs> options)
    {
        this.httpClientFactory = httpClientFactory;
        configs = options.Value;
        embeddingGenerator = new OllamaApiClient(httpClientFactory.CreateClient(OllamaConfigs.HttpClientName), configs.EmbeddingModel);
    }

    public async Task<List<float[]>> CreateProductEmbeddingsAsync(List<string> texts, CancellationToken cancellationToken)
    {
        var result = new List<float[]>();

        // Send the texts in small batches so Ollama isn't overloaded.
        foreach (var batch in texts.Chunk(BatchSize))
        {
            var inputs = batch.Select(text => configs.DocumentPrefix + text);
            var embeddings = await embeddingGenerator.GenerateAsync(inputs, cancellationToken: cancellationToken);
            result.AddRange(embeddings.Select(e => e.Vector.ToArray()));
        }

        return result;
    }

    public async Task<float[]> CreateQueryEmbeddingAsync(string query, CancellationToken cancellationToken)
    {
        var vector = await embeddingGenerator.GenerateVectorAsync(configs.QueryPrefix + query, cancellationToken: cancellationToken);
        return vector.ToArray();
    }

    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
    {
        try
        {
            var http = httpClientFactory.CreateClient(OllamaConfigs.HttpClientName);
            using var response = await http.GetAsync("api/tags", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
