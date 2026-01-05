using LmsBackend.Data;
using LmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LmsBackend.Repositories;

/// <summary>
/// Repository implementation for Lesson entity.
/// Provides data access operations using Entity Framework Core.
/// </summary>
public class LessonRepository : ILessonRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the LessonRepository.
    /// </summary>
    /// <param name="context">The database context injected via DI.</param>
    public LessonRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Lesson>> GetAllAsync()
    {
        return await _context.Lessons
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Lesson>> GetAllByModuleIdAsync(int moduleId)
    {
        return await _context.Lessons
            .Where(l => l.ModuleId == moduleId)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Lesson?> GetByIdAsync(int id)
    {
        return await _context.Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    /// <inheritdoc />
    public async Task AddAsync(Lesson lesson)
    {
        await _context.Lessons.AddAsync(lesson);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Lesson lesson)
    {
        _context.Lessons.Update(lesson);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var lesson = await _context.Lessons.FindAsync(id);

        if (lesson != null)
        {
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<bool> ModuleExistsAsync(int moduleId)
    {
        return await _context.Modules.AnyAsync(m => m.Id == moduleId);
    }
}
