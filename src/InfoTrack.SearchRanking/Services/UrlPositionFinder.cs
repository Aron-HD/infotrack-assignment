namespace InfoTrack.SearchRanking.Services;

/// <summary>
/// Service implementation for finding URL positions in search results
/// </summary>
public class UrlPositionFinder
{
    private readonly ILogger<UrlPositionFinder> _logger;

    public UrlPositionFinder(ILogger<UrlPositionFinder> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public List<int> FindPositions(List<string> searchResultUrls, string targetUrl)
    {
        try
        {
            _logger.LogInformation("Finding positions for target URL: {TargetUrl} in {Count} search results", 
                targetUrl, searchResultUrls.Count);

            var positions = new List<int>();

            for (int i = 0; i < searchResultUrls.Count; i++)
            {
                if (IsUrlMatch(searchResultUrls[i], targetUrl))
                {
                    var position = i + 1; // Convert to 1-based position
                    positions.Add(position);
                    _logger.LogDebug("Found match at position {Position}: {Url}", position, searchResultUrls[i]);
                }
            }

            _logger.LogInformation("Found {Count} matches for target URL at positions: {Positions}", 
                positions.Count, string.Join(", ", positions));

            return positions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding URL positions");
            throw;
        }
    }

    /// <inheritdoc />
    private bool IsUrlMatch(string url, string targetUrl)
    {
        try
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(targetUrl))
            {
                return false;
            }

            // Normalize URLs for comparison
            var normalizedUrl = NormalizeUrl(url);
            var normalizedTarget = NormalizeUrl(targetUrl);

            // Check for exact match first
            if (string.Equals(normalizedUrl, normalizedTarget, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Check if the target domain is contained in the URL
            // This handles cases where the target might be "www.infotrack.co.uk" 
            // and the result might be "https://www.infotrack.co.uk/some-page"
            if (normalizedUrl.Contains(normalizedTarget, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Parse URLs and compare domains
            if (Uri.TryCreate(url, UriKind.Absolute, out var urlUri) && 
                Uri.TryCreate(EnsureScheme(targetUrl), UriKind.Absolute, out var targetUri))
            {
                return string.Equals(urlUri.Host, targetUri.Host, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error comparing URLs: {Url} vs {TargetUrl}", url, targetUrl);
            return false;
        }
    }

    private static string NormalizeUrl(string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            return string.Empty;
        }

        // Remove protocol
        var normalized = url.Replace("https://", "").Replace("http://", "");
        
        // Remove www. prefix if present
        if (normalized.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized.Substring(4);
        }

        // Remove trailing slash
        normalized = normalized.TrimEnd('/');

        return normalized.ToLowerInvariant();
    }

    private static string EnsureScheme(string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            return string.Empty;
        }

        if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && 
            !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return "https://" + url;
        }

        return url;
    }
}
