using DoseDay.Models;
using DoseDay.Repositories.Interfaces;
using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class ConsumptionOccurrenceService : IConsumptionOccurrenceService
{
    private readonly IConsumptionOccurrenceRepository _repository;

    public ConsumptionOccurrenceService(
        IConsumptionOccurrenceRepository repository)
    {
        _repository = repository;
    }

    public Task<List<ConsumptionOccurrence>> GetByDateRangeAsync(
        int trackedItemId,
        int userId,
        DateOnly startDate,
        DateOnly endDate)
    {
        if (endDate < startDate)
            throw new ArgumentException("La fecha final no puede ser anterior a la inicial.");

        return _repository.GetByDateRangeAsync(
            trackedItemId,
            userId,
            startDate,
            endDate);
    }

    public async Task<bool> UpdateAsync(
        ConsumptionOccurrence occurrence,
        int userId)
    {
        if (occurrence.ConsumedQuantity < 0)
            throw new ArgumentException("La cantidad consumida no puede ser negativa.");

        if (occurrence.ConsumedQuantity > occurrence.PlannedQuantity)
            throw new ArgumentException("La cantidad consumida no puede superar la cantidad planeada.");

        if (occurrence.Status == ConsumptionStatus.Skipped &&
            occurrence.ConsumedQuantity != 0)
        {
            throw new ArgumentException("Un consumo omitido debe tener cantidad consumida igual a cero.");
        }

        if (occurrence.Status == ConsumptionStatus.Consumed &&
            occurrence.ConsumedQuantity != occurrence.PlannedQuantity)
        {
            throw new ArgumentException("Para marcarlo como consumido, registra la cantidad planeada.");
        }

        return await _repository.UpdateAsync(occurrence, userId);
    }

    public Task<ConsumptionOccurrence?> GetByIdAsync(int id, int userId)
    {
        return _repository.GetByIdAsync(id, userId);
    }
}