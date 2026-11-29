using Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class ChangeAppointmentStatusRequest
    {
        [Required]
        [EnumDataType(typeof(AppointmentStatus))]
        public AppointmentStatus? Status { get; set; }
    }
}