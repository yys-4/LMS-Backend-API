using System.ComponentModel.DataAnnotations;

namespace LmsBackend.Dtos;

/// <summary>
/// Data Transfer Object for creating a new Module.
/// Used for POST and PUT operations with validation.
/// </summary>
public class CreateModuleDto
{
    /// <summary>
    /// Title of the module (required, max 200 characters).
    /// </summary>
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the course this module belongs to (required).
    /// </summary>
    [Required(ErrorMessage = "CourseId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "CourseId must be a valid positive integer.")]
    public int CourseId { get; set; }
}
