using AuthenticationService.Models;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Controllers
{
    [ApiController]
    public class AuthBaseController : ControllerBase
    {
        protected IActionResult OkResponse<T>(string message, T? data = default)
        {
            return Ok(new ApiResponse<T>
            {
                Status = "OK",
                Message = message,
                Data = data
            });
        }
        protected IActionResult OkResponse(string message)
        {
            return Ok(new ApiResponse<object>
            {
                Status = "OK",
                Message = message
            });
        }

        protected IActionResult BadRequestResponse(string message)
        {
            return BadRequest(new ApiResponse<object>
            {
                Status = "BadRequest",
                Message = message
            });
        }

        protected IActionResult UnauthorizedResponse(string message)
        {
            return Unauthorized(new ApiResponse<object>
            {
                Status = "Unauthorized",
                Message = message
            });
        }
    }
}
