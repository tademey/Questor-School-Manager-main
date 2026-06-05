using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixBillCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bills_BillPaymentLines_BillPaymentLineId",
                table: "Bills");

            migrationBuilder.AddForeignKey(
                name: "FK_Bills_BillPaymentLines_BillPaymentLineId",
                table: "Bills",
                column: "BillPaymentLineId",
                principalTable: "BillPaymentLines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bills_BillPaymentLines_BillPaymentLineId",
                table: "Bills");

            migrationBuilder.AddForeignKey(
                name: "FK_Bills_BillPaymentLines_BillPaymentLineId",
                table: "Bills",
                column: "BillPaymentLineId",
                principalTable: "BillPaymentLines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
