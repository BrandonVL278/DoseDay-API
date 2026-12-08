using DoseDay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoseDay.Data.Configurations
{
    public class ConsumptionOccurrenceConfiguration: IEntityTypeConfiguration<ConsumptionOccurrence>
    {
        public void Configure(EntityTypeBuilder<ConsumptionOccurrence> builder)
        {
            builder.HasKey(occurrence => occurrence.Id);

            builder.Property(occurrence => occurrence.PlannedQuantity)
                .HasPrecision(12, 3)
                .IsRequired();

            builder.Property(occurrence => occurrence.ConsumedQuantity)
                .HasPrecision(12, 3)
                .IsRequired();

            builder.Property(occurrence => occurrence.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(occurrence => occurrence.CreatedAt)
                .IsRequired();

            builder.HasOne(occurrence => occurrence.UsageSchedule)
                .WithMany(schedule => schedule.Occurrences)
                .HasForeignKey(occurrence => occurrence.UsageScheduleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Una ocurrencia por horario y fecha.
            builder.HasIndex(occurrence => new
            {
                occurrence.UsageScheduleId,
                occurrence.OccurrenceDate
            }).IsUnique();
        }
    }
}
