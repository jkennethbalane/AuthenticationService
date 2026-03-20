using AcademyPortal.Repository;
using AuthenticationService.Models;
using AuthenticationService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthenticationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticateController(IAuthService authService) : AuthBaseController
    {
        [Authorize(Roles="SUPERADMIN,ADMIN")]
        [HttpPost("register")]
        public async Task<IActionResult> PostRegister([FromBody]UserRegister request)
        {
            try
            {
                if (User.IsInRole("ADMIN") && request.role == User_Role.SUPERADMIN)
                {
                    throw new UnauthorizedAccessException("ADMIN can't create a SUPERADMIN");
                }
                bool isValid = await authService.RegisterUser(request.username, request.password, request.email, request.mobile_number,request.role);
                if (isValid)
                {
                    return OkResponse($"Username {request.username} is now registered");
                }
                throw new Exception("Registering the user has a problem please contact administrator.");
            } catch (UnauthorizedAccessException e)
            {
                return UnauthorizedResponse(e.Message);
            }
            catch (Exception e)
            {
                return BadRequestResponse(e.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> PostLogin([FromBody] UserLogin request)
        {
            try
            {
                JWT_Tokens tokens = await authService.LoginUser(request.username, request.password);
                if (tokens != null)
                {
                    var cookieOptions = new CookieOptions
                    {
                        Secure = true,
                        HttpOnly = true,
                        SameSite = SameSiteMode.Strict
                    };
                    Response.Cookies.Append("refreshToken", tokens.refresh_token);
                    return OkResponse($"User is logged in", tokens.access_token);
                }
                throw new Exception("Registering the user has a problem please contact administrator.");
            }
            catch (Exception e)
            {
                return BadRequestResponse(e.Message);
            }
        }

        [HttpPost("refresh")]
        public IActionResult PostRefreshToken()
        {
            try
            {
                if(Request.Cookies.TryGetValue("refreshToken", out string? refreshToken))
                {
                    string accessToken = authService.RefreshToken(refreshToken);
                    return OkResponse($"Token Refreshed", accessToken);
                }
                throw new UnauthorizedAccessException("Invalid Refresh Token");
            }
            catch (UnauthorizedAccessException ex)
            {
                Response.Cookies.Delete("refreshToken");
                return UnauthorizedResponse(ex.Message);
            }
            catch (Exception e)
            {
                return BadRequestResponse(e.Message);
            }
        }
    }
}
