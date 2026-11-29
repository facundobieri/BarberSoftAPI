using Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entities
{
    public class Appointment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public DateTime Start { get; set; }

        [Required]
        public DateTime End { get; set; }

        [Required]
        [ForeignKey("Client")]
        public int ClientId { get; set; }

        [Required]
        [ForeignKey("Service")]
        public int ServiceId { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        public AppointmentStatus Status { get; set; }

        // Identifies the barber assigned to the appointment.
        public int UserId { get; set; }

        public bool IsPaid { get; set; } = false;

        public string? PaymentMethod { get; set; }

        public DateTime? PaymentDate { get; set; }
    }
}
