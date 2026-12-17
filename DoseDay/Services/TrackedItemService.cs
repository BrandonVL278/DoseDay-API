using DoseDay.Models;
using DoseDay.DTOs.Items;
using DoseDay.Repositories.Interfaces;
using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class TrackedItemService : ITrackedItemService
{
    private readonly ITrackedItemRepository _repository;

    public TrackedItemService(ITrackedItemRepository repository)
    {
        _repository = repository;
    }

    public Task<TrackedItem?> GetByIdAsync(int id, int userId)
    {
        return _repository.GetByIdAsync(id, userId);
    }

    public Task<TrackedItemDetailsDto?> GetDetailsAsync(int id, int userId) =>
        _repository.GetDetailsAsync(id, userId);

    public Task<List<TrackedItemDetailsDto>> GetAllByUserAsync(int userId)
    {
        return _repository.GetAllByUserAsync(userId);
    }

    public async Task<TrackedItem> CreateAsync(TrackedItem item, int userId)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(item.Unit))
            throw new ArgumentException("La unidad es obligatoria.");

        if (item.StartingQuantity <= 0)
            throw new ArgumentException("La cantidad inicial debe ser mayor que cero.");

        if (item.AlertThresholdPercent is < 1 or > 100)
            throw new ArgumentException("El porcentaje de alerta debe estar entre 1 y 100.");

        item.UserId = userId;
        item.Name = item.Name.Trim();
        item.Unit = item.Unit.Trim();

        await _repository.AddAsync(item);
        return item;
    }

    public Task<bool> UpdateAsync(TrackedItem item, int userId)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(item.Unit))
            throw new ArgumentException("La unidad es obligatoria.");

        if (item.AlertThresholdPercent is < 1 or > 100)
            throw new ArgumentException("El porcentaje de alerta debe estar entre 1 y 100.");

        item.Name = item.Name.Trim();
        item.Unit = item.Unit.Trim();

        return _repository.UpdateAsync(item, userId);
    }
}