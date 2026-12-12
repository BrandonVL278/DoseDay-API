using DoseDay.Models;

namespace DoseDay.Services.Interfaces;

public interface IUsageScheduleService
{
    Task<List<UsageSchedule>> GetByTrackedItemAsync(int trackedItemId, int userId);
    Task<UsageSchedule> CreateAsync(UsageSchedule schedule, int userId);
    Task<bool> UpdateAsync(UsageSchedule schedule, int userId);
}