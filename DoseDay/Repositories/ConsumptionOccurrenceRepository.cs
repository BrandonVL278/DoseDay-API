using DoseDay.Data;
using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoseDay.Repositories;

public class ConsumptionOccurrenceRepository
    : IConsumptionOccurrenceRepository
{
    private readonly DoseDayDbContext _context;

    public ConsumptionOccurrenceRepository(DoseDayDbContext context)
    {
        _context = context;
    }

    public Task<ConsumptionOccurrence?> GetByIdAsync(int id, int userId)
    {
        return _context.ConsumptionOccurrences
            .Include(occurrence => occurrence.UsageSchedule)
                .ThenInclude(schedule => schedule.TrackedItem)
            .FirstOrDefaultAsync(occurrence =>
                occurrence.Id == id &&
                occurrence.UsageSchedule.TrackedItem.UserId == userId);
    }

    public Task<List<ConsumptionOccurrence>> GetByDateRangeAsync(
        int trackedItemId,
        int userId,
        DateOnly startDate,
        DateOnly endDate)
    {
        return _context.ConsumptionOccurrences
            .Include(occurrence => occurrence.UsageSchedule)
            .Where(occurrence =>
                occurrence.UsageSchedule.TrackedItemId == trackedItemId &&
                occurrence.UsageSchedule.TrackedItem.UserId == userId &&
                occurrence.OccurrenceDate >= startDate &&
                occurrence.OccurrenceDate <= endDate)
            .OrderBy(occurrence => occurrence.OccurrenceDate)
            .ThenBy(occurrence => occurrence.ScheduledTime)
            .ToListAsync();
    }

    public async Task AddAsync(ConsumptionOccurrence occurrence)
    {
        await _context.ConsumptionOccurrences.AddAsync(occurrence);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(
        ConsumptionOccurrence occurrence,
        int userId)
    {
        var existingOccurrence = await _context.ConsumptionOccurrences
            .Include(x => x.UsageSchedule)
                .ThenInclude(x => x.TrackedItem)
            .FirstOrDefaultAsync(x =>
                x.Id == occurrence.Id &&
                x.UsageSchedule.TrackedItem.UserId == userId);

        if (existingOccurrence is null)
            return false;

        existingOccurrence.ConsumedQuantity = occurrence.ConsumedQuantity;
        existingOccurrence.Status = occurrence.Status;

        await _context.SaveChangesAsync();
        return true;
    }
}