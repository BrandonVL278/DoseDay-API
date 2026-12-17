using DoseDay.Repositories.Interfaces;
using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class OccurrenceMaintenanceService(IUsageScheduleRepository scheduleRepository)
    : IOccurrenceMaintenanceService
{
    public async Task RunAsync()
    {
        foreach (var itemId in await scheduleRepository.GetItemIdsForOccurrenceMaintenanceAsync())
            await scheduleRepository.ReconcileItemAsync(itemId);
    }
}
