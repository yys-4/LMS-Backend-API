using Microsoft.AspNetCore.Identity;

namespace LmsBackend.Models;

/// <summary>
/// Custom user class extending IdentityUser.
/// Used for authentication and authorization in the LMS.
/// </summary>
public class User : IdentityUser
{
    /// <summary>
    /// Full name of the user.
    /// </summary>
    public string FullName { get; set; } = string.Empty;
}
