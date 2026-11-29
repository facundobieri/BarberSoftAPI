using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberSoft.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService) => _userService = userService;

        [HttpGet]
        public async Task<IActionResult> GetUsersAsync()
        {
            var users = await _userService.GetAllUsersAsync();

            if (User.IsInRole("SysAdmin"))
            {
                return Ok(users);
            }

            if (User.IsInRole("Barber") || User.IsInRole("Admin"))
            {
                var visibleUsers = users.Where(u =>
                    u.Role == "Barber" || u.Role == "Admin"
                );

                return Ok(visibleUsers);
            }

            return Forbid();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var userDto = await _userService.GetUserByIdAsync(id);
            if (userDto == null) return NotFound();
            if (User.IsInRole("SysAdmin"))
                return Ok(userDto);

            if ((User.IsInRole("Barber") || User.IsInRole("Admin")) &&
        (userDto.Role == "Barber" || userDto.Role == "Admin"))
            {
                return Ok(userDto);
            }

            return Forbid();
        }

        [HttpPost]
        [Authorize(Roles = "Admin, SysAdmin")]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequest request)
        {
            try
            {
                var userDto = await _userService.CreateUserAsync(request);
                return CreatedAtAction(nameof(GetUserById), new { id = userDto.Id }, userDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("privileged")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> CreatePrivilegedUserAsync([FromBody] CreatePrivilegedUserRequest request)
        {
            try
            {
                var userDto = await _userService.CreatePrivilegedUserAsync(request);

                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = userDto.Id },
                    userDto
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, SysAdmin")]
        public async Task<IActionResult> UpdateUserAsync(int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var isSysAdmin = User.IsInRole("SysAdmin");
                var userDto = await _userService.UpdateUserAsync(id, request, isSysAdmin);
                if (userDto == null) return NotFound(new { message = "User not found." });
                return Ok(userDto);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, SysAdmin")]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            try
            {
                var isSysAdmin = User.IsInRole("SysAdmin");
                var result = await _userService.DeleteUserAsync(id, isSysAdmin);
                if (!result) return NotFound(new { message = "User not found." });
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}