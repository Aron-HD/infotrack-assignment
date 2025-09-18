using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Diagnostics;

namespace InfoTrack.SearchRanking.Handlers;

/// <summary>
/// Global exception handler for .NET 8+ using IExceptionHandler interface
/// This is more performant than middleware for exception handling
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        var requestId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        
        // Log the exception with detailed context
        await LogExceptionWithContextAsync(httpContext, exception, requestId);
        
        // Write the error response
        await WriteErrorResponseAsync(httpContext, exception, requestId, cancellationToken);
        
        return true; // Exception was handled
    }

    private async Task LogExceptionWithContextAsync(HttpContext context, Exception exception, string requestId)
    {
        var request = context.Request;
        
        // Create rich logging context
        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["RequestId"] = requestId,
            ["Method"] = request.Method,
            ["Path"] = request.Path + request.QueryString,
            ["UserAgent"] = request.Headers.UserAgent.ToString(),
            ["ContentType"] = request.ContentType ?? "Unknown",
            ["ContentLength"] = request.ContentLength ?? 0,
            ["Protocol"] = request.Protocol,
            ["Scheme"] = request.Scheme,
            ["Host"] = request.Host.ToString(),
            ["Headers"] = GetSafeHeaders(request.Headers)
        });

        // Get request body for logging (if applicable)
        var requestBody = await GetSafeRequestBodyAsync(request);
        
        // Log the main exception
        _logger.LogError(exception,
            "Unhandled exception in {Method} {Path} | RequestId: {RequestId} | " +
            "User: {User} | RequestBody: {RequestBody}",
            request.Method,
            request.Path + request.QueryString,
            requestId,
            context.User?.Identity?.Name ?? "Anonymous",
            requestBody
        );

        // Log exception chain details
        LogExceptionChain(exception, requestId);
        
        // Log additional context for specific exception types
        LogSpecificExceptionContext(exception, context, requestId);
    }

    private void LogExceptionChain(Exception exception, string requestId)
    {
        var currentException = exception;
        var depth = 0;
        
        while (currentException != null && depth < 10) // Prevent infinite loops
        {
            _logger.LogError(
                "Exception Chain [Level {Depth}] | RequestId: {RequestId} | " +
                "Type: {ExceptionType} | Message: {Message} | Source: {Source} | " +
                "HelpLink: {HelpLink} | HResult: {HResult}",
                depth,
                requestId,
                currentException.GetType().FullName,
                currentException.Message,
                currentException.Source ?? "Unknown",
                currentException.HelpLink ?? "None",
                currentException.HResult
            );

            // Log stack trace separately to avoid log truncation
            if (!string.IsNullOrEmpty(currentException.StackTrace))
            {
                _logger.LogError(
                    "Stack Trace [Level {Depth}] | RequestId: {RequestId} | StackTrace: {StackTrace}",
                    depth,
                    requestId,
                    currentException.StackTrace
                );
            }

            currentException = currentException.InnerException;
            depth++;
        }
    }

    private void LogSpecificExceptionContext(Exception exception, HttpContext context, string requestId)
    {
        switch (exception)
        {
            case HttpRequestException httpEx:
                _logger.LogError(
                    "HTTP Request Exception Details | RequestId: {RequestId} | " +
                    "HttpRequestMessage: {HttpMessage} | Data: {ExceptionData}",
                    requestId,
                    httpEx.Message,
                    SerializeExceptionData(httpEx.Data)
                );
                break;

            case TaskCanceledException taskEx when taskEx.InnerException is TimeoutException:
                _logger.LogError(
                    "Request Timeout | RequestId: {RequestId} | " +
                    "IsCancellationRequested: {IsCancelled} | Timeout Details: {TimeoutDetails}",
                    requestId,
                    taskEx.CancellationToken.IsCancellationRequested,
                    taskEx.Message
                );
                break;

            case InvalidOperationException invalidOpEx when invalidOpEx.Message.Contains("Google"):
                _logger.LogError(
                    "Google Scraping Issue | RequestId: {RequestId} | " +
                    "Possible Anti-Bot Detection | Details: {Details}",
                    requestId,
                    invalidOpEx.Message
                );
                break;

            case ArgumentException argEx:
                _logger.LogError(
                    "Argument Exception | RequestId: {RequestId} | " +
                    "ParameterName: {ParameterName} | ArgumentValue: {ArgumentValue}",
                    requestId,
                    argEx.ParamName ?? "Unknown",
                    "REDACTED" // Don't log actual values for security
                );
                break;
        }
    }

    private async Task WriteErrorResponseAsync(
        HttpContext context, 
        Exception exception, 
        string requestId, 
        CancellationToken cancellationToken)
    {
        var response = context.Response;
        
        if (response.HasStarted)
        {
            _logger.LogWarning(
                "Cannot write error response - response already started | RequestId: {RequestId}",
                requestId
            );
            return;
        }

        response.ContentType = "application/json";
        response.Headers["X-Request-ID"] = requestId;
        response.Headers["X-Error-Timestamp"] = DateTimeOffset.UtcNow.ToString("O");

        var (statusCode, title, detail, errorCode) = GetErrorDetails(exception);
        response.StatusCode = (int)statusCode;

        var errorResponse = new
        {
            Type = GetProblemTypeUrl(statusCode),
            Title = title,
            Status = (int)statusCode,
            Detail = detail,
            Instance = context.Request.Path.Value,
            RequestId = requestId,
            ErrorCode = errorCode,
            Timestamp = DateTimeOffset.UtcNow,
            TraceId = Activity.Current?.TraceId.ToString(),
            
            // Development-only fields
            StackTrace = _environment.IsDevelopment() ? exception.StackTrace : null,
            InnerException = _environment.IsDevelopment() ? exception.InnerException?.Message : null,
            ExceptionType = _environment.IsDevelopment() ? exception.GetType().FullName : null,
            
            // Additional context for API consumers
            Extensions = new Dictionary<string, object>
            {
                ["retryable"] = IsRetryableException(exception),
                ["category"] = GetExceptionCategory(exception)
            }
        };

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment(),
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, jsonOptions);
        
        try
        {
            await response.WriteAsync(jsonResponse, cancellationToken);
        }
        catch (Exception writeException)
        {
            _logger.LogError(writeException,
                "Failed to write error response | RequestId: {RequestId}",
                requestId
            );
        }
    }

    private static (HttpStatusCode statusCode, string title, string detail, string errorCode) GetErrorDetails(Exception exception)
    {
        return exception switch
        {
            ArgumentNullException argNull => (HttpStatusCode.BadRequest, "Bad Request", $"Required parameter '{argNull.ParamName}' is missing", "MISSING_PARAMETER"),
            ArgumentException => (HttpStatusCode.BadRequest, "Bad Request", "Invalid argument provided", "INVALID_ARGUMENT"),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized", "Access is denied", "ACCESS_DENIED"),
            NotImplementedException => (HttpStatusCode.NotImplemented, "Not Implemented", "Feature not implemented", "NOT_IMPLEMENTED"),
            TimeoutException => (HttpStatusCode.RequestTimeout, "Request Timeout", "The operation timed out", "TIMEOUT"),
            TaskCanceledException => (HttpStatusCode.RequestTimeout, "Request Timeout", "Request was cancelled or timed out", "REQUEST_CANCELLED"),
            InvalidOperationException invalidOp when invalidOp.Message.Contains("Google returned anti-bot") => 
                (HttpStatusCode.ServiceUnavailable, "Service Unavailable", "External service temporarily unavailable due to rate limiting", "RATE_LIMITED"),
            HttpRequestException => (HttpStatusCode.BadGateway, "Bad Gateway", "External service error", "EXTERNAL_SERVICE_ERROR"),
            DirectoryNotFoundException => (HttpStatusCode.NotFound, "Not Found", "Requested resource not found", "RESOURCE_NOT_FOUND"),
            FileNotFoundException => (HttpStatusCode.NotFound, "Not Found", "Requested file not found", "FILE_NOT_FOUND"),
            _ => (HttpStatusCode.InternalServerError, "Internal Server Error", "An unexpected error occurred", "INTERNAL_ERROR")
        };
    }

    private static string GetProblemTypeUrl(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        HttpStatusCode.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
        HttpStatusCode.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
        HttpStatusCode.RequestTimeout => "https://tools.ietf.org/html/rfc7231#section-6.5.7",
        HttpStatusCode.InternalServerError => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
        HttpStatusCode.BadGateway => "https://tools.ietf.org/html/rfc7231#section-6.6.3",
        HttpStatusCode.ServiceUnavailable => "https://tools.ietf.org/html/rfc7231#section-6.6.4",
        _ => "https://tools.ietf.org/html/rfc7231"
    };

    private static bool IsRetryableException(Exception exception) => exception switch
    {
        TimeoutException => true,
        TaskCanceledException => true,
        HttpRequestException => true,
        InvalidOperationException invalidOp when invalidOp.Message.Contains("Google returned anti-bot") => true,
        _ => false
    };

    private static string GetExceptionCategory(Exception exception) => exception switch
    {
        ArgumentException or ArgumentNullException => "Validation",
        UnauthorizedAccessException => "Authentication",
        TimeoutException or TaskCanceledException => "Timeout",
        HttpRequestException => "ExternalService",
        InvalidOperationException invalidOp when invalidOp.Message.Contains("Google") => "RateLimiting",
        DirectoryNotFoundException or FileNotFoundException => "NotFound",
        _ => "System"
    };

    private static Dictionary<string, string> GetSafeHeaders(IHeaderDictionary headers)
    {
        var safeHeaders = new Dictionary<string, string>();
        var sensitiveHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Authorization", "Cookie", "Set-Cookie", "X-API-Key", "Authentication", "X-Auth-Token"
        };

        foreach (var header in headers)
        {
            safeHeaders[header.Key] = sensitiveHeaders.Contains(header.Key) ? "[REDACTED]" : header.Value.ToString();
        }

        return safeHeaders;
    }

    private static async Task<string?> GetSafeRequestBodyAsync(HttpRequest request)
    {
        try
        {
            if (request.ContentLength == 0 || 
                request.ContentType?.Contains("multipart", StringComparison.OrdinalIgnoreCase) == true ||
                request.ContentLength > 1024 * 20) // Don't log large bodies (>20KB)
            {
                return null;
            }

            if (request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) != true)
            {
                return $"[{request.ContentType}]";
            }

            request.EnableBuffering();
            var originalPosition = request.Body.Position;
            request.Body.Position = 0;
            
            using var reader = new StreamReader(request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = originalPosition;
            
            // Basic sanitization - remove potential sensitive data
            if (body.Contains("password", StringComparison.OrdinalIgnoreCase) ||
                body.Contains("token", StringComparison.OrdinalIgnoreCase))
            {
                return "[REDACTED - Contains Sensitive Data]";
            }
            
            return body;
        }
        catch
        {
            return "[FAILED TO READ]";
        }
    }

    private static string SerializeExceptionData(System.Collections.IDictionary data)
    {
        try
        {
            var dict = new Dictionary<string, object?>();
            foreach (var key in data.Keys)
            {
                dict[key.ToString() ?? "Unknown"] = data[key];
            }
            return JsonSerializer.Serialize(dict);
        }
        catch
        {
            return "Failed to serialize exception data";
        }
    }
}