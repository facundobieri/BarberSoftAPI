using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    // Datos para crear o editar un servicio (PUT reemplaza todos los campos).
    public class ServiceRequest
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "The price cannot be negative.")]
        public decimal Price { get; set; }

        [Range(1, 1440)]
        public int DurationInMinutes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
