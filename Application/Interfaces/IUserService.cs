using Application.DTOs;

namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> AuthenticateAsync(LoginRequest request);
        Task<UserDto> GetUserByIdAsync(int id, bool isSysAdmin);
        Task<IEnumerable<UserDto>> GetAllUsersAsync(bool isSysAdmin);
        Task<UserDto> CreateUserAsync(CreateUserRequest request, bool isSysAdmin);
        Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request, bool isSysAdmin);
        Task<UserDto> UpdateMyProfileAsync(int userId, UpdateMyProfileRequest request);
        Task ChangeMyPasswordAsync(int userId, ChangeMyPasswordRequest request);
        Task DeleteUserAsync(int id, bool isSysAdmin);
    }
}
