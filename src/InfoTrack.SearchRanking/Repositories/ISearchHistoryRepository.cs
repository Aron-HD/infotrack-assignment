using InfoTrack.SearchRanking.Models.Entities;

namespace InfoTrack.SearchRanking.Repositories;

/// <summary>
/// Repository interface for search history operations
/// </summary>
public interface ISearchHistoryRepository
{
    /// <summary>
    /// Add a new search history record
    /// </summary>
    /// <param name="searchHistory">The search history record to add</param>
    /// <returns>The added search history record</returns>
    Task<SearchHistory> AddAsync(SearchHistory searchHistory);

    /// <summary>
    /// Get search history records with optional filtering
    /// </summary>
    /// <param name="searchPhrase">Optional search phrase filter</param>
    /// <param name="targetUrl">Optional target URL filter</param>
    /// <param name="days">Number of days back to search (default: 30)</param>
    /// <returns>List of matching search history records</returns>
    Task<IEnumerable<SearchHistory>> GetHistoryAsync(string? searchPhrase = null, string? targetUrl = null, int days = 30);

    /// <summary>
    /// Get the most recent searches
    /// </summary>
    /// <param name="count">Number of recent searches to return</param>
    /// <returns>List of recent search history records</returns>
    Task<IEnumerable<SearchHistory>> GetRecentSearchesAsync(int count = 10);

    /// <summary>
    /// Get search trends for a specific phrase and URL combination
    /// </summary>
    /// <param name="searchPhrase">The search phrase</param>
    /// <param name="targetUrl">The target URL</param>
    /// <param name="days">Number of days back to analyze</param>
    /// <returns>List of search history records for trend analysis</returns>
    Task<IEnumerable<SearchHistory>> GetTrendsAsync(string searchPhrase, string targetUrl, int days = 30);
}
