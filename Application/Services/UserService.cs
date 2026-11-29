using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Domain.Enum;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository repository, IAppointmentRepository appointmentRepository, IPasswordHasher<User> passwordHasher)
        {
            _repository = repository;
            _appointmentRepository = appointmentRepository;
            _passwordHasher = passwordHasher;
        }

        // Solo un SysAdmin puede ver cuentas SysAdmin.
        public async Task<UserDto> GetUserByIdAsync(int id, bool isSysAdmin)
        {
            var user = await GetUserOrThrowAsync(id);

            if (!isSysAdmin && user.Role == UserRole.SysAdmin)
                throw new ForbiddenException("You are not allowed to view this user.");

            return user.MapToDto();
        }

        // SysAdmin ve todos los usuarios; Admin y Barber ven solo Admins y Barbers.
        public async Task<IEnumerable<UserDto>> GetAllUsersAsync(bool isSysAdmin)
        {
            var users = isSysAdmin
                ? await _repository.GetAllAsync()
                : await _repository.GetByRolesAsync(UserRole.Barber, UserRole.Admin);

            return users.Select(u => u.MapToDto());
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
        {
            await EnsureNameIsAvailableAsync(request.Name);

            var existingEmail = await _repository.GetByEmailAsync(request.Email);
            if (existingEmail != null)
                throw new BusinessRuleException("Email already exists.");
            var user = request.MapToEntity();
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();
            return user.MapToDto();
        }

        public async Task<UserDto> CreatePrivilegedUserAsync(CreatePrivilegedUserRequest request)
        {
            var role = request.Role!.Value;

            if (role != UserRole.Admin && role != UserRole.SysAdmin)
            {
                throw new BusinessRuleException("The role must be Admin or SysAdmin.");
            }

            await EnsureNameIsAvailableAsync(request.Name);

            var existingUser = await _repository.GetByEmailAsync(request.Email);

            if (existingUser != null)
            {
                throw new BusinessRuleException("Email already exists.");
            }

            var user = request.MapToEntity();

            user.Role = role;

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password
            );

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return user.MapToDto();
        }

        public async Task<UserDto> UpdateUserAsync(int id, UpdateUserRequest request, bool isSysAdmin)
        {
            var user = await GetUserOrThrowAsync(id);

            if (!isSysAdmin && user.Role != UserRole.Barber)
            {
                throw new ForbiddenException("An Admin can only update Barber accounts.");
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
                await EnsureNameIsAvailableAsync(request.Name, user.Id);

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                var existingEmail = await _repository.GetByEmailAsync(request.Email);
                if (existingEmail != null)
                    throw new BusinessRuleException("Email already exists.");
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

        public async Task<UserDto> UpdateMyProfileAsync(int userId, UpdateMyProfileRequest request)
        {
            var user = await GetUserOrThrowAsync(userId);

            if (request.Name != null)
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new BusinessRuleException("Name cannot be blank.");

                await EnsureNameIsAvailableAsync(request.Name, userId);

                user.Name = request.Name.Trim();
            }

            if (request.Email != null)
            {
                var email = request.Email.Trim();

                var existingUser = await _repository.GetByEmailAsync(email);

                if (existingUser != null && existingUser.Id != userId)
                    throw new BusinessRuleException("Email already exists.");

                user.Email = email;
            }

            await _repository.SaveChangesAsync();

            return user.MapToDto();
        }

        public async Task ChangeMyPasswordAsync(int userId, ChangeMyPasswordRequest request)
        {
            var user = await GetUserOrThrowAsync(userId);

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.CurrentPassword
            );

            if (result == PasswordVerificationResult.Failed)
                throw new BusinessRuleException("Could not change the password. Check your current password.");

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);

            await _repository.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id, bool isSysAdmin)
        {
            var user = await GetUserOrThrowAsync(id);
            if (!isSysAdmin && user.Role != UserRole.Barber)
            {
                throw new ForbiddenException("An Admin can only delete Barber accounts.");
            }
            if (user.Role == UserRole.SysAdmin &&
                await _repository.CountByRoleAsync(UserRole.SysAdmin) <= 1)
            {
                throw new BusinessRuleException("The last SysAdmin account cannot be deleted.");
            }

            if (await _appointmentRepository.AnyAsync(a => a.UserId == id))
                throw new BusinessRuleException("The user has appointments assigned and cannot be deleted.");

            _repository.Delete(user);
            await _repository.SaveChangesAsync();
        }

        // El nombre de usuario es único, sin distinguir mayúsculas: no puede haber dos "Pepito".
        private async Task EnsureNameIsAvailableAsync(string name, int? currentUserId = null)
        {
            var existingUser = await _repository.GetByUsernameAsync(name);

            if (existingUser != null && existingUser.Id != currentUserId)
                throw new BusinessRuleException("Username already exists.");
        }

        private async Task<User> GetUserOrThrowAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("User not found.");

            return user;
        }
    }
}
