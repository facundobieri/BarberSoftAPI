using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(IUserRepository repository, IPasswordHasher<User> passwordHasher)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
        }

        // Devuelve el usuario si el email y la contraseña son correctos; si no, null.
        public async Task<UserDto?> ValidateCredentialsAsync(LoginRequest request)
        {
            var user = await _repository.GetByEmailAsync(request.Email);

            if (user == null)
                return null;

            // La contraseña se guarda hasheada: se compara el hash, nunca el texto plano.
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            return user.MapToDto();
        }
    }
}
