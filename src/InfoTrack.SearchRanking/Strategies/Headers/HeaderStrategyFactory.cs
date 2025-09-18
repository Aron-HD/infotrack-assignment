namespace InfoTrack.SearchRanking.Strategies.Headers;

/// <summary>
/// Factory for creating and managing header strategies
/// </summary>
public class HeaderStrategyFactory : IHeaderStrategyFactory
{
    private readonly Dictionary<string, Func<IHeaderStrategy>> _strategies;
    private readonly IConfiguration _configuration;
    private readonly ILogger<HeaderStrategyFactory> _logger;
    private readonly Random _random;

    public HeaderStrategyFactory(IConfiguration configuration, ILogger<HeaderStrategyFactory> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _random = new Random();
        
        // Register all available strategies
        _strategies = new Dictionary<string, Func<IHeaderStrategy>>(StringComparer.OrdinalIgnoreCase)
        {
            ["Firefox"] = () => new FirefoxHeaderStrategy(),
            // ["Chrome"] = () => new ChromeHeaderStrategy() etc.
        };
        
        _logger.LogDebug("HeaderStrategyFactory initialized with {Count} strategies: {Strategies}", 
            _strategies.Count, string.Join(", ", _strategies.Keys));
    }

    public IHeaderStrategy GetDefaultStrategy()
    {   
        var firstStrategyName = _strategies.Keys.First();
        var strategy = _strategies[firstStrategyName]();

        _logger.LogInformation("Selected default header strategy: {StrategyName}", strategy.Name);

        return strategy;
    }

    public IHeaderStrategy GetRandomStrategy()
    {
        var randomStrategy = _strategies.Keys.ElementAt(_random.Next(_strategies.Keys.Count));
        var strategy = _strategies[randomStrategy]();
        
        _logger.LogInformation("Selected random header strategy: {StrategyName}", strategy.Name);
        
        return strategy;
    }
}
