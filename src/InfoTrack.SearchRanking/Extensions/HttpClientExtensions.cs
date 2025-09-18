using System.Net;
using InfoTrack.SearchRanking.Strategies.Headers;
using InfoTrack.SearchRanking.Handlers;
using InfoTrack.SearchRanking.Services.Scraping;

namespace InfoTrack.SearchRanking.Extensions;

/// <summary>
/// Extension methods for configuring HttpClient services for web scraping
/// </summary>
public static class HttpClientExtensions
{
    public static IHttpClientBuilder AddGoogleScrapingHttpClient(
        this IServiceCollection services,
        IConfiguration configuration,
        string? clientName = null)
    {
        clientName ??= typeof(GoogleScrapingService).Name;

        return services
            .AddHttpClient<GoogleScrapingService>(clientName, (serviceProvider, client) =>
            {
                // Configure base settings
                var baseUrl = configuration["GoogleScraping:BaseUrl"] ?? "https://www.google.co.uk/search";
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();

                // Add cookies from configuration
                var cookie = configuration["GoogleScraping:Cookie"];
                if (!string.IsNullOrEmpty(cookie))
                {
                    client.DefaultRequestHeaders.Add("Cookie", cookie);
                }

                // Apply header strategy
                var headerStrategyFactory = serviceProvider.GetRequiredService<IHeaderStrategyFactory>();
                var strategy = headerStrategyFactory.GetDefaultStrategy();
                strategy.ApplyHeaders(client);
            })
            .WithDecompressionHandler()
            .WithRateLimiting();
    }

    public static IHttpClientBuilder WithRateLimiting(this IHttpClientBuilder builder)
    {
        return builder.AddHttpMessageHandler<RateLimitingHandler>();
    }

    public static IHttpClientBuilder WithDecompressionHandler(this IHttpClientBuilder builder)
    {
        return builder.ConfigurePrimaryHttpMessageHandler(serviceProvider => new HttpClientHandler()
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
        });
    }

    public static IServiceCollection AddScrapingHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddGoogleScrapingHttpClient(configuration, nameof(GoogleScrapingService));

        return services;
    }
}
