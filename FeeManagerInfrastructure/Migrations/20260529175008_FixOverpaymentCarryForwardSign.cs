using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixOverpaymentCarryForwardSign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix: overpayment carry-forward amounts were stored as positive values (wrong).
            // They must be negative so that the BillPaymentLine.Balance formula correctly
            // subtracts an overpayment credit from the next term's balance.
            // Type = 1 corresponds to CarryForwardType.Overpayment.
            migrationBuilder.Sql(
                @"UPDATE ""BalanceCarryForwards"" SET ""Amount"" = -""Amount"" WHERE ""Type"" = 1 AND ""Amount"" > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverse: restore overpayment amounts to positive (previous incorrect behaviour).
            migrationBuilder.Sql(
                @"UPDATE ""BalanceCarryForwards"" SET ""Amount"" = -""Amount"" WHERE ""Type"" = 1 AND ""Amount"" < 0");
        }
    }
}
