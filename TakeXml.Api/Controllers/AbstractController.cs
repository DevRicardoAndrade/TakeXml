using Microsoft.AspNetCore.Mvc;
using TakeXml.Application.Response;

namespace TakeXml.Api.Controllers
{
    public abstract class AbstractController : ControllerBase
    {
        protected IActionResult ClientError(string message)
        {
            return BadRequest(ApiResponse.FailureResponse(message));
        }

        protected IActionResult ServerError(string message)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse.FailureResponse(message)
                );
        }

        protected IActionResult NotFoundError(string message)
        {
            return NotFound(ApiResponse.FailureResponse(message));
        }

        protected IActionResult Success<T>(T data, string message)
        {
            return Ok(ApiResponse.SuccessResponse(data, message));
        }
    }
}
