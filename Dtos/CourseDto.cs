namespace LmsBackend.Dtos;

/// <summary>
/// Data Transfer Object for Course entity (read operations).
/// Includes related modules to avoid circular references.
/// </summary>
public class CourseDto
{
    /// <summary>
    /// Unique identifier for the course.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the course.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Description of the course content.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Price of the course.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Date when the course was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// List of modules in this course.
    /// </summary>
    public List<ModuleDto> Modules { get; set; } = new();
}
