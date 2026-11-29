using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class UpdateMyProfileRequest
    {
        [StringLength(100)]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }
}