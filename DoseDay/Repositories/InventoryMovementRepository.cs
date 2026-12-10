using DoseDay.Data;
using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoseDay.Repositories;

public class InventoryMovementRepository : IInventoryMovementRepository
{
    private readonly DoseDayDbContext _context;

    public InventoryMovementRepository(DoseDayDbContext context)
    {
        _context = context;
    }

    public Task<List<InventoryMovement>> GetByTrackedItemAsync(
        int trackedItemId,
        int userId)
    {
        return _context.InventoryMovements
            .Where(movement =>
                movement.TrackedItemId == trackedItemId &&
                movement.TrackedItem.UserId == userId)
            .OrderByDescending(movement => movement.OccurredAt)
            .ToListAsync();
    }

    public async Task AddAsync(InventoryMovement movement)
    {
        await _context.InventoryMovements.AddAsync(movement);
        await _context.SaveChangesAsync();
    }
}