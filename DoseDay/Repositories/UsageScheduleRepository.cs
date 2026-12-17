using DoseDay.Data;
using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoseDay.Repositories;

public class UsageScheduleRepository : IUsageScheduleRepository
{
    private readonly DoseDayDbContext _context;

    public UsageScheduleRepository(DoseDayDbContext context)
    {
        _context = context;
    }

    public Task<UsageSchedule?> GetByIdAsync(int id, int userId)
    {
        return _context.UsageSchedules
            .Include(schedule => schedule.Days)
            .FirstOrDefaultAsync(schedule =>
                schedule.Id == id &&
                schedule.TrackedItem.UserId == userId);
    }

    public Task<List<UsageSchedule>> GetByTrackedItemAsync(
        int trackedItemId,
        int userId)
    {
        return _context.UsageSchedules
            .Include(schedule => schedule.Days)
            .Where(schedule =>
                schedule.TrackedItemId == trackedItemId &&
                schedule.TrackedItem.UserId == userId)
            .OrderBy(schedule => schedule.StartsOn)
            .ToListAsync();
    }

    public async Task<bool> AddAsync(UsageSchedule schedule, int userId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await OccurrencePlanner.LockItemAsync(_context, schedule.TrackedItemId);
        var item = await _context.TrackedItems.Include(i => i.User)
            .SingleOrDefaultAsync(i => i.Id == schedule.TrackedItemId && i.UserId == userId);
        if (item is null || !item.IsActive)
            return false;

        schedule.TrackedItem = item;
        var localNow = OccurrencePlanner.LocalNow(item.User.TimeZoneId);
        _context.UsageSchedules.Add(schedule);
        var rows = new List<ConsumptionOccurrence>();
        OccurrencePlanner.CloseElapsed(_context, schedule, rows, localNow);
        OccurrencePlanner.ReconcileFuture(_context, schedule, rows, localNow);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(UsageSchedule schedule, int userId)
    {
        var itemId = await _context.UsageSchedules
            .Where(s => s.Id == schedule.Id && s.TrackedItem.UserId == userId)
            .Select(s => (int?)s.TrackedItemId).SingleOrDefaultAsync();
        if (itemId is null)
            return false;

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await OccurrencePlanner.LockItemAsync(_context, itemId.Value);
        var existing = await SchedulesForItem(itemId.Value).SingleAsync(s => s.Id == schedule.Id);
        var localNow = OccurrencePlanner.LocalNow(existing.TrackedItem.User.TimeZoneId);
        var days = schedule.Days.Select(d => d.Day).ToHashSet();
        var changed = existing.QuantityPerOccurrence != schedule.QuantityPerOccurrence ||
            existing.StartsOn != schedule.StartsOn || existing.EndsOn != schedule.EndsOn ||
            existing.LocalTime != schedule.LocalTime || existing.IsActive != schedule.IsActive ||
            !days.SetEquals(existing.Days.Select(d => d.Day));

        var rows = await OccurrencePlanner.LoadAsync(_context, existing.Id, OccurrencePlanner.FirstDate(existing));
        OccurrencePlanner.CloseElapsed(_context, existing, rows, localNow);

        if (changed)
        {
            existing.GenerateFrom = OccurrencePlanner.Cutover(schedule.LocalTime, localNow);
            existing.QuantityPerOccurrence = schedule.QuantityPerOccurrence;
            existing.StartsOn = schedule.StartsOn;
            existing.EndsOn = schedule.EndsOn;
            existing.LocalTime = schedule.LocalTime;
            existing.IsActive = schedule.IsActive;

            foreach (var day in existing.Days.Where(d => !days.Contains(d.Day)).ToList())
            {
                existing.Days.Remove(day);
                _context.UsageScheduleDays.Remove(day);
            }

            foreach (var day in days.Except(existing.Days.Select(d => d.Day)).ToList())
                existing.Days.Add(new UsageScheduleDay { Day = day });
        }

        OccurrencePlanner.ReconcileFuture(_context, existing, rows, localNow);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public Task<List<int>> GetItemIdsForOccurrenceMaintenanceAsync() =>
        _context.UsageSchedules.Select(s => s.TrackedItemId).Distinct().ToListAsync();

    public async Task ReconcileItemAsync(int itemId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await OccurrencePlanner.LockItemAsync(_context, itemId);
        foreach (var schedule in await SchedulesForItem(itemId).ToListAsync())
        {
            var localNow = OccurrencePlanner.LocalNow(schedule.TrackedItem.User.TimeZoneId);
            var rows = await OccurrencePlanner.LoadAsync(_context, schedule.Id, OccurrencePlanner.FirstDate(schedule));
            OccurrencePlanner.CloseElapsed(_context, schedule, rows, localNow);
            OccurrencePlanner.ReconcileFuture(_context, schedule, rows, localNow);
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        _context.ChangeTracker.Clear();
    }

    private IQueryable<UsageSchedule> SchedulesForItem(int itemId) =>
        _context.UsageSchedules.Where(s => s.TrackedItemId == itemId)
            .Include(s => s.Days).Include(s => s.TrackedItem).ThenInclude(i => i.User);
}
