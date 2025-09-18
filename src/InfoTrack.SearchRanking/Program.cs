using System.Net;
using System.Text;
using InfoTrack.SearchRanking.Extensions;
using InfoTrack.SearchRanking.Handlers;
using InfoTrack.SearchRanking.Repositories;
using InfoTrack.SearchRanking.Services;
using InfoTrack.SearchRanking.Services.Scraping;
using InfoTrack.SearchRanking.Strategies.Headers;

// Register encoding providers for additional character sets like windows-1252
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// Configure built-in logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Set logging levels
if (builder.Environment.IsDevelopment())
{
    builder.Logging.SetMinimumLevel(LogLevel.Information);
}
else
{
    builder.Logging.SetMinimumLevel(LogLevel.Warning);
}

// Add services to the container.
builder.Services.AddControllers();

// Add Problem Details support for better error responses
builder.Services.AddProblemDetails();

// Register error handling services
builder.Services.AddSingleton<GlobalExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Register header strategy services
builder.Services.AddSingleton<IHeaderStrategyFactory, HeaderStrategyFactory>();

// Configure CORS for SPA
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSPA", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
         ?? [
            "http://localhost:3000",
            "https://localhost:3000"
        ];
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register a shared cookie container for Google requests
builder.Services.AddSingleton<CookieContainer>();

// Register rate limiting handler as singleton to maintain shared state
builder.Services.AddSingleton<RateLimitingHandler>();

// Register HttpClient with comprehensive scraping configuration
builder.Services.AddScrapingHttpClients(builder.Configuration);
builder.Services.AddRepositories();

// Register application services
builder.Services.AddScoped<IScrapingService, GoogleScrapingService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddSingleton<UrlPositionFinder>();
builder.Services.AddSingleton<ISearchHistoryRepository, InMemorySearchHistoryRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.

// Add global exception handling
app
    .UseExceptionHandler()
    // .UseMiddleware<CustomMiddleware>()
    .UseHttpsRedirection()
    .UseCors("AllowSPA")
    .UseAuthorization();
    //.UseStaticFiles();

// Serve Vue.js built files from wwwroot/dist

app.MapControllers();

// Fallback for SPA routing - serve from dist folder when built
if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "dist", "index.html")))
{
    app.MapFallbackToFile("dist/index.html");
}
else
{
    app.MapFallbackToFile("index.html");
}

// Ensure database is created
// using (var scope = app.Services.CreateScope())
// {
//     var dbContext = scope.ServiceProvider.GetRequiredService<SearchRankingDbContext>();
//     dbContext.Database.EnsureCreated();
// }

app.Run();
