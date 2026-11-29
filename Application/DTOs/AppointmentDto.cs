using Domain.Enum;

namespace Application.DTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public int ClientId { get; set; }

        public int ServiceId { get; set; }

        public int UserId { get; set; }

        public decimal TotalAmount { get; set; }

        public AppointmentStatus Status { get; set; }

        public bool IsPaid { get; set; }

        public string? PaymentMethod { get; set; }

        public DateTime? PaymentDate { get; set; }
    }
}