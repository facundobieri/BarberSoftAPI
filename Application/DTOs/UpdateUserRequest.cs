using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class UpdateUserRequest
    {
        public string? Name { get; set; }

        public string? Email { get; set; }

        [MinLength(8)]
        public string? Password { get; set; }
    }
}