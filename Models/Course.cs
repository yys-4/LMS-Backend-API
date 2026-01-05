namespace LmsBackend.Models;

/// <summary>
/// Represents a course in the Learning Management System.
/// A course can contain multiple modules.
/// </summary>
public class Course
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
    /// Detailed description of the course content and objectives.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Price of the course in the default currency.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Date and time when the course was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    // Navigation property - A Course can have many Modules
    /// <summary>
    /// Collection of modules that belong to this course.
    /// </summary>
    public ICollection<Module> Modules { get; set; } = new List<Module>();
}
