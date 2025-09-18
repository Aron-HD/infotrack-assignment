namespace InfoTrack.SearchRanking.Handlers;

public class RateLimitingHandler : DelegatingHandler
{
    private static DateTime _lastRequestTime = DateTime.MinValue;
    private static readonly SemaphoreSlim _requestSemaphore = new(1, 1);
    private readonly ILogger<RateLimitingHandler> _logger;
    private readonly TimeSpan _minimumInterval;

    public RateLimitingHandler(ILogger<RateLimitingHandler> logger, TimeSpan? minimumInterval = null)
    {
        _logger = logger;
        _minimumInterval = minimumInterval ?? TimeSpan.FromSeconds(8);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await _requestSemaphore.WaitAsync(cancellationToken);
        try
        {
            var timeSinceLastRequest = DateTime.UtcNow - _lastRequestTime;
            
            if (timeSinceLastRequest < _minimumInterval)
            {
                var additionalDelay = _minimumInterval - timeSinceLastRequest;
                _logger.LogDebug("Rate limiting: waiting {Delay}ms before request", additionalDelay.TotalMilliseconds);
                await Task.Delay(additionalDelay, cancellationToken);
            }
            
            _lastRequestTime = DateTime.UtcNow;
        }
        finally
        {
            _requestSemaphore.Release();
        }

        return await base.SendAsync(request, cancellationToken);
    }
}