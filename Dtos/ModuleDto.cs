namespace LmsBackend.Dtos;

/// <summary>
/// Data Transfer Object for Module entity.
/// </summary>
public class ModuleDto
{
    /// <summary>
    /// Unique identifier for the module.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the module.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to the parent course.
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// List of lessons in this module.
    /// </summary>
    public List<LessonDto> Lessons { get; set; } = new();
}

/// <summary>
/// Data Transfer Object for Lesson entity (simplified view).
/// </summary>
public class LessonDto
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
    /// Text content of the lesson.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// URL to the video content.
    /// </summary>
    public string? VideoUrl { get; set; }

    /// <summary>
    /// Foreign key to the parent module.
    /// </summary>
    public int ModuleId { get; set; }
}
