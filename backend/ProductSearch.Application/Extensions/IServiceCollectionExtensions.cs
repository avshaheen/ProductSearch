using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Pgvector.EntityFrameworkCore;
using ProductSearch.Application.Configurations;
using ProductSearch.Application.Services;
using ProductSearch.DataAccess;

namespace ProductSearch.Application.Extensions;

/// <summary>All dependency-injection registrations, grouped so Program.cs stays short.</summary>
public static class IServiceCollectionExtensions
{
    /// <summary>Reads the Ollama and Search sections of appsettings.json (and checks them at startup).</summary>
    public static IServiceCollection AddConfigs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OllamaConfigs>()
            .Bind(configuration.GetSection(OllamaConfigs.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<SearchConfigs>()
            .Bind(configuration.GetSection(SearchConfigs.SectionName))
            .ValidateDataAnnotations()
            .Validate(c => c.DefaultTake <= c.MaxTake, "Search:DefaultTake must not be bigger than Search:MaxTake.")
            .ValidateOnStart();

        return services;
    }

    /// <summary>PostgreSQL + pgvector through EF Core.</summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres is missing in appsettings.Development.json.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.UseVector()));

        return services;
    }

    /// <summary>Our own services. Each interface is mapped to the class that implements it.</summary>
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        // HttpClient used to talk to Ollama
        services.AddHttpClient(OllamaConfigs.HttpClientName, (serviceProvider, client) =>
        {
            var configs = serviceProvider.GetRequiredService<IOptions<OllamaConfigs>>().Value;
            client.BaseAddress = new Uri(configs.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(configs.TimeoutSeconds);
        });

        services.AddScoped<IEmbeddingService, OllamaEmbeddingService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISearchService, SearchService>();

        return services;
    }
}
