using Application.DTOs;
using Application.Exceptions;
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
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository repository, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        // Valida las credenciales y, si son correctas, genera el token.
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _repository.GetByEmailAsync(request.Email);

            if (user == null)
                throw new UnauthorizedException("Invalid credentials.");

            // La contraseña se guarda hasheada: se compara el hash, nunca el texto plano.
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedException("Invalid credentials.");

            var userDto = user.MapToDto();

            return new LoginResponse
            {
                User = userDto,
                Token = _tokenService.GenerateToken(userDto)
            };
        }
    }
}
