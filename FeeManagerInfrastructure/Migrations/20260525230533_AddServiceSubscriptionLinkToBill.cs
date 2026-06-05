using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceSubscriptionLinkToBill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ServiceSubscriptionId",
                table: "Bills",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bill_ServiceSubscriptionId",
                table: "Bills",
                column: "ServiceSubscriptionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bill_ServiceSubscriptionId",
                table: "Bills");

            migrationBuilder.DropColumn(
                name: "ServiceSubscriptionId",
                table: "Bills");
        }
    }
}
