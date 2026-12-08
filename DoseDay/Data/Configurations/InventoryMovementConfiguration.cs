using DoseDay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoseDay.Data.Configurations
{
    public class InventoryMovementConfiguration: IEntityTypeConfiguration<InventoryMovement>
    {
        public void Configure(EntityTypeBuilder<InventoryMovement> builder)
        {
            builder.HasKey(movement => movement.Id);

            builder.Property(movement => movement.Type)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(movement => movement.QuantityChange)
                .HasPrecision(12, 3)
                .IsRequired();

            builder.Property(movement => movement.Note)
                .HasMaxLength(500);

            builder.Property(movement => movement.OccurredAt)
                .IsRequired();

            builder.HasOne(movement => movement.TrackedItem)
                .WithMany(item => item.InventoryMovements)
                .HasForeignKey(movement => movement.TrackedItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(movement => new
            {
                movement.TrackedItemId,
                movement.OccurredAt
            });
        }
    }
}
