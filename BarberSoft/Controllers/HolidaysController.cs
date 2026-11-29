using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberSoft.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HolidaysController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HolidaysController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet("{year:int}")]
    public async Task<IActionResult> GetByYear(int year, CancellationToken cancellationToken)
    {
        if (year < 2000 || year > 2100)
            return BadRequest(new { message = "The requested year is invalid." });

        try
        {
            var client = _httpClientFactory.CreateClient("Holidays");
            var holidays = await client.GetFromJsonAsync<List<HolidayDto>>(
                $"api/v4/Holidays/AR/{year}", cancellationToken);

            return Ok(holidays ?? new List<HolidayDto>());
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { message = "The external holiday service is unavailable." });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(504, new { message = "The request to the holiday service timed out." });
        }
    }
}

public sealed record HolidayDto(DateOnly Date, string Name, bool NationalHoliday);
