using Domain.Enum;

namespace BarberSoft.Security
{
    // Nombres de los roles para [Authorize(Roles = ...)] y User.IsInRole(...).
    // Salen del enum UserRole con nameof: si alguien escribe mal un rol, no compila.
    public static class Roles
    {
        public const string Barber = nameof(UserRole.Barber);
        public const string Admin = nameof(UserRole.Admin);
        public const string SysAdmin = nameof(UserRole.SysAdmin);

        public const string AdminOrSysAdmin = Admin + "," + SysAdmin;
        public const string All = Barber + "," + Admin + "," + SysAdmin;
    }
}
