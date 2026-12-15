using DoseDay.Repositories.Interfaces;
using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class OccurrenceMaintenanceService : IOccurrenceMaintenanceService
{
    private readonly IUsageScheduleRepository _scheduleRepository;
    private readonly IConsumptionOccurrenceRepository _occurrenceRepository;

    public OccurrenceMaintenanceService(
        IUsageScheduleRepository scheduleRepository,
        IConsumptionOccurrenceRepository occurrenceRepository)
    {
        _scheduleRepository = scheduleRepository;
        _occurrenceRepository = occurrenceRepository;
    }

    public async Task RunAsync()
    {
        var schedules =
            await _scheduleRepository.GetAllForOccurrenceMaintenanceAsync();

        foreach (var userSchedules in schedules.GroupBy(
                     schedule => schedule.TrackedItem.UserId))
        {
            var userId = userSchedules.Key;
            var firstSchedule = userSchedules.First();

            var timeZone = ResolveTimeZone(
                firstSchedule.TrackedItem.User.TimeZoneId);

            var localNow = TimeZoneInfo.ConvertTime(
                DateTimeOffset.UtcNow,
                timeZone);

            var today = DateOnly.FromDateTime(localNow.DateTime);
            var horizon = today.AddDays(30);

            var missingOccurrences = new List<DoseDay.Models.ConsumptionOccurrence>();

            foreach (var schedule in userSchedules)
            {
                // No creamos ocurrencias futuras para horarios o productos inactivos.
                if (!schedule.IsActive || !schedule.TrackedItem.IsActive)
                    continue;

                var firstDate = schedule.StartsOn;

                var lastDate =
                    schedule.EndsOn.HasValue && schedule.EndsOn.Value < horizon
                        ? schedule.EndsOn.Value
                        : horizon;

                if (lastDate < firstDate)
                    continue;

                var existing = await _occurrenceRepository
                    .GetByScheduleAndDateRangeAsync(
                        schedule.Id,
                        userId,
                        firstDate,
                        lastDate);

                var existingDates = existing
                    .Select(occurrence => occurrence.OccurrenceDate)
                    .ToHashSet();

                var scheduledDays = schedule.Days
                    .Select(day => day.Day)
                    .ToHashSet();

                for (var date = firstDate; date <= lastDate; date = date.AddDays(1))
                {
                    if (!scheduledDays.Contains(date.DayOfWeek))
                        continue;

                    if (!existingDates.Add(date))
                        continue;

                    missingOccurrences.Add(
                        new DoseDay.Models.ConsumptionOccurrence
                        {
                            UsageScheduleId = schedule.Id,
                            OccurrenceDate = date,
                            ScheduledTime = schedule.LocalTime,
                            PlannedQuantity = schedule.QuantityPerOccurrence,
                            ConsumedQuantity = 0,
                            Status = DoseDay.Models.ConsumptionStatus.Pending,
                            CreatedAt = DateTimeOffset.UtcNow
                        });
                }
            }

            await _occurrenceRepository.AddRangeAsync(missingOccurrences);

            // Se cierra el día local anterior: lo que quedó pendiente
            // se considera consumido por la cantidad planeada.
            await _occurrenceRepository.AutoConsumePendingBeforeDateAsync(
                userId,
                today);
        }
    }

    private static TimeZoneInfo ResolveTimeZone(string? timeZoneId)
    {
        var id = string.IsNullOrWhiteSpace(timeZoneId)
            ? "America/Mexico_City"
            : timeZoneId;

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Utc;
        }
    }
}