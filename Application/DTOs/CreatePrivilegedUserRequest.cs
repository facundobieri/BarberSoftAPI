using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreatePrivilegedUserRequest : CreateUserRequest
    {
        [Required]
        [EnumDataType(typeof(UserRole))]
        public UserRole? Role { get; set; }
    }
}
