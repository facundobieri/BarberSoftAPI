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
            var users = await _userService.GetAllUsersAsync(User.IsInRole("SysAdmin"));

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var userDto = await _userService.GetUserByIdAsync(id, User.IsInRole("SysAdmin"));

            return Ok(userDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequest request)
        {
            var userDto = await _userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = userDto.Id }, userDto);
        }

        [HttpPost("privileged")]
        [Authorize(Roles = "SysAdmin")]
        public async Task<IActionResult> CreatePrivilegedUserAsync([FromBody] CreatePrivilegedUserRequest request)
        {
            var userDto = await _userService.CreatePrivilegedUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = userDto.Id }, userDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> UpdateUserAsync(int id, [FromBody] UpdateUserRequest request)
        {
            var isSysAdmin = User.IsInRole("SysAdmin");
            var userDto = await _userService.UpdateUserAsync(id, request, isSysAdmin);
            return Ok(userDto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            var isSysAdmin = User.IsInRole("SysAdmin");
            await _userService.DeleteUserAsync(id, isSysAdmin);
            return NoContent();
        }
    }
}
