namespace InfoTrack.SearchRanking.Services.Scraping;

/// <summary>
/// Service interface for scraping Google search results
/// </summary>
public interface IScrapingService
{
    string GetSearchUrl(string keywords);

    /// <summary>
    /// Scrape Google search results for the given search phrase
    /// </summary>
    /// <param name="targetUrl">The phrase to search for</param>
    /// <returns>HTML content of the Google search results page</returns>
    Task<string> GetSearchResultsAsync(string searchUrl);

    /// <summary>
    /// Extract search result URLs from Google search results HTML
    /// </summary>
    /// <param name="html">The HTML content from Google search results</param>
    /// <returns>List of URLs found in the search results</returns>
    List<string> ExtractSearchResultUrls(string html);

    List<string> ExtractPaginationLinks(string html);
}
