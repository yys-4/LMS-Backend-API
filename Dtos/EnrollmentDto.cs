namespace LmsBackend.Dtos;

/// <summary>
/// Data Transfer Object for creating a new enrollment.
/// </summary>
public class EnrollmentDto
{
    /// <summary>
    /// Unique identifier of the enrollment.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// ID of the enrolled course.
    /// </summary>
    /// <example>1</example>
    public int CourseId { get; set; }

    /// <summary>
    /// Title of the enrolled course.
    /// </summary>
    /// <example>Introduction to C# Programming</example>
    public string CourseTitle { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when the enrollment was created.
    /// </summary>
    /// <example>2026-01-05T09:00:00Z</example>
    public DateTime EnrollmentDate { get; set; }
}

/// <summary>
/// Response DTO for successful enrollment.
/// </summary>
public class EnrollmentResponseDto
{
    /// <summary>
    /// Success message.
    /// </summary>
    /// <example>Successfully enrolled in the course.</example>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// ID of the course enrolled in.
    /// </summary>
    /// <example>1</example>
    public int CourseId { get; set; }

    /// <summary>
    /// Date and time of enrollment.
    /// </summary>
    /// <example>2026-01-05T09:00:00Z</example>
    public DateTime EnrollmentDate { get; set; }
}
