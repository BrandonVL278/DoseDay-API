using DoseDay.Models;

namespace DoseDay.Repositories.Interfaces
{
    public interface IUsageScheduleRepository
    {
        Task<UsageSchedule?> GetByIdAsync(int id, int userId);
        Task<List<UsageSchedule>> GetByTrackedItemAsync(int trackedItemId, int userId);
        Task AddAsync(UsageSchedule schedule);
        Task<bool> UpdateAsync(UsageSchedule schedule, int userId);
        Task<List<UsageSchedule>> GetAllForOccurrenceMaintenanceAsync();
    }
}
