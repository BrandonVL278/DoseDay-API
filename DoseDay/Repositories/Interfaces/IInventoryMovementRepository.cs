using DoseDay.Models;

namespace DoseDay.Repositories.Interfaces
{
    public interface IInventoryMovementRepository
    {
        Task<List<InventoryMovement>> GetByTrackedItemAsync(
            int trackedItemId,
            int userId);
        Task AddAsync(InventoryMovement movement);
    }
}
