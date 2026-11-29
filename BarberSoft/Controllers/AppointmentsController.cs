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

            if (appointment == null)
                return NotFound();

            if (User.IsInRole("Barber"))
            {
                var userIdClaim = User.FindFirst("sub")?.Value;

                if (!int.TryParse(userIdClaim, out int userId))
                    return Unauthorized();

                if (appointment.UserId != userId)
                    return NotFound();
            }

            return Ok(appointment);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request)
        {
            try
            {
                var created = await _appointmentService.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentRequest request)
        {
            try
            {
                var updated = await _appointmentService.UpdateAsync(id, request);

                if (updated == null)
                    return NotFound();

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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

                if (existingAppointment == null)
                    return NotFound();

                if (existingAppointment.UserId != userId)
                    return NotFound();
            }

            try
            {
                var appointment = await _appointmentService.ChangeStatusAsync(id, request);

                if (appointment == null)
                    return NotFound();

                return Ok(appointment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/payment")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> RegisterPayment(int id, [FromBody] RegisterPaymentRequest request)
        {
            try
            {
                var appointment = await _appointmentService.RegisterPaymentAsync(id, request);

                if (appointment == null)
                    return NotFound();

                return Ok(appointment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SysAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _appointmentService.DeleteAsync(id);

                if (!deleted)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}