namespace LmsBackend.Models;

/// <summary>
/// Enrollment entity representing a many-to-many relationship
/// between Users and Courses with additional payload (EnrollmentDate).
/// </summary>
public class Enrollment
{
    /// <summary>
    /// Unique identifier for the enrollment.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the User (IdentityUser.Id is a string).
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Foreign key to the Course.
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Date when the user enrolled in the course.
    /// </summary>
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

    // Navigation Properties

    /// <summary>
    /// The enrolled user.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// The course the user is enrolled in.
    /// </summary>
    public Course Course { get; set; } = null!;
}
