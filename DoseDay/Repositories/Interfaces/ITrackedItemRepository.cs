using DoseDay.Models;
using DoseDay.DTOs.Items;

namespace DoseDay.Repositories.Interfaces;

public interface ITrackedItemRepository
{
    Task<TrackedItem?> GetByIdAsync(int id, int userId);
    Task<TrackedItemDetailsDto?> GetDetailsAsync(int id, int userId);
    Task<List<TrackedItemDetailsDto>> GetAllByUserAsync(int userId);
    Task AddAsync(TrackedItem item);
    Task<bool> UpdateAsync(TrackedItem item, int userId);
}