using InfoTrack.SearchRanking.Models.DTOs;
using InfoTrack.SearchRanking.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTrack.SearchRanking.Controllers;

/// <summary>
/// API controller for search ranking operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;
    private readonly ILogger<SearchController> _logger;

    public SearchController(ISearchService searchService, ILogger<SearchController> logger)
    {
        _searchService = searchService ?? throw new ArgumentNullException(nameof(searchService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpGet("test")]
    public async Task<IActionResult> Test()
    {
        var result = await _searchService.SearchAsync(new SearchRequestDto("land registry searches", "www.infotrack.co.uk"));

        return Ok(result);
    }

    /// <summary>
    /// Perform a search ranking operation
    /// </summary>
    /// <param name="searchRequest">The search request containing phrase and target URL</param>
    /// <returns>Search result with positions found</returns>
    [HttpPost]
    public async Task<ActionResult<SearchResultDto>> Search([FromBody] SearchRequestDto searchRequest)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid search request model: {ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Received search request for phrase: '{SearchPhrase}'", searchRequest.SearchPhrase);

            var result = await _searchService.SearchAsync(searchRequest);
            
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("Search operation failed: {ErrorMessage}", result.ErrorMessage);
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in search operation");
            return StatusCode(500, SearchResultDto.Failure(
                searchRequest?.SearchPhrase ?? string.Empty,
                searchRequest?.TargetUrl ?? string.Empty,
                "An unexpected error occurred while processing your search request."
            ));
        }
    }

    /// <summary>
    /// Get search history with optional filtering
    /// </summary>
    /// <param name="searchPhrase">Optional search phrase filter</param>
    /// <param name="targetUrl">Optional target URL filter</param>
    /// <param name="days">Number of days back to search (default: 30)</param>
    /// <returns>List of search history records</returns>
    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<SearchHistoryDto>>> GetHistory(
        [FromQuery] string? searchPhrase = null,
        [FromQuery] string? targetUrl = null,
        [FromQuery] int days = 30)
    {
        try
        {
            _logger.LogInformation("Retrieving search history with filters");

            if (days <= 0 || days > 365)
            {
                return BadRequest("Days parameter must be between 1 and 365");
            }

            var history = await _searchService.GetHistoryAsync(searchPhrase, targetUrl, days);
            var historyDtos = history.Select(SearchHistoryDto.FromEntity);
            return Ok(historyDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving search history");
            return StatusCode(500, "An error occurred while retrieving search history");
        }
    }

    /// <summary>
    /// Get recent searches
    /// </summary>
    /// <param name="count">Number of recent searches to return (default: 10, max: 100)</param>
    /// <returns>List of recent search history records</returns>
    [HttpGet("recent")]
    public async Task<ActionResult<IEnumerable<SearchHistoryDto>>> GetRecentSearches([FromQuery] int count = 10)
    {
        try
        {
            if (count <= 0 || count > 100)
            {
                return BadRequest("Count parameter must be between 1 and 100");
            }

            _logger.LogInformation("Retrieving {Count} recent searches", count);

            var recentSearches = await _searchService.GetRecentSearchesAsync(count);
            var recentSearchDtos = recentSearches.Select(SearchHistoryDto.FromEntity);
            return Ok(recentSearchDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recent searches");
            return StatusCode(500, "An error occurred while retrieving recent searches");
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    /// <returns>API status</returns>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
    }
}
