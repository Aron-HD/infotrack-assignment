namespace InfoTrack.SearchRanking.Strategies.Headers;

/// <summary>
/// Interface for different header configuration strategies
/// </summary>
public interface IHeaderStrategy
{
    /// <summary>
    /// The name/identifier of this strategy
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Apply headers to an HttpClient
    /// </summary>
    /// <param name="client">The HttpClient to configure</param>
    void ApplyHeaders(HttpClient client);
}
