using System.Text.RegularExpressions;
using System.Web;

namespace InfoTrack.SearchRanking.Services.Scraping;

/// <summary>
/// Service implementation for scraping Google search results
/// </summary>
public class GoogleScrapingService : IScrapingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GoogleScrapingService> _logger;

    public GoogleScrapingService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<GoogleScrapingService> logger
    )
    {
        _httpClient = httpClientFactory.CreateClient(nameof(GoogleScrapingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string GetSearchUrl(string keywords)
    {
        var encodedQuery = HttpUtility.UrlEncode(keywords);
        var searchUrl = $"/search?start=0&filter=0&q={encodedQuery}";
        return searchUrl;
    }

    /// <inheritdoc />
    public async Task<string> GetSearchResultsAsync(string searchUrl)
    {
        try
        {
            // Apply delay
            await ApplyDelayAsync();
            
            var response = await _httpClient.GetAsync(searchUrl);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            // Check if we got an anti-bot page
            if (IsAntiBotPage(content))
            {
                _logger.LogWarning("Received anti-bot challenge page from Google. Content length: {Length}", content.Length);
                return string.Empty;
            }

            _logger.LogInformation("Successfully retrieved Google search results. Content length: {Length}", content.Length);

            return content;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request failed while scraping Google search results");
            throw new InvalidOperationException("Failed to retrieve Google search results", ex);
        }
    }

    /// <inheritdoc />
    public List<string> ExtractSearchResultUrls(string html)
    {
        try
        {
            _logger.LogDebug("Extracting URLs from HTML content");

            var urls = new List<string>();

            // Extract URLs using cite tags (primary method for Google search results)
            var citeUrls = ExtractCiteTags(html);
            urls.AddRange(citeUrls);

            _logger.LogDebug("Extracted {Count} URLs from cite tags", citeUrls.Count);

            // Remove duplicates while preserving order (CRITICAL for position accuracy)
            var uniqueUrls = new List<string>();
            var seenUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < urls.Count; i++)
            {
                var url = urls[i];
                var normalizedUrl = NormalizeUrlForComparison(url);

                if (!seenUrls.Contains(normalizedUrl))
                {
                    seenUrls.Add(normalizedUrl);
                    uniqueUrls.Add(url);

                    _logger.LogTrace("Added URL at position {Position}: {Url}", uniqueUrls.Count, url);

                    // Limit to first 100 results as per requirement
                    if (uniqueUrls.Count >= 100)
                    {
                        _logger.LogDebug("Reached maximum limit of 100 URLs");
                        break;
                    }
                }
                else
                {
                    _logger.LogTrace("Skipped duplicate URL: {Url}", url);
                }
            }


            _logger.LogInformation("Extracted {Count} unique URLs from search results in correct order", uniqueUrls.Count);
            
            // Log first few URLs for debugging position accuracy
            for (int i = 0; i < Math.Min(5, uniqueUrls.Count); i++)
            {
                _logger.LogDebug("Position {Position}: {Url}", i + 1, uniqueUrls[i]);
            }
            
            return uniqueUrls;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting URLs from HTML content");
            throw;
        }
    }

    private string NormalizeUrlForComparison(string url)
    {
        if (string.IsNullOrEmpty(url))
            return string.Empty;

        return url.ToLowerInvariant().Trim();
    }

    public List<string> ExtractPaginationLinks(string html)
    {
        //<td class="NKTSme"><a aria-label="Page 3" class="fl" href="/search?q=land+registry+search&amp;sca_esv=c86351f7882d4df3&amp;ei=vxrLaKxqi4SFsg_m_bqBBg&amp;start=20&amp;sa=N&amp;filter=0&amp;sstk=Ac65TH6iVB6jaSol7ou49IYcbYSfLZoI2Zo7XfoLXdx3RG5kdgBFWJdgmAnRNRanG-DHEEZFl22C2Iq2tzlGB63oNnKS_xc3iTGHOQ&amp;ved=2ahUKEwjsxfSG0uCPAxULQkEAHea-LmAQ8tMDegQIPRAG"><span class="SJajHc NVbCr" style="background:url(/images/nav_logo321_hr.webp) no-repeat;background-position:-74px -112px;background-size:167px;width:20px"></span>3</a></td>
        // match like td with direct > a and aria label Page n, then grab the href
        var navs = new List<string>();
        var navPattern = @"<td class=""NKTSme""><a aria-label=""Page [0-9]+"" class=""fl"" href=""([^""]+)"">";
        var navMatches = Regex.Matches(html, navPattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        foreach (Match match in navMatches)
        {
            navs.Add(match.Groups[1].Value);
        }
        return navs;
    }

    private List<string> ExtractCiteTags(string html)
    {
        var urls = new List<string>();

        // <cite class="qLRx3b tjvcx GvPZzd cHaqb" role="text">https://www.w3schools.com<span class="ylgVCe ob9lvb" role="text"> › tags › tag_cite</span></cite>
        // <cite class="qLRx3b tjvcx GvPZzd cHaqb" role="text">https://www.codingtag.com<span class="ylgVCe ob9lvb" role="text"> › cite-tag-in-html</span></cite>
        // Pattern to match cite tags within search result containers to preserve order
        // This targets the structure: <div class="tF2Cxc"> ... <a> ... <cite>URL</cite> ... </a> ... </div>
        const string searchResultPattern = @"<div[^>]*class=[""'][^""']*(?:tF2Cxc|MjjYud)[^""']*[""'][^>]*>.*?<a[^>]*>.*?<cite\b[^>]*?\brole=[""']text[""'][^>]*?>([^<]*?)(?:<span|</cite>).*?</a>.*?</div>";

        // Try the more specific pattern first to ensure we get search results in order
        var searchResultMatches = Regex.Matches(html, searchResultPattern,
            RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);
            
        _logger.LogDebug("Found {Count} cite tags in search result containers", searchResultMatches.Count);

        foreach (Match match in searchResultMatches)
        {
            var content = match.Groups[1].Value.Trim();
            var cleanUrl = ExtractUrlFromCiteContent(content);
            if (!string.IsNullOrEmpty(cleanUrl))
            {
                urls.Add(cleanUrl);
                _logger.LogTrace("Extracted URL from search result container: {Url} at position {Position}", 
                    cleanUrl, urls.Count);
            }
        }

        _logger.LogInformation("Extracted {Count} URLs from cite tags", urls.Count);
        return urls;
    }

    private static string ExtractUrlFromCiteContent(string content)
    {
        if (string.IsNullOrEmpty(content))
            return string.Empty;

        // Extract just the URL part (before any spans or other tags)
        var urlMatch = Regex.Match(content, @"(https?://[^\s<]+)", RegexOptions.IgnoreCase);
        if (urlMatch.Success)
        {
            return urlMatch.Groups[1].Value;
        }

        // If no protocol, assume it's a domain and add https://
        var domainMatch = Regex.Match(content, @"([a-zA-Z0-9][\w\-]*\.[\w\-\.]+)", RegexOptions.IgnoreCase);
        if (domainMatch.Success)
        {
            return "https://" + domainMatch.Groups[1].Value;
        }

        return string.Empty;
    }

    private static bool IsAntiBotPage(string content)
    {
        if (string.IsNullOrEmpty(content))
            return false;

        // if the content contains searchpage its valid
        if (content.Contains(@"itemtype=""http://schema.org/SearchResultsPage"""))
            return false;

        // Check for common anti-bot page indicators
        var antiBotIndicators = new[]
        {
            "var p=", // Obfuscated JavaScript often starts with this
            "challenge_version", // Google's challenge system
            "If you're having trouble accessing Google Search",
            "navigator.sendBeacon", // Common in anti-bot JavaScript
            "var g='knitsail'", // Specific Google anti-bot signature
            "var eid=", // Event ID in anti-bot systems
            "function(){", // Multiple obfuscated functions
            "var a=", // Another common obfuscation pattern
            "var b=", // Another common obfuscation pattern
            "cad=sg_b_e", // Google's anti-bot error tracking
            "SG_SS=", // Google's anti-bot session tracking
        };

        var indicatorCount = antiBotIndicators.Count(indicator => content.Contains(indicator));

        // If we find multiple indicators, it's likely an anti-bot page
        // Also check for very short content which is often a challenge page
        return indicatorCount >= 3 || (content.Length < 5000 && indicatorCount >= 1);
    }

    /// <summary>
    /// Apply delay between requests
    /// </summary>
    private async Task ApplyDelayAsync()
    {
        try
        {

            var baseDelay = 1200;

            // Add randomization to make it more human-like
            var random = new Random();
            var variation = (int)(baseDelay * 0.3); // ±30% variation
            var randomizedDelay = baseDelay + random.Next(-variation, variation);
            randomizedDelay = Math.Max(500, randomizedDelay); // Minimum 500ms delay

            _logger.LogDebug("Applying delay: {Delay}ms (base: {BaseDelay}ms)",
                randomizedDelay, baseDelay);

            await Task.Delay(randomizedDelay);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to apply strategy delay");
            // Continue without delay - don't fail the request
        }
    }

}
