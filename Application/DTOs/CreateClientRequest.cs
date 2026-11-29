using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreateClientRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
    }
}
