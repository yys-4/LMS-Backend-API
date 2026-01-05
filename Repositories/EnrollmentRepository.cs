using LmsBackend.Data;
using LmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LmsBackend.Repositories;

/// <summary>
/// Repository implementation for Enrollment operations.
/// </summary>
public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the EnrollmentRepository.
    /// </summary>
    /// <param name="context">The database context.</param>
    public EnrollmentRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<bool> IsEnrolledAsync(string userId, int courseId)
    {
        return await _context.Enrollments
            .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);
    }

    /// <inheritdoc />
    public async Task AddAsync(Enrollment enrollment)
    {
        enrollment.EnrollmentDate = DateTime.UtcNow;
        await _context.Enrollments.AddAsync(enrollment);
        await _context.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Course>> GetStudentCoursesAsync(string userId)
    {
        return await _context.Enrollments
            .Where(e => e.UserId == userId)
            .Include(e => e.Course)
                .ThenInclude(c => c.Modules)
            .Select(e => e.Course)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Enrollment>> GetUserEnrollmentsAsync(string userId)
    {
        return await _context.Enrollments
            .Where(e => e.UserId == userId)
            .Include(e => e.Course)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task RemoveAsync(string userId, int courseId)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

        if (enrollment != null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<bool> CourseExistsAsync(int courseId)
    {
        return await _context.Courses.AnyAsync(c => c.Id == courseId);
    }
}
