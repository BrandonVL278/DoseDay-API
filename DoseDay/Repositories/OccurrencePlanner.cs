using DoseDay.Data;
using DoseDay.Models;
using Microsoft.EntityFrameworkCore;

namespace DoseDay.Repositories;

internal static class OccurrencePlanner
{
    internal static DateTimeOffset LocalNow(string? timeZoneId)
    {
        try
        {
            return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById(
                    string.IsNullOrWhiteSpace(timeZoneId) ? "America/Mexico_City" : timeZoneId));
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            return DateTimeOffset.UtcNow;
        }
    }

    // All occurrence writers take the same per-item lock inside their transaction.
    internal static Task LockItemAsync(DoseDayDbContext db, int itemId) =>
        db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(47629, {itemId})");

    internal static Task<List<ConsumptionOccurrence>> LoadAsync(
        DoseDayDbContext db, int scheduleId, DateOnly from) =>
        db.ConsumptionOccurrences.Where(o => o.UsageScheduleId == scheduleId &&
            (o.OccurrenceDate >= from || o.Status == ConsumptionStatus.Pending)).ToListAsync();

    internal static DateOnly FirstDate(UsageSchedule schedule) =>
        schedule.GenerateFrom is { } from && from > schedule.StartsOn ? from : schedule.StartsOn;

    internal static DateOnly Cutover(TimeOnly? newTime, DateTimeOffset localNow)
    {
        var today = DateOnly.FromDateTime(localNow.DateTime);
        return HasElapsed(today, newTime, localNow) ? today.AddDays(1) : today;
    }

    internal static void CloseElapsed(
        DoseDayDbContext db, UsageSchedule schedule, List<ConsumptionOccurrence> rows,
        DateTimeOffset localNow)
    {
        foreach (var row in rows.Where(o => o.Status == ConsumptionStatus.Pending &&
                     HasElapsed(o.OccurrenceDate, o.ScheduledTime, localNow)))
        {
            row.Status = ConsumptionStatus.Consumed;
            row.ConsumedQuantity = row.PlannedQuantity;
        }

        if (!schedule.IsActive || !schedule.TrackedItem.IsActive)
            return;

        var today = DateOnly.FromDateTime(localNow.DateTime);
        AddMissing(db, schedule, rows, today,
            date => HasElapsed(date, schedule.LocalTime, localNow), ConsumptionStatus.Consumed);
    }

    internal static void ReconcileFuture(
        DoseDayDbContext db, UsageSchedule schedule, List<ConsumptionOccurrence> rows,
        DateTimeOffset localNow)
    {
        var horizon = DateOnly.FromDateTime(localNow.DateTime).AddDays(30);
        var active = schedule.IsActive && schedule.TrackedItem.IsActive;
        var first = FirstDate(schedule);
        var days = schedule.Days.Select(d => d.Day).ToHashSet();
        foreach (var row in rows.Where(o => o.Status == ConsumptionStatus.Pending))
        {
            if (!active || row.OccurrenceDate < first ||
                (schedule.EndsOn is { } end && row.OccurrenceDate > end) ||
                !days.Contains(row.OccurrenceDate.DayOfWeek) ||
                HasElapsed(row.OccurrenceDate, schedule.LocalTime, localNow))
            {
                db.ConsumptionOccurrences.Remove(row);
                continue;
            }

            row.ScheduledTime = schedule.LocalTime;
            row.PlannedQuantity = schedule.QuantityPerOccurrence;
        }

        if (active)
            AddMissing(db, schedule, rows, horizon,
                date => !HasElapsed(date, schedule.LocalTime, localNow), ConsumptionStatus.Pending);
    }

    private static void AddMissing(
        DoseDayDbContext db, UsageSchedule schedule, List<ConsumptionOccurrence> rows,
        DateOnly through, Func<DateOnly, bool> include, ConsumptionStatus status)
    {
        var last = schedule.EndsOn is { } end && end < through ? end : through;
        var days = schedule.Days.Select(d => d.Day).ToHashSet();
        var dates = rows.Select(o => o.OccurrenceDate).ToHashSet();
        for (var date = FirstDate(schedule); date <= last; date = date.AddDays(1))
        {
            if (!days.Contains(date.DayOfWeek) || !include(date) || !dates.Add(date))
                continue;

            var row = new ConsumptionOccurrence
            {
                UsageSchedule = schedule,
                OccurrenceDate = date,
                ScheduledTime = schedule.LocalTime,
                PlannedQuantity = schedule.QuantityPerOccurrence,
                ConsumedQuantity = status == ConsumptionStatus.Consumed ? schedule.QuantityPerOccurrence : 0,
                Status = status
            };
            rows.Add(row);
            db.ConsumptionOccurrences.Add(row);
        }
    }

    private static bool HasElapsed(DateOnly date, TimeOnly? time, DateTimeOffset localNow)
    {
        var today = DateOnly.FromDateTime(localNow.DateTime);
        // An untimed occurrence is due at the end of its local day.
        return date < today || (date == today && time is { } scheduled &&
            scheduled <= TimeOnly.FromDateTime(localNow.DateTime));
    }
}
