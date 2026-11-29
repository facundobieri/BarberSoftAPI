using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberSoft.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();

            if (User.IsInRole("Barber"))
            {
                var userIdClaim = User.FindFirst("sub")?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                    return Unauthorized();

                appointments = appointments.Where(a => a.UserId == userId);
            }

            return Ok(appointments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);

            if (User.IsInRole("Barber"))
            {
                var userIdClaim = User.FindFirst("sub")?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                    return Unauthorized();

                if (appointment.UserId != userId)
                    return NotFound(new { message = "Appointment not found." });
            }

            return Ok(appointment);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request)
        {
            var created = await _appointmentService.CreateAsync(request);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentRequest request)
        {
            var updated = await _appointmentService.UpdateAsync(id, request);

            return Ok(updated);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Barber,Admin,SysAdmin")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeAppointmentStatusRequest request)
        {
            if (User.IsInRole("Barber"))
            {
                var userIdClaim = User.FindFirst("sub")?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                    return Unauthorized();

                var existingAppointment = await _appointmentService.GetByIdAsync(id);

                if (existingAppointment.UserId != userId)
                    return NotFound(new { message = "Appointment not found." });
            }

            var appointment = await _appointmentService.ChangeStatusAsync(id, request);

            return Ok(appointment);
        }

        [HttpPut("{id}/payment")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> RegisterPayment(int id, [FromBody] RegisterPaymentRequest request)
        {
            var appointment = await _appointmentService.RegisterPaymentAsync(id, request);

            return Ok(appointment);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _appointmentService.DeleteAsync(id);

            return NoContent();
        }
    }
}
