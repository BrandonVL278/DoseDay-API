using System.ComponentModel.DataAnnotations;

namespace DoseDay.DTOs.Items;

public class CreateTrackedItemDto
{
    [Required, StringLength(120, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.001", "999999999.999")]
    public decimal StartingQuantity { get; set; }

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string ColorHex { get; set; } = "#3B82F6";

    [Range(1, 100)]
    public int AlertThresholdPercent { get; set; } = 20;
}

public class UpdateTrackedItemDto
{
    [Required, StringLength(120, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string ColorHex { get; set; } = "#3B82F6";

    [Range(1, 100)]
    public int AlertThresholdPercent { get; set; } = 20;

    public bool IsActive { get; set; } = true;
}

public class TrackedItemResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal StartingQuantity { get; set; }
    public decimal CurrentQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public int AlertThresholdPercent { get; set; }
    public bool IsActive { get; set; }
    public DateOnly? EstimatedEndDate { get; set; }
}