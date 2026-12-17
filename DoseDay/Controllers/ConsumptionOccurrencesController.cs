using DoseDay.DTOs.Occurrences;
using DoseDay.Models;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DoseDay.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class ConsumptionOccurrencesController : ControllerBase
{
    private readonly IConsumptionOccurrenceService _service;

    public ConsumptionOccurrencesController(
        IConsumptionOccurrenceService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("items/{trackedItemId:int}/occurrences")]
    public async Task<IActionResult> GetByDateRange(
        int trackedItemId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        try
        {
            var occurrences = await _service.GetByDateRangeAsync(
                trackedItemId,
                UserId,
                startDate,
                endDate);

            return Ok(occurrences.Select(occurrence => new
            {
                occurrence.Id,
                occurrence.UsageScheduleId,
                occurrence.OccurrenceDate,
                occurrence.ScheduledTime,
                occurrence.PlannedQuantity,
                occurrence.ConsumedQuantity,
                occurrence.Status,
                occurrence.CreatedAt
            }));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
    }

    [HttpPut("occurrences/{id:int}")]
    public async Task<IActionResult> Update(
    int id,
    [FromBody] UpdateConsumptionOccurrenceDto dto)
    {
        var occurrence = await _service.GetByIdAsync(id, UserId);

        if (occurrence is null)
            return NotFound();

        occurrence.Status = dto.Status;
        occurrence.ConsumedQuantity = dto.ConsumedQuantity ?? 0m;

        try
        {
            var updated = await _service.UpdateAsync(occurrence, UserId);

            if (!updated)
                return NotFound();

            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { Message = "El horario cambió. Vuelve a consultar el consumo." });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
    }
}