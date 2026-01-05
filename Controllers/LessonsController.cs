using LmsBackend.Dtos;
using LmsBackend.Models;
using LmsBackend.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LmsBackend.Controllers;

/// <summary>
/// Lesson CRUD operations. Read: public, Write: Admin/Instructor only.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LessonsController : ControllerBase
{
    private readonly ILessonRepository _lessonRepository;

    public LessonsController(ILessonRepository lessonRepository)
    {
        _lessonRepository = lessonRepository;
    }

    /// <summary>
    /// Lists all lessons.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetAllLessons()
    {
        var lessons = await _lessonRepository.GetAllAsync();
        var lessonDtos = lessons.Select(lesson => MapToDto(lesson)).ToList();
        return Ok(lessonDtos);
    }

    /// <summary>
    /// Lists lessons for a specific module.
    /// </summary>
    [HttpGet("module/{moduleId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetLessonsByModule(int moduleId)
    {
        var lessons = await _lessonRepository.GetAllByModuleIdAsync(moduleId);
        var lessonDtos = lessons.Select(lesson => MapToDto(lesson)).ToList();
        return Ok(lessonDtos);
    }

    /// <summary>
    /// Gets a single lesson by ID.
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonDto>> GetLesson(int id)
    {
        var lesson = await _lessonRepository.GetByIdAsync(id);

        if (lesson == null)
            return NotFound(new { message = $"Lesson with ID {id} not found." });

        return Ok(MapToDto(lesson));
    }

    /// <summary>
    /// Creates a new lesson under a module.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LessonDto>> CreateLesson([FromBody] CreateLessonDto createLessonDto)
    {
        // Validate parent module exists
        if (!await _lessonRepository.ModuleExistsAsync(createLessonDto.ModuleId))
            return BadRequest(new { message = $"Module with ID {createLessonDto.ModuleId} does not exist." });

        var lesson = new Lesson
        {
            Title = createLessonDto.Title,
            Content = createLessonDto.Content,
            VideoUrl = createLessonDto.VideoUrl,
            ModuleId = createLessonDto.ModuleId
        };

        await _lessonRepository.AddAsync(lesson);

        return CreatedAtAction(nameof(GetLesson), new { id = lesson.Id }, MapToDto(lesson));
    }

    /// <summary>
    /// Updates an existing lesson.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateLesson(int id, [FromBody] CreateLessonDto updateLessonDto)
    {
        var existingLesson = await _lessonRepository.GetByIdAsync(id);

        if (existingLesson == null)
            return NotFound(new { message = $"Lesson with ID {id} not found." });

        if (!await _lessonRepository.ModuleExistsAsync(updateLessonDto.ModuleId))
            return BadRequest(new { message = $"Module with ID {updateLessonDto.ModuleId} does not exist." });

        var lesson = new Lesson
        {
            Id = id,
            Title = updateLessonDto.Title,
            Content = updateLessonDto.Content,
            VideoUrl = updateLessonDto.VideoUrl,
            ModuleId = updateLessonDto.ModuleId
        };

        await _lessonRepository.UpdateAsync(lesson);

        return NoContent();
    }

    /// <summary>
    /// Deletes a lesson.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteLesson(int id)
    {
        var existingLesson = await _lessonRepository.GetByIdAsync(id);

        if (existingLesson == null)
            return NotFound(new { message = $"Lesson with ID {id} not found." });

        await _lessonRepository.DeleteAsync(id);

        return NoContent();
    }

    #region Mapping

    private static LessonDto MapToDto(Lesson lesson)
    {
        return new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Content = lesson.Content,
            VideoUrl = lesson.VideoUrl,
            ModuleId = lesson.ModuleId
        };
    }

    #endregion
}
