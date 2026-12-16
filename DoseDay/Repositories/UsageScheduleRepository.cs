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

    public async Task AddAsync(UsageSchedule schedule)
    {
        await _context.UsageSchedules.AddAsync(schedule);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(UsageSchedule schedule, int userId)
    {
        var existingSchedule = await _context.UsageSchedules
            .Include(x => x.Days)
            .FirstOrDefaultAsync(x =>
                x.Id == schedule.Id &&
                x.TrackedItem.UserId == userId);

        if (existingSchedule is null)
            return false;

        existingSchedule.QuantityPerOccurrence = schedule.QuantityPerOccurrence;
        existingSchedule.StartsOn = schedule.StartsOn;
        existingSchedule.EndsOn = schedule.EndsOn;
        existingSchedule.LocalTime = schedule.LocalTime;
        existingSchedule.IsActive = schedule.IsActive;

        // Sustituye los días asociados por los nuevos días.
        _context.UsageScheduleDays.RemoveRange(existingSchedule.Days);
        existingSchedule.Days.Clear();

        foreach (var day in schedule.Days)
        {
            existingSchedule.Days.Add(new UsageScheduleDay
            {
                UsageScheduleId = existingSchedule.Id,
                Day = day.Day
            });
        }

        await _context.SaveChangesAsync();
        return true;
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