using System.ComponentModel.DataAnnotations;

namespace LmsBackend.Dtos;

/// <summary>
/// Data Transfer Object for creating a new Course.
/// Used for POST and PUT operations with validation.
/// </summary>
public class CreateCourseDto
{
    /// <summary>
    /// Title of the course (required, max 200 characters).
    /// </summary>
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Description of the course content (max 2000 characters).
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Price of the course (must be non-negative).
    /// </summary>
    [Required(ErrorMessage = "Price is required.")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a non-negative value.")]
    public decimal Price { get; set; }
}
