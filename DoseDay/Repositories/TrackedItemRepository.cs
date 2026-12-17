using DoseDay.Data;
using DoseDay.DTOs.Items;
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
        return _context.TrackedItems.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
    }

    public async Task<List<TrackedItemDetailsDto>> GetAllByUserAsync(int userId) =>
        await (await WithStockAsync(userId)).ToListAsync();

    public async Task<TrackedItemDetailsDto?> GetDetailsAsync(int id, int userId) =>
        await (await WithStockAsync(userId, id)).SingleOrDefaultAsync();

    private async Task<IQueryable<TrackedItemDetailsDto>> WithStockAsync(int userId, int? id = null)
    {
        var timeZoneId = await _context.Users.Where(u => u.Id == userId)
            .Select(u => u.TimeZoneId).SingleOrDefaultAsync();
        var localNow = OccurrencePlanner.LocalNow(timeZoneId);
        var today = DateOnly.FromDateTime(localNow.DateTime);
        var now = TimeOnly.FromDateTime(localNow.DateTime);

        // A due pending row counts until the worker closes it, or the user marks it skipped.
        return _context.TrackedItems.Where(item => item.UserId == userId && (id == null || item.Id == id))
            .OrderBy(item => item.Name)
            .Select(item => new TrackedItemDetailsDto(
                item.Id, item.Name, item.StartingQuantity,
                item.StartingQuantity + (item.InventoryMovements.Sum(m => (decimal?)m.QuantityChange) ?? 0m)
                    - (_context.ConsumptionOccurrences
                        .Where(o => o.UsageSchedule.TrackedItemId == item.Id &&
                            (o.Status == ConsumptionStatus.Consumed || o.Status == ConsumptionStatus.Partial ||
                             (o.Status == ConsumptionStatus.Pending &&
                              (o.OccurrenceDate < today ||
                               (o.OccurrenceDate == today && o.ScheduledTime <= now)))))
                        .Sum(o => (decimal?)(o.Status == ConsumptionStatus.Pending
                            ? o.PlannedQuantity : o.ConsumedQuantity)) ?? 0m),
                item.Unit, item.ColorHex, item.AlertThresholdPercent, item.IsActive));
    }

    public async Task AddAsync(TrackedItem item)
    {
        await _context.TrackedItems.AddAsync(item);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(TrackedItem item, int userId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await OccurrencePlanner.LockItemAsync(_context, item.Id);
        var existingItem = await _context.TrackedItems.Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == item.Id && x.UserId == userId);

        if (existingItem is null)
            return false;

        existingItem.Name = item.Name;
        existingItem.Unit = item.Unit;
        existingItem.ColorHex = item.ColorHex;
        existingItem.AlertThresholdPercent = item.AlertThresholdPercent;
        if (existingItem.IsActive != item.IsActive)
        {
            var localNow = OccurrencePlanner.LocalNow(existingItem.User.TimeZoneId);
            var schedules = await _context.UsageSchedules.Where(s => s.TrackedItemId == item.Id)
                .Include(s => s.Days).ToListAsync();
            var occurrences = new Dictionary<int, List<ConsumptionOccurrence>>();
            foreach (var schedule in schedules)
            {
                var rows = await OccurrencePlanner.LoadAsync(
                    _context, schedule.Id, OccurrencePlanner.FirstDate(schedule));
                OccurrencePlanner.CloseElapsed(_context, schedule, rows, localNow);
                occurrences.Add(schedule.Id, rows);
            }

            existingItem.IsActive = item.IsActive;
            foreach (var schedule in schedules)
            {
                if (item.IsActive)
                    schedule.GenerateFrom = OccurrencePlanner.Cutover(schedule.LocalTime, localNow);
                OccurrencePlanner.ReconcileFuture(_context, schedule, occurrences[schedule.Id], localNow);
            }
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }
}