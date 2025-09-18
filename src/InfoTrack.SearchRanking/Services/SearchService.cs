using InfoTrack.SearchRanking.Models.DTOs;
using InfoTrack.SearchRanking.Models.Entities;
using InfoTrack.SearchRanking.Repositories;
using InfoTrack.SearchRanking.Services.Scraping;

namespace InfoTrack.SearchRanking.Services;

/// <summary>
/// Main service implementation for search ranking operations
/// </summary>
public class SearchService : ISearchService
{
    private readonly IScrapingService _googleScrapingService;
    private readonly UrlPositionFinder _urlPositionFinder;
    private readonly ISearchHistoryRepository _searchHistoryRepository;
    private readonly ILogger<SearchService> _logger;

    public SearchService(
        IScrapingService googleScrapingService,
        UrlPositionFinder urlPositionFinder,
        ISearchHistoryRepository searchHistoryRepository,
        ILogger<SearchService> logger
    )
    {
        _googleScrapingService = googleScrapingService ?? throw new ArgumentNullException(nameof(googleScrapingService));
        _urlPositionFinder = urlPositionFinder ?? throw new ArgumentNullException(nameof(urlPositionFinder));
        _searchHistoryRepository = searchHistoryRepository ?? throw new ArgumentNullException(nameof(searchHistoryRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<SearchResultDto> SearchAsync(SearchRequestDto searchRequest)
    {
        // Normalize the request
        var normalizedRequest = searchRequest.Normalize();

        SearchResultDto result;

        try
        {
            _logger.LogInformation("Starting search for phrase: '{SearchPhrase}' with target URL: '{TargetUrl}'",
                normalizedRequest.SearchPhrase, normalizedRequest.TargetUrl);

            var searchUrl = _googleScrapingService.GetSearchUrl(normalizedRequest.SearchPhrase);

            // Step 1: Scrape first Google search page
            var htmlContent = await _googleScrapingService.GetSearchResultsAsync(searchUrl);

            // Step 2: Extract URLs from the HTML
            var searchResultUrls = _googleScrapingService.ExtractSearchResultUrls(htmlContent);

            // Step 3: Handle pagination
            // var links = _googleScrapingService.ExtractPaginationLinks(htmlContent).ToList();

            // foreach (var link in links)
            // {
            //     _logger.LogInformation("Following pagination link: {Link}", link);
            //     var pageHtml = await _googleScrapingService.GetSearchResultsAsync(link);
            //     var pageUrls = _googleScrapingService.ExtractSearchResultUrls(pageHtml);
            //     searchResultUrls.AddRange(pageUrls);
            // }

            _logger.LogInformation("Extracted {Count} URLs from Google search results", searchResultUrls.Count);

            // Step 4: Find positions of the target URL
            var positions = _urlPositionFinder.FindPositions(searchResultUrls, normalizedRequest.TargetUrl);

            result = SearchResultDto.Success(
                normalizedRequest.SearchPhrase,
                normalizedRequest.TargetUrl,
                positions.AsReadOnly(),
                searchResultUrls.Count
            );

            _logger.LogInformation("Search completed successfully. Target URL found at positions: {Positions}", result.Positions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing search operation");

            result = SearchResultDto.Failure(
                normalizedRequest.SearchPhrase,
                normalizedRequest.TargetUrl,
                ex.Message
            );
        }

        // Step 4: Save search history
        await SaveSearchResult(result);

        return result;
    }

    private async Task SaveSearchResult(SearchResultDto result)
    {
        try
        {
            var searchHistory = new SearchHistory
            {
                SearchPhrase = result.SearchPhrase,
                TargetUrl = result.TargetUrl,
                Positions = result.Positions,
                SearchDate = result.SearchDate,
                ResultCount = result.TotalResultsProcessed,
                IsSuccess = result.IsSuccess,
                ErrorMessage = result.ErrorMessage
            };

            await _searchHistoryRepository.AddAsync(searchHistory);
            _logger.LogInformation("Search history saved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to save search history, but continuing with response");
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<SearchHistory>> GetHistoryAsync(string? searchPhrase = null, string? targetUrl = null, int days = 30)
    {
        try
        {
            _logger.LogInformation("Retrieving search history with filters - Phrase: {SearchPhrase}, URL: {TargetUrl}, Days: {Days}", 
                searchPhrase, targetUrl, days);

            return await _searchHistoryRepository.GetHistoryAsync(searchPhrase, targetUrl, days);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving search history");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<SearchHistory>> GetRecentSearchesAsync(int count = 10)
    {
        try
        {
            _logger.LogInformation("Retrieving {Count} recent searches", count);
            return await _searchHistoryRepository.GetRecentSearchesAsync(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recent searches");
            throw;
        }
    }
}
