using Application.Exceptions;
using System.Security.Claims;

namespace BarberSoft.Security
{
    // Extension methods sobre el usuario del token (User en los controllers).
    public static class ClaimsPrincipalExtensions
    {
        // Id del usuario logueado, leído del claim "sub" del token.
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirst(TokenClaims.UserId)?.Value;

            if (!int.TryParse(value, out var userId))
                throw new UnauthorizedException("The token does not contain a valid user id.");

            return userId;
        }

        public static bool IsBarber(this ClaimsPrincipal user) => user.IsInRole(Roles.Barber);

        public static bool IsSysAdmin(this ClaimsPrincipal user) => user.IsInRole(Roles.SysAdmin);
    }
}
