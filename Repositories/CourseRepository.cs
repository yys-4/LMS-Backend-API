using LmsBackend.Data;
using LmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LmsBackend.Repositories;

/// <summary>
/// Repository implementation for Course entity.
/// Provides data access operations using Entity Framework Core.
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the CourseRepository.
    /// </summary>
    /// <param name="context">The database context injected via DI.</param>
    public CourseRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Course>> GetAllAsync()
    {
        return await _context.Courses
            .Include(c => c.Modules)  // Eager load related Modules
            .AsNoTracking()           // Improve performance for read-only queries
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Course?> GetByIdAsync(int id)
    {
        return await _context.Courses
            .Include(c => c.Modules)
                .ThenInclude(m => m.Lessons)  // Eager load Modules and their Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    /// <inheritdoc />
    public async Task AddAsync(Course course)
    {
        // Set CreatedDate if not already set
        if (course.CreatedDate == default)
        {
            course.CreatedDate = DateTime.UtcNow;
        }

        await _context.Courses.AddAsync(course);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Course course)
    {
        // Attach the entity and mark it as modified
        _context.Courses.Update(course);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
    }
}
