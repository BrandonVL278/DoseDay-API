using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class InventoryMovementService : IInventoryMovementService
{
    private readonly IInventoryMovementRepository _movementRepository;
    private readonly ITrackedItemRepository _itemRepository;

    public InventoryMovementService(
        IInventoryMovementRepository movementRepository,
        ITrackedItemRepository itemRepository)
    {
        _movementRepository = movementRepository;
        _itemRepository = itemRepository;
    }

    public Task<List<InventoryMovement>> GetByTrackedItemAsync(
        int trackedItemId,
        int userId)
    {
        return _movementRepository.GetByTrackedItemAsync(trackedItemId, userId);
    }

    public async Task<InventoryMovement> CreateAsync(
        InventoryMovement movement,
        int userId)
    {
        var item = await _itemRepository.GetByIdAsync(movement.TrackedItemId, userId);

        if (item is null)
            throw new ArgumentException("El artículo no existe.");

        if (movement.QuantityChange == 0)
            throw new ArgumentException("El movimiento debe cambiar la cantidad.");

        if (movement.Type == InventoryMovementType.Restock &&
            movement.QuantityChange <= 0)
        {
            throw new ArgumentException("Una reposición debe tener una cantidad positiva.");
        }

        movement.OccurredAt = DateTimeOffset.UtcNow;

        await _movementRepository.AddAsync(movement);
        return movement;
    }
}