using DoseDay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoseDay.Data.Configurations
{
    public class UsageScheduleConfiguration: IEntityTypeConfiguration<UsageSchedule>
    {
        public void Configure(EntityTypeBuilder<UsageSchedule> builder)
        {
            builder.HasKey(schedule => schedule.Id);

            builder.Property(schedule => schedule.QuantityPerOccurrence)
                .HasPrecision(12, 3)
                .IsRequired();

            builder.Property(schedule => schedule.StartsOn)
                .IsRequired();

            builder.Property(schedule => schedule.IsActive)
                .IsRequired();

            builder.HasOne(schedule => schedule.TrackedItem)
                .WithMany(item => item.UsageSchedules)
                .HasForeignKey(schedule => schedule.TrackedItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(schedule => schedule.TrackedItemId);
        }
    }
}
