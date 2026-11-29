using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class UpdateServiceRequest
    {
        [StringLength(150)]
        public string? Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "The price cannot be negative.")]
        public decimal? Price { get; set; }

        [Range(1, 1440)]
        public int? DurationInMinutes { get; set; }

        public bool? IsActive { get; set; }
    }
}
