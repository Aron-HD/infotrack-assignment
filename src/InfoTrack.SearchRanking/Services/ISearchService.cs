using InfoTrack.SearchRanking.Models.DTOs;
using InfoTrack.SearchRanking.Models.Entities;

namespace InfoTrack.SearchRanking.Services;

/// <summary>
/// Main service interface for search ranking operations
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// Perform a search ranking operation
    /// </summary>
    /// <param name="searchRequest">The search request containing phrase and target URL</param>
    /// <returns>Search result with positions found</returns>
    Task<SearchResultDto> SearchAsync(SearchRequestDto searchRequest);

    /// <summary>
    /// Get search history with optional filtering
    /// </summary>
    /// <param name="searchPhrase">Optional search phrase filter</param>
    /// <param name="targetUrl">Optional target URL filter</param>
    /// <param name="days">Number of days back to search (default: 30)</param>
    /// <returns>List of search history records</returns>
    Task<IEnumerable<SearchHistory>> GetHistoryAsync(string? searchPhrase = null, string? targetUrl = null, int days = 30);

    /// <summary>
    /// Get recent searches
    /// </summary>
    /// <param name="count">Number of recent searches to return</param>
    /// <returns>List of recent search history records</returns>
    Task<IEnumerable<SearchHistory>> GetRecentSearchesAsync(int count = 10);

    /// <summary>
    /// Get search trends for analytics
    /// </summary>
    /// <param name="searchPhrase">The search phrase</param>
    /// <param name="targetUrl">The target URL</param>
    /// <param name="days">Number of days back to analyze</param>
    /// <returns>List of search history records for trend analysis</returns>
    // Task<IEnumerable<SearchHistory>> GetTrendsAsync(string searchPhrase, string targetUrl, int days = 30);
}
