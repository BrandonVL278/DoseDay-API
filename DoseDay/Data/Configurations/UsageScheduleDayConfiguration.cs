using DoseDay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoseDay.Data.Configurations
{
    public class UsageScheduleDayConfiguration: IEntityTypeConfiguration<UsageScheduleDay>
    {
        public void Configure(EntityTypeBuilder<UsageScheduleDay> builder)
        {
            builder.HasKey(day => new
            {
                day.UsageScheduleId,
                day.Day
            });

            builder.Property(day => day.Day)
                .HasConversion<int>();

            builder.HasOne(day => day.UsageSchedule)
                .WithMany(schedule => schedule.Days)
                .HasForeignKey(day => day.UsageScheduleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
