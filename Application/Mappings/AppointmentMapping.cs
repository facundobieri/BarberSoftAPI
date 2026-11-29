using Application.DTOs;
using Domain.Entities;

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
                Status = appointment.Status,
                IsPaid = appointment.IsPaid,
                PaymentMethod = appointment.PaymentMethod,
                PaymentDate = appointment.PaymentDate
            };
        }
    }
}