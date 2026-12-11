using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreateUserRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        // Opcional: si no viene, se crea un Barber. Admin y SysAdmin solo los puede crear un SysAdmin.
        [EnumDataType(typeof(UserRole))]
        public UserRole? Role { get; set; }
    }
}
