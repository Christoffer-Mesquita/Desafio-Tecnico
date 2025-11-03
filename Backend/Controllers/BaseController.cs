using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected IActionResult HandleResult<T>(T result) where T : class
    {
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    protected IActionResult HandleResult<T>(Backend.Application.Common.Result<T> result)
    {
        if (result.IsSuccess)
        {
            if (result.Data == null)
                return NotFound();
            
            return Ok(result.Data);
        }

        if (result.Errors.Any())
            return BadRequest(result.Errors);

        return BadRequest(result.Error);
    }

    protected IActionResult HandleResult(Backend.Application.Common.Result result)
    {
        if (result.IsSuccess)
            return Ok();

        if (result.Errors.Any())
            return BadRequest(result.Errors);

        return BadRequest(result.Error);
    }
}
