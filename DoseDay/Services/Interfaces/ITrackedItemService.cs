using DoseDay.Models;
using DoseDay.DTOs.Items;

namespace DoseDay.Services.Interfaces;

public interface ITrackedItemService
{
    Task<TrackedItem?> GetByIdAsync(int id, int userId);
    Task<TrackedItemDetailsDto?> GetDetailsAsync(int id, int userId);
    Task<List<TrackedItemDetailsDto>> GetAllByUserAsync(int userId);
    Task<TrackedItem> CreateAsync(TrackedItem item, int userId);
    Task<bool> UpdateAsync(TrackedItem item, int userId);
}