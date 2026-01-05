using System.ComponentModel.DataAnnotations;

namespace LmsBackend.Dtos;

/// <summary>
/// Data Transfer Object for creating a new Lesson.
/// Used for POST and PUT operations with validation.
/// </summary>
public class CreateLessonDto
{
    /// <summary>
    /// Title of the lesson (required, max 200 characters).
    /// </summary>
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Text content of the lesson (max 10000 characters).
    /// </summary>
    [MaxLength(10000, ErrorMessage = "Content cannot exceed 10000 characters.")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// URL to the video content (optional, max 500 characters).
    /// </summary>
    [MaxLength(500, ErrorMessage = "VideoUrl cannot exceed 500 characters.")]
    [Url(ErrorMessage = "VideoUrl must be a valid URL.")]
    public string? VideoUrl { get; set; }

    /// <summary>
    /// The ID of the module this lesson belongs to (required).
    /// </summary>
    [Required(ErrorMessage = "ModuleId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "ModuleId must be a valid positive integer.")]
    public int ModuleId { get; set; }
}
