using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class ChangeMyPasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; } = string.Empty;
    }
}