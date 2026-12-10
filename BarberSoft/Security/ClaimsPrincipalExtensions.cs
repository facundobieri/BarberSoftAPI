using System.Security.Claims;

namespace BarberSoft.Security
{
    public static class ClaimsPrincipalExtensions
    {
        // Id del usuario logueado. Viene en el claim "sub" del token, que .NET expone como NameIdentifier.
        public static int GetUserId(this ClaimsPrincipal user) =>
            int.Parse(user.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
    }
}
