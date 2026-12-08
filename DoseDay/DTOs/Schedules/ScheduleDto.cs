using System.ComponentModel.DataAnnotations;

namespace DoseDay.DTOs.Schedules;

public class CreateUsageScheduleDto
{
    [Range(typeof(decimal), "0.001", "999999999.999")]
    public decimal QuantityPerOccurrence { get; set; }

    public DateOnly StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public TimeOnly? LocalTime { get; set; }

    [MinLength(1)]
    public List<DayOfWeek> Days { get; set; } = [];
}

public class UpdateUsageScheduleDto : CreateUsageScheduleDto
{
    public bool IsActive { get; set; } = true;
}

public class UsageScheduleResponseDto
{
    public int Id { get; set; }
    public int TrackedItemId { get; set; }
    public decimal QuantityPerOccurrence { get; set; }
    public DateOnly StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public TimeOnly? LocalTime { get; set; }
    public bool IsActive { get; set; }
    public List<DayOfWeek> Days { get; set; } = [];
}