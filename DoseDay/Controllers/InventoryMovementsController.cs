using System.Security.Claims;
using DoseDay.Models;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoseDay.Controllers;

[ApiController]
[Authorize]
[Route("api/items/{trackedItemId:int}/inventory-movements")]
public class InventoryMovementsController : ControllerBase
{
    private readonly IInventoryMovementService _service;

    public InventoryMovementsController(
        IInventoryMovementService service)
    {
        _service = service;
    }

    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetByTrackedItem(int trackedItemId)
    {
        var movements =
            await _service.GetByTrackedItemAsync(trackedItemId, UserId);

        return Ok(movements.Select(movement => new
        {
            movement.Id,
            movement.TrackedItemId,
            movement.Type,
            movement.QuantityChange,
            movement.Note,
            movement.OccurredAt
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        int trackedItemId,
        InventoryMovement movement)
    {
        movement.Id = 0;
        movement.TrackedItemId = trackedItemId;
        movement.TrackedItem = null!;

        try
        {
            await _service.CreateAsync(movement, UserId);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }

        return Ok(new
        {
            movement.Id,
            movement.TrackedItemId,
            movement.Type,
            movement.QuantityChange,
            movement.Note,
            movement.OccurredAt
        });
    }
}