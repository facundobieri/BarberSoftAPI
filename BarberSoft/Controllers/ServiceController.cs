using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using BarberSoft.Security;

namespace BarberSoft.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        public ServicesController(IServiceService serviceService) => _serviceService = serviceService;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _serviceService.GetAllAsync());

        [HttpGet("byname/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var service = await _serviceService.GetByNameAsync(name);
            return Ok(service);
        }

        [HttpPost]
        [Authorize(Roles = Roles.AdminOrSysAdmin)]
        public async Task<IActionResult> Create([FromBody] CreateServiceRequest req)
        {
            var created = await _serviceService.CreateAsync(req);
            return CreatedAtAction(nameof(GetByName), new { name = created.Name }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = Roles.AdminOrSysAdmin)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateServiceRequest req)
        {
            var updated = await _serviceService.UpdateAsync(id, req);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.AdminOrSysAdmin)]
        public async Task<IActionResult> Delete(int id)
        {
            await _serviceService.DeleteAsync(id);
            return NoContent();
        }
    }
}