namespace InfoTrack.SearchRanking.Strategies.Headers;

/// <summary>
/// Factory interface for creating header strategies
/// </summary>
public interface IHeaderStrategyFactory
{
    /// <summary>
    /// Get the default header strategy
    /// </summary>
    /// <returns>The default header strategy instance</returns>
    IHeaderStrategy GetDefaultStrategy();
    
    /// <summary>
    /// Get a random header strategy for rotation
    /// </summary>
    /// <returns>A randomly selected header strategy</returns>
    IHeaderStrategy GetRandomStrategy();
}
