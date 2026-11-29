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
        private readonly IAuthService _authService;
        private readonly JwtTokenService _jwtTokenService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, JwtTokenService jwtTokenService, IUserService userService)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
            _userService = userService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _authService.ValidateCredentialsAsync(request);

            if (user == null)
                return Unauthorized(new { message = "Invalid credentials." });

            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new
            {
                user,
                token
            });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            return Ok(new
            {
                id = User.FindFirst("sub")?.Value,
                email = User.FindFirst("email")?.Value,
                role = User.FindFirst("role")?.Value
            });
        }

        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileRequest request)
        {
            var userIdClaim = User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            try
            {
                var updatedUser = await _userService.UpdateMyProfileAsync(userId, request);

                if (updatedUser == null)
                    return NotFound(new { message = "User not found." });

                return Ok(updatedUser);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("me/password")]
        [Authorize]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordRequest request)
        {
            var userIdClaim = User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var result = await _userService.ChangeMyPasswordAsync(userId, request);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Could not change the password. Check your current password."
                });
            }

            return Ok(new
            {
                message = "Password updated successfully."
            });
        }
    }
}