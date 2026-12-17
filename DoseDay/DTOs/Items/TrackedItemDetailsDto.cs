namespace DoseDay.DTOs.Items;

public sealed record TrackedItemDetailsDto(
    int Id,
    string Name,
    decimal StartingQuantity,
    decimal AvailableQuantity,
    string Unit,
    string ColorHex,
    int AlertThresholdPercent,
    bool IsActive);
