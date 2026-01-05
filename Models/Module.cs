namespace LmsBackend.Models;

/// <summary>
/// Represents a module within a course.
/// A module belongs to a course and can contain multiple lessons.
/// </summary>
public class Module
{
    /// <summary>
    /// Unique identifier for the module.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the module.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    // Foreign Key - Each Module belongs to one Course
    /// <summary>
    /// Foreign key reference to the parent course.
    /// </summary>
    public int CourseId { get; set; }

    // Navigation property - Reference to the parent Course
    /// <summary>
    /// Navigation property to the parent course.
    /// </summary>
    public Course Course { get; set; } = null!;

    // Navigation property - A Module can have many Lessons
    /// <summary>
    /// Collection of lessons that belong to this module.
    /// </summary>
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
