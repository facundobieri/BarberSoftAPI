using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreatePrivilegedUserRequest : CreateUserRequest
    {
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}