using Application.DTOs;
using Application.Interfaces;
using BarberSoft.Security;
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

            if (User.IsSysAdmin())
            {
                return Ok(users);
            }

            if (User.IsBarber() || User.IsInRole(Roles.Admin))
            {
                var visibleUsers = users.Where(u =>
                    u.Role == Roles.Barber || u.Role == Roles.Admin
                );

                return Ok(visibleUsers);
            }

            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You are not allowed to view users." });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var userDto = await _userService.GetUserByIdAsync(id);
            if (User.IsSysAdmin())
                return Ok(userDto);

            if ((User.IsBarber() || User.IsInRole(Roles.Admin)) &&
                (userDto.Role == Roles.Barber || userDto.Role == Roles.Admin))
            {
                return Ok(userDto);
            }

            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You are not allowed to view this user." });
        }

        [HttpPost]
        [Authorize(Roles = Roles.AdminOrSysAdmin)]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequest request)
        {
            var userDto = await _userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = userDto.Id }, userDto);
        }

        [HttpPost("privileged")]
        [Authorize(Roles = Roles.SysAdmin)]
        public async Task<IActionResult> CreatePrivilegedUserAsync([FromBody] CreatePrivilegedUserRequest request)
        {
            var userDto = await _userService.CreatePrivilegedUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = userDto.Id }, userDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = Roles.AdminOrSysAdmin)]
        public async Task<IActionResult> UpdateUserAsync(int id, [FromBody] UpdateUserRequest request)
        {
            var isSysAdmin = User.IsSysAdmin();
            var userDto = await _userService.UpdateUserAsync(id, request, isSysAdmin);
            return Ok(userDto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.AdminOrSysAdmin)]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            var isSysAdmin = User.IsSysAdmin();
            await _userService.DeleteUserAsync(id, isSysAdmin);
            return NoContent();
        }
    }
}
