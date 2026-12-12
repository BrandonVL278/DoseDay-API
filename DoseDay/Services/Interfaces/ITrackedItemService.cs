using DoseDay.Models;

namespace DoseDay.Services.Interfaces;

public interface ITrackedItemService
{
    Task<TrackedItem?> GetByIdAsync(int id, int userId);
    Task<List<TrackedItem>> GetAllByUserAsync(int userId);
    Task<TrackedItem> CreateAsync(TrackedItem item, int userId);
    Task<bool> UpdateAsync(TrackedItem item, int userId);
}