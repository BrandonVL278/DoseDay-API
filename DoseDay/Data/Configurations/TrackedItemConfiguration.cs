using DoseDay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoseDay.Data.Configurations
{
    public class TrackedItemConfiguration : IEntityTypeConfiguration<TrackedItem>
    {
        public void Configure(EntityTypeBuilder<TrackedItem> builder)
        {
            builder.HasKey(item => item.Id);

            builder.Property(item => item.Name)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(item => item.StartingQuantity)
                .HasPrecision(12, 3)
                .IsRequired();

            builder.Property(item => item.Unit)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(item => item.ColorHex)
                .HasMaxLength(7)
                .IsRequired();

            builder.Property(item => item.AlertThresholdPercent)
                .IsRequired();

            builder.Property(item => item.IsActive)
                .IsRequired();

            builder.HasOne(item => item.User)
                .WithMany(user => user.TrackedItems)
                .HasForeignKey(item => item.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
