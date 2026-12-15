using DoseDay.Models;

namespace DoseDay.Services.Interfaces;

public interface IConsumptionOccurrenceService
{
    Task<List<ConsumptionOccurrence>> GetByDateRangeAsync(
        int trackedItemId,
        int userId,
        DateOnly startDate,
        DateOnly endDate);

    Task<bool> UpdateAsync(ConsumptionOccurrence occurrence, int userId);
    Task<ConsumptionOccurrence?> GetByIdAsync(int id, int userId);
}