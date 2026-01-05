using Microsoft.AspNetCore.Mvc;

namespace LmsBackend.Controllers;

/// <summary>
/// Test controller for error handling verification.
/// Remove or disable in production.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ErrorController : ControllerBase
{
    /// <summary>
    /// Deliberately throws an exception to test the global exception handler.
    /// </summary>
    /// <returns>Never returns - always throws.</returns>
    /// <response code="500">Returns error response from ExceptionMiddleware.</response>
    [HttpGet("test")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult TestException()
    {
        throw new Exception("This is a test exception to verify global exception handling!");
    }

    /// <summary>
    /// Tests ArgumentNullException handling.
    /// </summary>
    [HttpGet("test/null")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult TestNullException()
    {
        throw new ArgumentNullException("testParameter", "This parameter cannot be null.");
    }

    /// <summary>
    /// Tests KeyNotFoundException handling.
    /// </summary>
    [HttpGet("test/notfound")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult TestNotFoundException()
    {
        throw new KeyNotFoundException("The requested item was not found in the collection.");
    }

    /// <summary>
    /// Tests UnauthorizedAccessException handling.
    /// </summary>
    [HttpGet("test/unauthorized")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult TestUnauthorizedException()
    {
        throw new UnauthorizedAccessException("Access denied to this resource.");
    }
}
