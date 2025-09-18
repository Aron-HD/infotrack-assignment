namespace InfoTrack.SearchRanking.Services;

/// <summary>
/// Service interface for finding URL positions in search results
/// </summary>
public interface IUrlPositionFinder
{
    /// <summary>
    /// Finds all positions where the target URL appears in the Google search results HTML
    /// </summary>
    /// <param name="searchResultUrls">List of search result URLs</param>
    /// <param name="targetUrl">The URL to search for</param>
    /// <returns>List of positions (1-based) where the URL was found</returns>
    List<int> FindPositions(List<string> searchResultUrls, string targetUrl);
}

