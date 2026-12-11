using Application.DTOs;
using Application.Interfaces;
using BarberSoft.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberSoft.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(IUserService userService, JwtTokenService jwtTokenService)
        {
            _userService = userService;
            _jwtTokenService = jwtTokenService;
        }

        // POST porque recibe las credenciales por body y acredita un acceso.
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userService.AuthenticateAsync(request);

            if (user == null)
                return Unauthorized(new { message = "Invalid credentials." });

            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new { user, token });
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var user = await _userService.GetUserByIdAsync(User.GetUserId(), User.IsInRole("SysAdmin"));

            return Ok(user);
        }

        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileRequest request)
        {
            var updatedUser = await _userService.UpdateMyProfileAsync(User.GetUserId(), request);

            return Ok(updatedUser);
        }

        [HttpPut("me/password")]
        [Authorize]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordRequest request)
        {
            await _userService.ChangeMyPasswordAsync(User.GetUserId(), request);

            return Ok(new
            {
                message = "Password updated successfully."
            });
        }
    }
}
