namespace InfoTrack.SearchRanking.Models.DTOs;

/// <summary>
/// Search history DTO for API responses
/// </summary>
/// <param name="Id">Unique identifier for the search record</param>
/// <param name="SearchPhrase">The search phrase that was used</param>
/// <param name="TargetUrl">The target URL that was searched for</param>
/// <param name="Positions">Comma-separated string of positions where the URL was found</param>
/// <param name="SearchDate">Timestamp when the search was performed</param>
/// <param name="ResultCount">Number of results that were processed</param>
/// <param name="IsSuccess">Whether the search was successful</param>
/// <param name="ErrorMessage">Error message if the search failed</param>
public record SearchHistoryDto(
    int Id,
    string SearchPhrase,
    string TargetUrl,
    string Positions,
    DateTime SearchDate,
    int ResultCount,
    bool IsSuccess,
    string? ErrorMessage = null
)
{
    /// <summary>
    /// Gets the position list as integers
    /// </summary>
    public IReadOnlyList<int> PositionList =>
        Positions == "0" || string.IsNullOrWhiteSpace(Positions)
            ? []
            : Positions.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(p => int.TryParse(p.Trim(), out var pos) ? pos : 0)
                      .Where(p => p > 0)
                      .ToArray();

    /// <summary>
    /// Indicates whether any positions were found
    /// </summary>
    public bool HasPositions => Positions != "0" && !string.IsNullOrWhiteSpace(Positions);

    /// <summary>
    /// Gets the best (lowest) position found, or null if none
    /// </summary>
    public int? BestPosition
    {
        get
        {
            var positions = PositionList;
            return positions.Count > 0 ? positions.Min() : null;
        }
    }

    /// <summary>
    /// Gets the total number of positions found
    /// </summary>
    public int PositionCount => PositionList.Count;

    /// <summary>
    /// Creates a SearchHistoryDto from a SearchHistory entity
    /// </summary>
    /// <param name="entity">The SearchHistory entity</param>
    /// <returns>SearchHistoryDto</returns>
    public static SearchHistoryDto FromEntity(Entities.SearchHistory entity) =>
        new(
            Id: entity.Id,
            SearchPhrase: entity.SearchPhrase,
            TargetUrl: entity.TargetUrl,
            Positions: entity.Positions,
            SearchDate: entity.SearchDate,
            ResultCount: entity.ResultCount,
            IsSuccess: entity.IsSuccess,
            ErrorMessage: entity.ErrorMessage
        );

    /// <summary>
    /// Converts this DTO to a SearchHistory entity
    /// </summary>
    /// <returns>SearchHistory entity</returns>
    public Entities.SearchHistory ToEntity() =>
        new()
        {
            Id = Id,
            SearchPhrase = SearchPhrase,
            TargetUrl = TargetUrl,
            Positions = Positions,
            SearchDate = SearchDate,
            ResultCount = ResultCount,
            IsSuccess = IsSuccess,
            ErrorMessage = ErrorMessage
        };
};
