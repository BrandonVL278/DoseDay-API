using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class UsageScheduleService : IUsageScheduleService
{
    private readonly IUsageScheduleRepository _scheduleRepository;
    private readonly ITrackedItemRepository _itemRepository;

    public UsageScheduleService(
        IUsageScheduleRepository scheduleRepository,
        ITrackedItemRepository itemRepository)
    {
        _scheduleRepository = scheduleRepository;
        _itemRepository = itemRepository;
    }

    public Task<List<UsageSchedule>> GetByTrackedItemAsync(
        int trackedItemId,
        int userId)
    {
        return _scheduleRepository.GetByTrackedItemAsync(trackedItemId, userId);
    }

    public async Task<UsageSchedule> CreateAsync(
        UsageSchedule schedule,
        int userId)
    {
        var item = await _itemRepository.GetByIdAsync(schedule.TrackedItemId, userId);

        if (item is null)
            throw new ArgumentException("El artículo no existe.");

        if (schedule.QuantityPerOccurrence <= 0)
            throw new ArgumentException("La cantidad por consumo debe ser mayor que cero.");

        if (schedule.EndsOn.HasValue && schedule.EndsOn < schedule.StartsOn)
            throw new ArgumentException("La fecha final no puede ser anterior a la fecha inicial.");

        if (schedule.Days is null || schedule.Days.Count == 0 || schedule.Days.Any(day => !Enum.IsDefined(day.Day)))
            throw new ArgumentException("Selecciona al menos un día de consumo.");

        schedule.IsActive = true;

        if (!await _scheduleRepository.AddAsync(schedule, userId))
            throw new ArgumentException("El artículo no está activo o no existe.");
        return schedule;
    }

    public async Task<bool> UpdateAsync(UsageSchedule schedule, int userId)
    {
        if (schedule.QuantityPerOccurrence <= 0)
            throw new ArgumentException("La cantidad por consumo debe ser mayor que cero.");

        if (schedule.EndsOn.HasValue && schedule.EndsOn < schedule.StartsOn)
            throw new ArgumentException("La fecha final no puede ser anterior a la fecha inicial.");

        if (schedule.Days is null || schedule.Days.Count == 0 || schedule.Days.Any(day => !Enum.IsDefined(day.Day)))
            throw new ArgumentException("Selecciona al menos un día de consumo.");

        return await _scheduleRepository.UpdateAsync(schedule, userId);
    }
}