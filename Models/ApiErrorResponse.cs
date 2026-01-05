namespace LmsBackend.Models;

/// <summary>
/// Standard API error response format for consistent error handling.
/// </summary>
public class ApiErrorResponse
{
    /// <summary>
    /// HTTP status code of the error.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// User-friendly error message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detailed error information (only shown in Development mode).
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Timestamp when the error occurred.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Unique trace ID for error tracking.
    /// </summary>
    public string TraceId { get; set; } = Guid.NewGuid().ToString();
}
