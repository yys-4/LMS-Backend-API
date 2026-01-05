using LmsBackend.Data;
using LmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LmsBackend.Repositories;

/// <summary>
/// Repository implementation for Module entity.
/// Provides data access operations using Entity Framework Core.
/// </summary>
public class ModuleRepository : IModuleRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the ModuleRepository.
    /// </summary>
    /// <param name="context">The database context injected via DI.</param>
    public ModuleRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Module>> GetAllAsync()
    {
        return await _context.Modules
            .Include(m => m.Lessons)  // Eager load Lessons
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Module>> GetAllByCourseIdAsync(int courseId)
    {
        return await _context.Modules
            .Where(m => m.CourseId == courseId)
            .Include(m => m.Lessons)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Module?> GetByIdAsync(int id)
    {
        return await _context.Modules
            .Include(m => m.Lessons)  // Eager load Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    /// <inheritdoc />
    public async Task AddAsync(Module module)
    {
        await _context.Modules.AddAsync(module);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Module module)
    {
        _context.Modules.Update(module);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var module = await _context.Modules.FindAsync(id);

        if (module != null)
        {
            _context.Modules.Remove(module);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<bool> CourseExistsAsync(int courseId)
    {
        return await _context.Courses.AnyAsync(c => c.Id == courseId);
    }
}
