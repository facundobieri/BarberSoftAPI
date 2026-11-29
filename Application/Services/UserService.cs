using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Domain.Enum;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository repository, IPasswordHasher<User> passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;
            return user?.MapToDto();
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _repository.GetAllAsync();
            return users.Select(u => u.MapToDto());
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
        {
            var existingUsername = await _repository.GetByUsernameAsync(request.Name);
            if (existingUsername != null)
                throw new InvalidOperationException("Username already exists.");

            var existingEmail = await _repository.GetByEmailAsync(request.Email);
            if (existingEmail != null)
                throw new InvalidOperationException("Email already exists.");
            var user = request.MapToEntity();
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();
            return user.MapToDto();
        }

        public async Task<UserDto> CreatePrivilegedUserAsync(CreatePrivilegedUserRequest request)
        {
            if (!Enum.TryParse<UserRole>(request.Role, true, out var role)
                || (role != UserRole.Admin && role != UserRole.SysAdmin))
            {
                throw new InvalidOperationException("The role must be Admin or SysAdmin.");
            }

            var existingUser = await _repository.GetByEmailAsync(request.Email);

            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already exists.");
            }

            var user = request.MapToEntity();

            user.Role = role;

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password
            );

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return user.MapToDto();
        }

        public async Task<UserDto?> UpdateUserAsync(int id, UpdateUserRequest request, bool isSysAdmin)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;

            if (!isSysAdmin && user.Role != UserRole.Barber)
            {
                throw new UnauthorizedAccessException("An Admin can only update Barber accounts.");
            }

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                var existingEmail = await _repository.GetByEmailAsync(request.Email);
                if (existingEmail != null)
                    throw new InvalidOperationException("Email already exists.");
            }

            request.UpdateFromRequest(user);
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            }
            _repository.Update(user);
            await _repository.SaveChangesAsync();
            return user.MapToDto();
        }

        public async Task<UserDto?> UpdateMyProfileAsync(int userId, UpdateMyProfileRequest request)
        {
            var user = await _repository.GetByIdAsync(userId);

            if (user == null)
                return null;

            if (request.Name != null)
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new InvalidOperationException("Name cannot be blank.");

                user.Name = request.Name.Trim();
            }

            if (request.Email != null)
            {
                if (string.IsNullOrWhiteSpace(request.Email))
                    throw new InvalidOperationException("Email cannot be blank.");

                var email = request.Email.Trim();

                var existingUser = await _repository.GetByEmailAsync(email);

                if (existingUser != null && existingUser.Id != userId)
                    throw new InvalidOperationException("Email already exists.");

                user.Email = email;
            }

            await _repository.SaveChangesAsync();

            return user.MapToDto();
        }

        public async Task<bool> ChangeMyPasswordAsync(int userId, ChangeMyPasswordRequest request)
        {
            var user = await _repository.GetByIdAsync(userId);

            if (user == null)
                return false;

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.CurrentPassword
            );

            if (result == PasswordVerificationResult.Failed)
                return false;

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);

            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteUserAsync(int id, bool isSysAdmin)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return false;
            if (!isSysAdmin && user.Role != UserRole.Barber)
            {
                throw new UnauthorizedAccessException("An Admin can only delete Barber accounts.");
            }
            if (user.Role == UserRole.SysAdmin)
            {
                var users = await _repository.GetAllAsync();

                var anotherSysAdminExists = users.Any(u =>
                    u.Role == UserRole.SysAdmin &&
                    u.Id != id
                );

                if (!anotherSysAdminExists)
                {
                    throw new InvalidOperationException("The last SysAdmin account cannot be deleted.");
                }
            }

            _repository.Delete(user);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
