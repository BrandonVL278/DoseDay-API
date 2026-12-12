using DoseDay.Models;

namespace DoseDay.Services.Interfaces;

public interface IInventoryMovementService
{
    Task<List<InventoryMovement>> GetByTrackedItemAsync(
        int trackedItemId,
        int userId);

    Task<InventoryMovement> CreateAsync(
        InventoryMovement movement,
        int userId);
}