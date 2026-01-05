using System.ComponentModel.DataAnnotations;

namespace LmsBackend.Dtos.Auth;

/// <summary>
/// Data Transfer Object for user registration.
/// Contains all required information to create a new user account.
/// </summary>
/// <remarks>
/// Password must meet the following requirements:
/// - Minimum 8 characters
/// - At least 1 uppercase letter
/// - At least 1 lowercase letter  
/// - At least 1 digit
/// - At least 1 special character
/// </remarks>
public class RegisterDto
{
    /// <summary>
    /// User's email address. Must be unique and in valid email format.
    /// </summary>
    /// <example>user@example.com</example>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's password. Must be at least 8 characters with mixed case, digit, and special character.
    /// </summary>
    /// <example>SecureP@ss123!</example>
    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// User's full name for display purposes.
    /// </summary>
    /// <example>John Doe</example>
    [Required(ErrorMessage = "Full name is required.")]
    [MaxLength(200, ErrorMessage = "Full name cannot exceed 200 characters.")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User's role in the system. Defaults to 'Student' if not specified.
    /// Valid values: 'Admin', 'Instructor', 'Student'.
    /// </summary>
    /// <example>Student</example>
    [RegularExpression("^(Admin|Instructor|Student)$", ErrorMessage = "Role must be 'Admin', 'Instructor', or 'Student'.")]
    public string Role { get; set; } = "Student";
}
