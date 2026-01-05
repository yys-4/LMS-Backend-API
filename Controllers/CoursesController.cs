using LmsBackend.Dtos;
using LmsBackend.Models;
using LmsBackend.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LmsBackend.Controllers;

/// <summary>
/// Course CRUD operations. Read: public, Write: Admin/Instructor only.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _courseRepository;

    public CoursesController(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    /// <summary>
    /// Lists all courses with modules.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetAllCourses()
    {
        var courses = await _courseRepository.GetAllAsync();
        var courseDtos = courses.Select(course => MapToDto(course)).ToList();
        return Ok(courseDtos);
    }

    /// <summary>
    /// Gets a single course by ID.
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _courseRepository.GetByIdAsync(id);

        if (course == null)
            return NotFound(new { message = $"Course with ID {id} not found." });

        return Ok(MapToDto(course));
    }

    /// <summary>
    /// Creates a new course.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CourseDto>> CreateCourse([FromBody] CreateCourseDto createCourseDto)
    {
        var course = new Course
        {
            Title = createCourseDto.Title,
            Description = createCourseDto.Description,
            Price = createCourseDto.Price,
            CreatedDate = DateTime.UtcNow
        };

        await _courseRepository.AddAsync(course);

        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, MapToDto(course));
    }

    /// <summary>
    /// Updates an existing course.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] CreateCourseDto updateCourseDto)
    {
        var existingCourse = await _courseRepository.GetByIdAsync(id);

        if (existingCourse == null)
            return NotFound(new { message = $"Course with ID {id} not found." });

        // Preserve original creation date
        var course = new Course
        {
            Id = id,
            Title = updateCourseDto.Title,
            Description = updateCourseDto.Description,
            Price = updateCourseDto.Price,
            CreatedDate = existingCourse.CreatedDate
        };

        await _courseRepository.UpdateAsync(course);

        return NoContent();
    }

    /// <summary>
    /// Deletes a course and cascades to modules/lessons.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var existingCourse = await _courseRepository.GetByIdAsync(id);

        if (existingCourse == null)
            return NotFound(new { message = $"Course with ID {id} not found." });

        await _courseRepository.DeleteAsync(id);

        return NoContent();
    }

    #region Mapping

    private static CourseDto MapToDto(Course course)
    {
        return new CourseDto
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
        };
    }

    #endregion
}
