using System.ComponentModel.DataAnnotations;

namespace InfoTrack.SearchRanking.Models.Entities;

/// <summary>
/// Entity model for storing search history in the database
/// </summary>
public class SearchHistory
{
    /// <summary>
    /// Primary key
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// The search phrase that was used
    /// </summary>
    [Required]
    [StringLength(500)]
    public string SearchPhrase { get; set; } = string.Empty;

    /// <summary>
    /// The target URL that was searched for
    /// </summary>
    [Required]
    [StringLength(2000)]
    public string TargetUrl { get; set; } = string.Empty;

    /// <summary>
    /// Comma-separated string of positions where the URL was found
    /// </summary>
    [Required]
    [StringLength(1000)]
    public string Positions { get; set; } = "0";

    /// <summary>
    /// Timestamp when the search was performed
    /// </summary>
    [Required]
    public DateTime SearchDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Number of results that were processed
    /// </summary>
    public int ResultCount { get; set; }

    /// <summary>
    /// Whether the search was successful
    /// </summary>
    public bool IsSuccess { get; set; } = true;

    /// <summary>
    /// Error message if the search failed
    /// </summary>
    [StringLength(1000)]
    public string? ErrorMessage { get; set; }
}
