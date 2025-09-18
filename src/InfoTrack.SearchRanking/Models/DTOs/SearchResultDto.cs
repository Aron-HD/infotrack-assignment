namespace InfoTrack.SearchRanking.Models.DTOs;

/// <summary>
/// Result DTO for search ranking operations
/// </summary>
/// <param name="SearchPhrase">The search phrase that was used</param>
/// <param name="TargetUrl">The target URL that was searched for</param>
/// <param name="Positions">Comma-separated string of positions where the URL was found (e.g., "1, 10, 33" or "0")</param>
/// <param name="PositionList">List of integer positions for easier processing</param>
/// <param name="TotalResultsProcessed">Total number of search results processed</param>
/// <param name="SearchDate">Timestamp when the search was performed</param>
/// <param name="IsSuccess">Whether the search was successful</param>
/// <param name="ErrorMessage">Error message if the search failed</param>
public record SearchResultDto(
    string SearchPhrase,
    string TargetUrl,
    string Positions,
    IReadOnlyList<int> PositionList,
    int TotalResultsProcessed,
    DateTime SearchDate,
    bool IsSuccess,
    string? ErrorMessage = null
)
{
    /// <summary>
    /// Creates a successful search result
    /// </summary>
    /// <param name="searchPhrase">The search phrase used</param>
    /// <param name="targetUrl">The target URL searched for</param>
    /// <param name="positions">List of positions found</param>
    /// <param name="totalResults">Total results processed</param>
    /// <returns>Successful SearchResultDto</returns>
    public static SearchResultDto Success(
        string searchPhrase, 
        string targetUrl, 
        IReadOnlyList<int> positions, 
        int totalResults) =>
        new(
            SearchPhrase: searchPhrase,
            TargetUrl: targetUrl,
            Positions: positions.Count > 0 ? string.Join(", ", positions.OrderBy(p => p)) : "0",
            PositionList: positions,
            TotalResultsProcessed: totalResults,
            SearchDate: DateTime.UtcNow,
            IsSuccess: true,
            ErrorMessage: null
        );

    /// <summary>
    /// Creates a failed search result
    /// </summary>
    /// <param name="searchPhrase">The search phrase used</param>
    /// <param name="targetUrl">The target URL searched for</param>
    /// <param name="errorMessage">The error message</param>
    /// <returns>Failed SearchResultDto</returns>
    public static SearchResultDto Failure(
        string searchPhrase, 
        string targetUrl, 
        string errorMessage) =>
        new(
            SearchPhrase: searchPhrase,
            TargetUrl: targetUrl,
            Positions: "0",
            PositionList: Array.Empty<int>(),
            TotalResultsProcessed: 0,
            SearchDate: DateTime.UtcNow,
            IsSuccess: false,
            ErrorMessage: errorMessage
        );

    /// <summary>
    /// Indicates whether any positions were found
    /// </summary>
    public bool HasPositions => PositionList.Count > 0;

    /// <summary>
    /// Gets the best (lowest) position found, or null if none
    /// </summary>
    public int? BestPosition => PositionList.Count > 0 ? PositionList.Min() : null;

    /// <summary>
    /// Gets the total number of positions found
    /// </summary>
    public int PositionCount => PositionList.Count;
};
