using DoseDay.Data;
using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoseDay.Repositories;

public class TrackedItemRepository : ITrackedItemRepository
{
    private readonly DoseDayDbContext _context;

    public TrackedItemRepository(DoseDayDbContext context)
    {
        _context = context;
    }

    public Task<TrackedItem?> GetByIdAsync(int id, int userId)
    {
        return _context.TrackedItems
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
    }

    public Task<List<TrackedItem>> GetAllByUserAsync(int userId)
    {
        return _context.TrackedItems
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.Name)
            .ToListAsync();
    }

    public async Task AddAsync(TrackedItem item)
    {
        await _context.TrackedItems.AddAsync(item);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(TrackedItem item, int userId)
    {
        var existingItem = await _context.TrackedItems
            .FirstOrDefaultAsync(x => x.Id == item.Id && x.UserId == userId);

        if (existingItem is null)
            return false;

        existingItem.Name = item.Name;
        existingItem.StartingQuantity = item.StartingQuantity;
        existingItem.Unit = item.Unit;
        existingItem.ColorHex = item.ColorHex;
        existingItem.AlertThresholdPercent = item.AlertThresholdPercent;
        existingItem.IsActive = item.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }
}