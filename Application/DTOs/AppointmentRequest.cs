using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    // Datos para crear o reprogramar un turno.
    public class AppointmentRequest
    {
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

        [Range(1, int.MaxValue)]
        public int ServiceId { get; set; }

        // Barbero del turno. Lo envía Admin/SysAdmin; si el usuario es un barbero, se ignora y se usa él mismo.
        [Range(1, int.MaxValue)]
        public int? UserId { get; set; }

        // Nullable + [Required]: un DateTime común nunca es null, así que [Required] solo no detectaría que falta.
        [Required]
        public DateTime? Start { get; set; }
    }
}