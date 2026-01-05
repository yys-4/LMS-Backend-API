using LmsBackend.Models;

namespace LmsBackend.Services;

/// <summary>
/// Interface for JWT token generation service.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Generates a JWT token for the specified user asynchronously.
    /// Includes user roles in the token claims.
    /// </summary>
    /// <param name="user">The user to generate the token for.</param>
    /// <returns>A tuple containing the JWT token string and its expiration DateTime.</returns>
    Task<(string Token, DateTime Expiration)> GenerateTokenAsync(User user);
}
