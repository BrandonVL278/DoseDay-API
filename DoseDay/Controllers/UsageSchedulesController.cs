using DoseDay.DTOs.Schedules;
using DoseDay.Models;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DoseDay.Controllers;

[ApiController]
[Authorize]
[Route("api/items/{trackedItemId:int}/schedules")]
public class UsageSchedulesController : ControllerBase
{
    private readonly IUsageScheduleService _service;

    public UsageSchedulesController(IUsageScheduleService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetByTrackedItem(int trackedItemId)
    {
        var schedules =
            await _service.GetByTrackedItemAsync(trackedItemId, UserId);

        return Ok(schedules.Select(schedule => new
        {
            schedule.Id,
            schedule.TrackedItemId,
            schedule.QuantityPerOccurrence,
            schedule.StartsOn,
            schedule.EndsOn,
            schedule.LocalTime,
            schedule.IsActive,
            Days = schedule.Days.Select(day => day.Day)
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        int trackedItemId,
        [FromBody] CreateUsageScheduleDto dto)
    {
        var schedule = new UsageSchedule
        {
            TrackedItemId = trackedItemId,
            QuantityPerOccurrence = dto.QuantityPerOccurrence,
            StartsOn = dto.StartsOn,
            EndsOn = dto.EndsOn,
            LocalTime = dto.LocalTime,
            IsActive = true,
            TrackedItem = null!,
            Occurrences = [],
            Days = dto.Days
                .Select(day => new UsageScheduleDay { Day = day })
                .ToList()
        };

        try
        {
            await _service.CreateAsync(schedule, UserId);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }

        return CreatedAtAction(
            nameof(GetByTrackedItem),
            new { trackedItemId },
            new
            {
                schedule.Id,
                schedule.TrackedItemId,
                schedule.QuantityPerOccurrence,
                schedule.StartsOn,
                schedule.EndsOn,
                schedule.LocalTime,
                schedule.IsActive,
                Days = schedule.Days.Select(day => day.Day)
            });
    }

    [HttpPut("~/api/schedules/{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateUsageScheduleDto dto)
    {
        var schedule = new UsageSchedule
        {
            Id = id,
            QuantityPerOccurrence = dto.QuantityPerOccurrence,
            StartsOn = dto.StartsOn,
            EndsOn = dto.EndsOn,
            LocalTime = dto.LocalTime,
            IsActive = dto.IsActive,
            Days = dto.Days
                .Select(day => new UsageScheduleDay { Day = day })
                .ToList()
        };

        try
        {
            var updated = await _service.UpdateAsync(schedule, UserId);

            if (!updated)
                return NotFound();

            return NoContent();
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
    }

    public Task<List<UsageSchedule>> GetAllForOccurrenceMaintenanceAsync()
    {
        return _context.UsageSchedules
            .Include(schedule => schedule.Days)
            .Include(schedule => schedule.TrackedItem)
                .ThenInclude(item => item.User)
            .AsNoTracking()
            .ToListAsync();
    }
}