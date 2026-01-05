using System.Security.Claims;
using LmsBackend.Dtos;
using LmsBackend.Models;
using LmsBackend.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LmsBackend.Controllers;

/// <summary>
/// Manages student course enrollments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentRepository _enrollmentRepository;

    public EnrollmentsController(IEnrollmentRepository enrollmentRepository)
    {
        _enrollmentRepository = enrollmentRepository;
    }

    /// <summary>
    /// Enrolls the authenticated user in a course.
    /// </summary>
    /// <param name="courseId">Target course ID.</param>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/enrollments/1
    ///     Authorization: Bearer {token}
    ///     
    /// </remarks>
    [HttpPost("{courseId}")]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> EnrollInCourse(int courseId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { message = "User not authenticated." });

        // Validate course exists
        if (!await _enrollmentRepository.CourseExistsAsync(courseId))
            return BadRequest(new { message = $"Course with ID {courseId} does not exist." });

        // Prevent double enrollment
        if (await _enrollmentRepository.IsEnrolledAsync(userId, courseId))
            return BadRequest(new { message = "You are already enrolled in this course." });

        var enrollment = new Enrollment
        {
            UserId = userId,
            CourseId = courseId,
            EnrollmentDate = DateTime.UtcNow
        };

        await _enrollmentRepository.AddAsync(enrollment);

        return Ok(new EnrollmentResponseDto
        { 
            Message = "Successfully enrolled in the course.",
            CourseId = courseId,
            EnrollmentDate = enrollment.EnrollmentDate
        });
    }

    /// <summary>
    /// Returns all courses the user is enrolled in.
    /// </summary>
    /// <remarks>
    /// Use this for the "My Courses" dashboard.
    /// </remarks>
    [HttpGet("my-courses")]
    [ProducesResponseType(typeof(IEnumerable<CourseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetMyCourses()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var courses = await _enrollmentRepository.GetStudentCoursesAsync(userId);

        var courseDtos = courses.Select(course => new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Price = course.Price,
            CreatedDate = course.CreatedDate,
            Modules = course.Modules?.Select(m => new ModuleDto
            {
                Id = m.Id,
                Title = m.Title
            }).ToList() ?? new List<ModuleDto>()
        }).ToList();

        return Ok(courseDtos);
    }

    /// <summary>
    /// Returns enrollment history with dates.
    /// </summary>
    [HttpGet("my-enrollments")]
    [ProducesResponseType(typeof(IEnumerable<EnrollmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyEnrollments()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { message = "User not authenticated." });

        var enrollments = await _enrollmentRepository.GetUserEnrollmentsAsync(userId);

        var result = enrollments.Select(e => new EnrollmentDto
        {
            Id = e.Id,
            CourseId = e.CourseId,
            CourseTitle = e.Course?.Title ?? string.Empty,
            EnrollmentDate = e.EnrollmentDate
        }).ToList();

        return Ok(result);
    }

    /// <summary>
    /// Removes the user from a course.
    /// </summary>
    [HttpDelete("{courseId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UnenrollFromCourse(int courseId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new { message = "User not authenticated." });

        if (!await _enrollmentRepository.IsEnrolledAsync(userId, courseId))
            return BadRequest(new { message = "You are not enrolled in this course." });

        await _enrollmentRepository.RemoveAsync(userId, courseId);

        return NoContent();
    }
}
