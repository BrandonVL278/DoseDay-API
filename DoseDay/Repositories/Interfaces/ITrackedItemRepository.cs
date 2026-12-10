using DoseDay.Models;

namespace DoseDay.Repositories.Interfaces;

public interface ITrackedItemRepository
{
    Task<TrackedItem?> GetByIdAsync(int id, int userId);
    Task<List<TrackedItem>> GetAllByUserAsync(int userId);
    Task AddAsync(TrackedItem item);
    Task<bool> UpdateAsync(TrackedItem item, int userId);
}