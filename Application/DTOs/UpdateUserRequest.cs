using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class UpdateUserRequest
    {
        [StringLength(100)]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [MinLength(8)]
        public string? Password { get; set; }
    }
}