using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class UpdateClientRequest
    {
        [StringLength(100)]
        public string? Name { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }
    }
}
