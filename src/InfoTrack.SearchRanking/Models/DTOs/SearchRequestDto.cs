using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace InfoTrack.SearchRanking.Models.DTOs;

/// <summary>
/// Request DTO for search ranking operations
/// </summary>
/// <param name="SearchPhrase">The search phrase to look for (e.g., "land registry searches")</param>
/// <param name="TargetUrl">The target URL to find in search results (e.g., "www.infotrack.co.uk")</param>
/// <param name="Fingerprint">Optional browser fingerprint data to improve scraping success</param>
public record SearchRequestDto(
    [Required(ErrorMessage = "Search phrase is required")]
    [StringLength(500, ErrorMessage = "Search phrase cannot exceed 500 characters")]
    string SearchPhrase,

    [Required(ErrorMessage = "Target URL is required")]
    [StringLength(2000, ErrorMessage = "Target URL cannot exceed 2000 characters")]
    [Url(ErrorMessage = "Please provide a valid URL")]
    string TargetUrl,

    JsonElement? Fingerprint = null
)
{
    /// <summary>
    /// Validates the search request data
    /// </summary>
    /// <returns>True if valid, false otherwise</returns>
    public bool IsValid() => 
        !string.IsNullOrWhiteSpace(SearchPhrase) && 
        !string.IsNullOrWhiteSpace(TargetUrl) &&
        SearchPhrase.Length <= 500 &&
        TargetUrl.Length <= 2000;
        
    /// <summary>
    /// Creates a normalized version of the request with trimmed values
    /// </summary>
    /// <returns>Normalized SearchRequestDto</returns>
    public SearchRequestDto Normalize() => this with
    {
        SearchPhrase = SearchPhrase.Trim(),
        TargetUrl = TargetUrl.Trim(),
        Fingerprint = Fingerprint
    };
};
