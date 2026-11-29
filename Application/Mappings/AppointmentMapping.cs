using Application.DTOs;
using Domain.Entities;
using Domain.Enum;

namespace Application.Mappings
{
    public static class AppointmentMapping
    {
        public static AppointmentDto MapToDto(this Appointment appointment)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                Start = appointment.Start,
                End = appointment.End,
                ClientId = appointment.ClientId,
                ServiceId = appointment.ServiceId,
                UserId = appointment.UserId,
                TotalAmount = appointment.TotalAmount,
                Status = GetCurrentStatus(appointment),
                PaymentDate = appointment.PaymentDate
            };
        }

        // "En curso" no se guarda: un turno agendado se muestra en curso mientras transcurre su horario.
        private static AppointmentStatus GetCurrentStatus(Appointment appointment)
        {
            var now = DateTime.Now;

            if (appointment.Status == AppointmentStatus.Scheduled &&
                now >= appointment.Start && now < appointment.End)
            {
                return AppointmentStatus.InProgress;
            }

            return appointment.Status;
        }
    }
}