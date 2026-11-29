using Application.DTOs;

namespace Application.Interfaces
{
    // Genera el token de autenticación para un usuario ya validado.
    // La implementación (JWT) vive en el proyecto API: Application no conoce los detalles del token.
    public interface ITokenService
    {
        string GenerateToken(UserDto user);
    }
}
