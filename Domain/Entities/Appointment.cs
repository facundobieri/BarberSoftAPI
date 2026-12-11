using Domain.Enum;

namespace Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public int ClientId { get; set; }

        public int ServiceId { get; set; }

        // Barbero asignado al turno.
        public int UserId { get; set; }

        public decimal TotalAmount { get; set; }

        public AppointmentStatus Status { get; set; }

        // Fecha en que se completó y cobró el turno (el monto es TotalAmount).
        public DateTime? PaymentDate { get; set; }
    }
}
