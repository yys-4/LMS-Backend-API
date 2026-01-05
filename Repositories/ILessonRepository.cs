using LmsBackend.Models;

namespace LmsBackend.Repositories;

/// <summary>
/// Interface for Lesson repository operations.
/// Defines the contract for data access operations on Lesson entities.
/// </summary>
public interface ILessonRepository
{
    /// <summary>
    /// Retrieves all lessons from the database.
    /// </summary>
    /// <returns>A collection of all lessons.</returns>
    Task<IEnumerable<Lesson>> GetAllAsync();

    /// <summary>
    /// Retrieves all lessons for a specific module.
    /// </summary>
    /// <param name="moduleId">The module ID to filter by.</param>
    /// <returns>A collection of lessons belonging to the specified module.</returns>
    Task<IEnumerable<Lesson>> GetAllByModuleIdAsync(int moduleId);

    /// <summary>
    /// Retrieves a lesson by its unique identifier.
    /// </summary>
    /// <param name="id">The lesson ID.</param>
    /// <returns>The lesson if found; otherwise, null.</returns>
    Task<Lesson?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new lesson to the database.
    /// </summary>
    /// <param name="lesson">The lesson entity to add.</param>
    Task AddAsync(Lesson lesson);

    /// <summary>
    /// Updates an existing lesson in the database.
    /// </summary>
    /// <param name="lesson">The lesson entity with updated values.</param>
    Task UpdateAsync(Lesson lesson);

    /// <summary>
    /// Deletes a lesson from the database by its ID.
    /// </summary>
    /// <param name="id">The ID of the lesson to delete.</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Checks if a module exists.
    /// </summary>
    /// <param name="moduleId">The module ID to check.</param>
    /// <returns>True if the module exists; otherwise, false.</returns>
    Task<bool> ModuleExistsAsync(int moduleId);
}
