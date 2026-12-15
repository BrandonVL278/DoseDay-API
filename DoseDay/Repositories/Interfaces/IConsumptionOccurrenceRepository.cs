using DoseDay.Models;

namespace DoseDay.Repositories.Interfaces
{
    public interface IConsumptionOccurrenceRepository
    {
        Task<ConsumptionOccurrence?> GetByIdAsync(int id, int userId);
        Task<List<ConsumptionOccurrence>> GetByDateRangeAsync(
            int trackedItemId,
            int userId,
            DateOnly startDate,
            DateOnly endDate);

        Task AddAsync(ConsumptionOccurrence occurrence);
        Task<bool> UpdateAsync(ConsumptionOccurrence occurrence, int userId);

        Task<List<ConsumptionOccurrence>> GetByScheduleAndDateRangeAsync(
            int scheduleId,
            int userId,
            DateOnly startDate,
            DateOnly endDate);

        Task AddRangeAsync(List<ConsumptionOccurrence> occurrences);

        Task<int> AutoConsumePendingBeforeDateAsync(
            int userId,
            DateOnly beforeDate);
    }
}
