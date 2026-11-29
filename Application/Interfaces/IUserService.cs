using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int id, bool isSysAdmin);
        Task<IEnumerable<UserDto>> GetAllUsersAsync(bool isSysAdmin);
        Task<UserDto> CreateUserAsync(CreateUserRequest request);
        Task<UserDto> CreatePrivilegedUserAsync(CreatePrivilegedUserRequest request);
        Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request, bool isSysAdmin);
        Task<UserDto> UpdateMyProfileAsync(int userId, UpdateMyProfileRequest request);
        Task ChangeMyPasswordAsync(int userId, ChangeMyPasswordRequest request);
        Task DeleteUserAsync(int id, bool isSysAdmin);
    }
}
