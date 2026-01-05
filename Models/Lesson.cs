namespace LmsBackend.Models;

/// <summary>
/// Represents a lesson within a module.
/// A lesson belongs to a module and contains the actual learning content.
/// </summary>
public class Lesson
{
    /// <summary>
    /// Unique identifier for the lesson.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the lesson.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Text content of the lesson (e.g., written material, instructions).
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// URL to the video content for this lesson.
    /// </summary>
    public string? VideoUrl { get; set; }

    // Foreign Key - Each Lesson belongs to one Module
    /// <summary>
    /// Foreign key reference to the parent module.
    /// </summary>
    public int ModuleId { get; set; }

    // Navigation property - Reference to the parent Module
    /// <summary>
    /// Navigation property to the parent module.
    /// </summary>
    public Module Module { get; set; } = null!;
}
