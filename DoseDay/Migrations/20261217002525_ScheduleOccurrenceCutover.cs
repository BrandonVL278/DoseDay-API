using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoseDay.Migrations
{
    /// <inheritdoc />
    public partial class ScheduleOccurrenceCutover : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "GenerateFrom",
                table: "UsageSchedules",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GenerateFrom",
                table: "UsageSchedules");
        }
    }
}
