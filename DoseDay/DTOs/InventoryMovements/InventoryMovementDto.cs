using System.ComponentModel.DataAnnotations;
using DoseDay.Models;

namespace DoseDay.DTOs.InventoryMovements;

public class CreateInventoryMovementDto
{
    [EnumDataType(typeof(InventoryMovementType))]
    public InventoryMovementType Type { get; set; }

    public decimal QuantityChange { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    public DateTimeOffset? OccurredAt { get; set; }
}

public class InventoryMovementResponseDto
{
    public int Id { get; set; }
    public int TrackedItemId { get; set; }
    public InventoryMovementType Type { get; set; }
    public decimal QuantityChange { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}