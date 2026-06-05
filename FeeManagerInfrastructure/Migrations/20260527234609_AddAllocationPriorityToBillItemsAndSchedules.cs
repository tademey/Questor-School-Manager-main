using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAllocationPriorityToBillItemsAndSchedules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AllocationPriority",
                table: "BillSchedules",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AllocationPriority",
                table: "BillItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllocationPriority",
                table: "BillSchedules");

            migrationBuilder.DropColumn(
                name: "AllocationPriority",
                table: "BillItems");
        }
    }
}
