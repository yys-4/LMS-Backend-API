using LmsBackend.Models;

namespace LmsBackend.Repositories;

/// <summary>
/// Interface for Module repository operations.
/// Defines the contract for data access operations on Module entities.
/// </summary>
public interface IModuleRepository
{
    /// <summary>
    /// Retrieves all modules from the database.
    /// </summary>
    /// <returns>A collection of all modules with their lessons.</returns>
    Task<IEnumerable<Module>> GetAllAsync();

    /// <summary>
    /// Retrieves all modules for a specific course.
    /// </summary>
    /// <param name="courseId">The course ID to filter by.</param>
    /// <returns>A collection of modules belonging to the specified course.</returns>
    Task<IEnumerable<Module>> GetAllByCourseIdAsync(int courseId);

    /// <summary>
    /// Retrieves a module by its unique identifier.
    /// </summary>
    /// <param name="id">The module ID.</param>
    /// <returns>The module if found; otherwise, null.</returns>
    Task<Module?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new module to the database.
    /// </summary>
    /// <param name="module">The module entity to add.</param>
    Task AddAsync(Module module);

    /// <summary>
    /// Updates an existing module in the database.
    /// </summary>
    /// <param name="module">The module entity with updated values.</param>
    Task UpdateAsync(Module module);

    /// <summary>
    /// Deletes a module from the database by its ID.
    /// </summary>
    /// <param name="id">The ID of the module to delete.</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Checks if a course exists.
    /// </summary>
    /// <param name="courseId">The course ID to check.</param>
    /// <returns>True if the course exists; otherwise, false.</returns>
    Task<bool> CourseExistsAsync(int courseId);
}
