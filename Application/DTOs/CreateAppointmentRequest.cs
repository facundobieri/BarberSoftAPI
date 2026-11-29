using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreateAppointmentRequest
    {
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

        [Range(1, int.MaxValue)]
        public int ServiceId { get; set; }

        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        public DateTime Start { get; set; }
    }
}