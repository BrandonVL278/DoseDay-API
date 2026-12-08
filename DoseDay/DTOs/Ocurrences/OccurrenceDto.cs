using System.ComponentModel.DataAnnotations;
using DoseDay.Models;

namespace DoseDay.DTOs.Occurrences;

public class UpdateConsumptionOccurrenceDto
{
    [EnumDataType(typeof(ConsumptionStatus))]
    public ConsumptionStatus Status { get; set; }

    public decimal? ConsumedQuantity { get; set; }
}

public class ConsumptionOccurrenceResponseDto
{
    public int Id { get; set; }
    public int UsageScheduleId { get; set; }
    public DateOnly OccurrenceDate { get; set; }
    public TimeOnly? ScheduledTime { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal ConsumedQuantity { get; set; }
    public ConsumptionStatus Status { get; set; }
}