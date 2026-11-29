using Microsoft.IdentityModel.JsonWebTokens;

namespace BarberSoft.Security
{
    // Nombres de los datos (claims) que guardamos en el JWT.
    // Se usan al crear el token, al validarlo y al leerlo, siempre desde acá.
    public static class TokenClaims
    {
        public const string UserId = JwtRegisteredClaimNames.Sub;
        public const string Email = JwtRegisteredClaimNames.Email;

        // No hay un nombre estándar de JWT para el rol; usamos "role".
        public const string Role = "role";
    }
}
