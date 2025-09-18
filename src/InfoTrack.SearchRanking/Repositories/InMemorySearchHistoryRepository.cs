using InfoTrack.SearchRanking.Models.Entities;
using System.Collections.Concurrent;

namespace InfoTrack.SearchRanking.Repositories;

/// <summary>
/// In-memory implementation of search history repository for testing/prototyping
/// </summary>
public class InMemorySearchHistoryRepository : ISearchHistoryRepository
{
    private readonly ConcurrentDictionary<int, SearchHistory> _searchHistories = new();
    private readonly ILogger<InMemorySearchHistoryRepository> _logger;
    private int _nextId = 1;

    public InMemorySearchHistoryRepository(ILogger<InMemorySearchHistoryRepository> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        
        // Seed with some sample data
        SeedData();
    }

    /// <inheritdoc />
    public Task<SearchHistory> AddAsync(SearchHistory searchHistory)
    {
        try
        {
            searchHistory.Id = Interlocked.Increment(ref _nextId);
            searchHistory.SearchDate = DateTime.UtcNow;
            
            _searchHistories.TryAdd(searchHistory.Id, searchHistory);
            
            _logger.LogInformation("Added search history record with ID: {Id}", searchHistory.Id);
            return Task.FromResult(searchHistory);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding search history record");
            throw;
        }
    }

    /// <inheritdoc />
    public Task<IEnumerable<SearchHistory>> GetHistoryAsync(string? searchPhrase = null, string? targetUrl = null, int days = 30)
    {
        try
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            
            var query = _searchHistories.Values
                .Where(h => h.SearchDate >= cutoffDate);

            if (!string.IsNullOrEmpty(searchPhrase))
            {
                query = query.Where(h => h.SearchPhrase.Contains(searchPhrase, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(targetUrl))
            {
                query = query.Where(h => h.TargetUrl.Contains(targetUrl, StringComparison.OrdinalIgnoreCase));
            }

            var results = query
                .OrderByDescending(h => h.SearchDate)
                .ToList();

            _logger.LogInformation("Retrieved {Count} search history records", results.Count);
            return Task.FromResult<IEnumerable<SearchHistory>>(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving search history");
            throw;
        }
    }

    /// <inheritdoc />
    public Task<IEnumerable<SearchHistory>> GetRecentSearchesAsync(int count = 10)
    {
        try
        {
            var results = _searchHistories.Values
                .OrderByDescending(h => h.SearchDate)
                .Take(count)
                .ToList();

            _logger.LogInformation("Retrieved {Count} recent search records", results.Count);
            return Task.FromResult<IEnumerable<SearchHistory>>(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recent searches");
            throw;
        }
    }

    /// <inheritdoc />
    public Task<IEnumerable<SearchHistory>> GetTrendsAsync(string searchPhrase, string targetUrl, int days = 30)
    {
        try
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            
            var results = _searchHistories.Values
                .Where(h => h.SearchPhrase.Equals(searchPhrase, StringComparison.OrdinalIgnoreCase) && 
                           h.TargetUrl.Equals(targetUrl, StringComparison.OrdinalIgnoreCase) && 
                           h.SearchDate >= cutoffDate)
                .OrderBy(h => h.SearchDate)
                .ToList();

            _logger.LogInformation("Retrieved {Count} trend records for phrase: {SearchPhrase}, URL: {TargetUrl}", 
                results.Count, searchPhrase, targetUrl);
            
            return Task.FromResult<IEnumerable<SearchHistory>>(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving trends data");
            throw;
        }
    }

    private void SeedData()
    {
        var sampleData = new[]
        {
            new SearchHistory
            {
                Id = Interlocked.Increment(ref _nextId),
                SearchPhrase = "land registry searches",
                TargetUrl = "www.infotrack.co.uk",
                Positions = "1, 15, 42",
                SearchDate = DateTime.UtcNow.AddHours(-1),
                ResultCount = 100,
                IsSuccess = true
            },
            new SearchHistory
            {
                Id = Interlocked.Increment(ref _nextId),
                SearchPhrase = "property searches",
                TargetUrl = "www.infotrack.co.uk",
                Positions = "3, 28",
                SearchDate = DateTime.UtcNow.AddHours(-3),
                ResultCount = 100,
                IsSuccess = true
            },
            new SearchHistory
            {
                Id = Interlocked.Increment(ref _nextId),
                SearchPhrase = "conveyancing software",
                TargetUrl = "www.infotrack.co.uk",
                Positions = "0",
                SearchDate = DateTime.UtcNow.AddHours(-5),
                ResultCount = 100,
                IsSuccess = true
            }
        };

        foreach (var item in sampleData)
        {
            _searchHistories.TryAdd(item.Id, item);
        }
    }
}
