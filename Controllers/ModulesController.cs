using LmsBackend.Dtos;
using LmsBackend.Models;
using LmsBackend.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LmsBackend.Controllers;

/// <summary>
/// Module CRUD operations. Read: public, Write: Admin/Instructor only.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ModulesController : ControllerBase
{
    private readonly IModuleRepository _moduleRepository;

    public ModulesController(IModuleRepository moduleRepository)
    {
        _moduleRepository = moduleRepository;
    }

    /// <summary>
    /// Lists all modules with lessons.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ModuleDto>>> GetAllModules()
    {
        var modules = await _moduleRepository.GetAllAsync();
        var moduleDtos = modules.Select(module => MapToDto(module)).ToList();
        return Ok(moduleDtos);
    }

    /// <summary>
    /// Lists modules for a specific course.
    /// </summary>
    [HttpGet("course/{courseId}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ModuleDto>>> GetModulesByCourse(int courseId)
    {
        var modules = await _moduleRepository.GetAllByCourseIdAsync(courseId);
        var moduleDtos = modules.Select(module => MapToDto(module)).ToList();
        return Ok(moduleDtos);
    }

    /// <summary>
    /// Gets a single module by ID.
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModuleDto>> GetModule(int id)
    {
        var module = await _moduleRepository.GetByIdAsync(id);

        if (module == null)
            return NotFound(new { message = $"Module with ID {id} not found." });

        return Ok(MapToDto(module));
    }

    /// <summary>
    /// Creates a new module under a course.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ModuleDto>> CreateModule([FromBody] CreateModuleDto createModuleDto)
    {
        // Validate parent course exists
        if (!await _moduleRepository.CourseExistsAsync(createModuleDto.CourseId))
            return BadRequest(new { message = $"Course with ID {createModuleDto.CourseId} does not exist." });

        var module = new Module
        {
            Title = createModuleDto.Title,
            CourseId = createModuleDto.CourseId
        };

        await _moduleRepository.AddAsync(module);

        return CreatedAtAction(nameof(GetModule), new { id = module.Id }, MapToDto(module));
    }

    /// <summary>
    /// Updates an existing module.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateModule(int id, [FromBody] CreateModuleDto updateModuleDto)
    {
        var existingModule = await _moduleRepository.GetByIdAsync(id);

        if (existingModule == null)
            return NotFound(new { message = $"Module with ID {id} not found." });

        if (!await _moduleRepository.CourseExistsAsync(updateModuleDto.CourseId))
            return BadRequest(new { message = $"Course with ID {updateModuleDto.CourseId} does not exist." });

        var module = new Module
        {
            Id = id,
            Title = updateModuleDto.Title,
            CourseId = updateModuleDto.CourseId
        };

        await _moduleRepository.UpdateAsync(module);

        return NoContent();
    }

    /// <summary>
    /// Deletes a module and cascades to lessons.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteModule(int id)
    {
        var existingModule = await _moduleRepository.GetByIdAsync(id);

        if (existingModule == null)
            return NotFound(new { message = $"Module with ID {id} not found." });

        await _moduleRepository.DeleteAsync(id);

        return NoContent();
    }

    #region Mapping

    private static ModuleDto MapToDto(Module module)
    {
        return new ModuleDto
        {
            Id = module.Id,
            Title = module.Title,
            CourseId = module.CourseId,
            Lessons = module.Lessons?.Select(l => new LessonDto
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                VideoUrl = l.VideoUrl,
                ModuleId = l.ModuleId
            }).ToList() ?? new List<LessonDto>()
        };
    }

    #endregion
}
