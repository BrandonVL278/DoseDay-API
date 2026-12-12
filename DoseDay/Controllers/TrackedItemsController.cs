using System.Security.Claims;
using DoseDay.Models;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DoseDay.DTOs.Items;

namespace DoseDay.Controllers;

[ApiController]
[Authorize]
[Route("api/items")]
public class TrackedItemsController : ControllerBase
{
    private readonly ITrackedItemService _service;

    public TrackedItemsController(ITrackedItemService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _service.GetAllByUserAsync(UserId);

        return Ok(items.Select(item => new
        {
            item.Id,
            item.Name,
            item.StartingQuantity,
            item.Unit,
            item.ColorHex,
            item.AlertThresholdPercent,
            item.IsActive
        }));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id, UserId);

        if (item is null)
            return NotFound();

        return Ok(new
        {
            item.Id,
            item.Name,
            item.StartingQuantity,
            item.Unit,
            item.ColorHex,
            item.AlertThresholdPercent,
            item.IsActive
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTrackedItemDto dto)
    {
        var item = new TrackedItem
        {
            Name = dto.Name,
            StartingQuantity = dto.StartingQuantity,
            Unit = dto.Unit,
            ColorHex = dto.ColorHex,
            AlertThresholdPercent = dto.AlertThresholdPercent,
            IsActive = true,
            UserId = UserId,
            User = null!,
            UsageSchedules = [],
            InventoryMovements = []
        };

        try
        {
            await _service.CreateAsync(item, UserId);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, new
        {
            item.Id,
            item.Name,
            item.StartingQuantity,
            item.Unit,
            item.ColorHex,
            item.AlertThresholdPercent,
            item.IsActive
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
    int id,
    [FromBody] UpdateTrackedItemDto dto)
    {
        var item = await _service.GetByIdAsync(id, UserId);

        if (item is null)
            return NotFound();

        item.Name = dto.Name;
        item.Unit = dto.Unit;
        item.ColorHex = dto.ColorHex;
        item.AlertThresholdPercent = dto.AlertThresholdPercent;
        item.IsActive = dto.IsActive;

        try
        {
            var updated = await _service.UpdateAsync(item, UserId);

            if (!updated)
                return NotFound();

            return NoContent();
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
    }
}