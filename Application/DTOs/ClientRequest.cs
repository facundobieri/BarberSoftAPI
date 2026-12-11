using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    // Datos para crear o editar un cliente (PUT reemplaza todos los campos).
    public class ClientRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
    }
}
