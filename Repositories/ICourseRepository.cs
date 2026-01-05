using LmsBackend.Models;

namespace LmsBackend.Repositories;

/// <summary>
/// Interface for Course repository operations.
/// Defines the contract for data access operations on Course entities.
/// </summary>
public interface ICourseRepository
{
    /// <summary>
    /// Retrieves all courses from the database.
    /// </summary>
    /// <returns>A collection of all courses.</returns>
    Task<IEnumerable<Course>> GetAllAsync();

    /// <summary>
    /// Retrieves a course by its unique identifier.
    /// </summary>
    /// <param name="id">The course ID.</param>
    /// <returns>The course if found; otherwise, null.</returns>
    Task<Course?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new course to the database.
    /// </summary>
    /// <param name="course">The course entity to add.</param>
    Task AddAsync(Course course);

    /// <summary>
    /// Updates an existing course in the database.
    /// </summary>
    /// <param name="course">The course entity with updated values.</param>
    Task UpdateAsync(Course course);

    /// <summary>
    /// Deletes a course from the database by its ID.
    /// </summary>
    /// <param name="id">The ID of the course to delete.</param>
    Task DeleteAsync(int id);
}
