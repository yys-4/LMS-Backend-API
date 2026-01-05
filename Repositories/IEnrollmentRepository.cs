using LmsBackend.Models;

namespace LmsBackend.Repositories;

/// <summary>
/// Interface for Enrollment repository operations.
/// </summary>
public interface IEnrollmentRepository
{
    /// <summary>
    /// Checks if a user is already enrolled in a course.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="courseId">The course ID.</param>
    /// <returns>True if enrolled; otherwise, false.</returns>
    Task<bool> IsEnrolledAsync(string userId, int courseId);

    /// <summary>
    /// Adds a new enrollment.
    /// </summary>
    /// <param name="enrollment">The enrollment to add.</param>
    Task AddAsync(Enrollment enrollment);

    /// <summary>
    /// Gets all courses a student is enrolled in.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <returns>A collection of courses the user is enrolled in.</returns>
    Task<IEnumerable<Course>> GetStudentCoursesAsync(string userId);

    /// <summary>
    /// Gets all enrollments for a user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <returns>A collection of enrollments with course details.</returns>
    Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(string userId);

    /// <summary>
    /// Removes an enrollment.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="courseId">The course ID.</param>
    Task RemoveAsync(string userId, int courseId);

    /// <summary>
    /// Checks if a course exists.
    /// </summary>
    /// <param name="courseId">The course ID.</param>
    /// <returns>True if exists; otherwise, false.</returns>
    Task<bool> CourseExistsAsync(int courseId);
}
