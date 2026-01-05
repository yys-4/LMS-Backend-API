namespace LmsBackend.Dtos.Auth;

/// <summary>
/// Data Transfer Object for authentication response.
/// Returned after successful login.
/// </summary>
public class AuthResponseDto
{
    /// <summary>
    /// The JWT token for authentication.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Token expiration date and time.
    /// </summary>
    public DateTime Expiration { get; set; }

    /// <summary>
    /// Full name of the authenticated user.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email of the authenticated user.
    /// </summary>
    public string Email { get; set; } = string.Empty;
}
