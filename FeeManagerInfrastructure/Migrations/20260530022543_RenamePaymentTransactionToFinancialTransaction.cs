using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenamePaymentTransactionToFinancialTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename table (preserves all existing data)
            migrationBuilder.RenameTable(
                name: "PaymentTransactions",
                newName: "FinancialTransactions");

            // Rename existing indexes
            migrationBuilder.RenameIndex(
                name: "IX_PaymentTransactions_AcademicTermId",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_AcademicTermId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentTransactions_GradeId",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_GradeId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentTransactions_Status",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_Status");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentTransactions_StudentNumber",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_StudentNumber");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentTransactions_StudentNumber_AcademicTermId",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_StudentNumber_AcademicTermId");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentTransactions_TransactionDate",
                table: "FinancialTransactions",
                newName: "IX_FinancialTransactions_TransactionDate");

            // Add TransactionType column — default 7 = PaymentReceived for all existing rows
            migrationBuilder.AddColumn<int>(
                name: "TransactionType",
                table: "FinancialTransactions",
                type: "integer",
                nullable: false,
                defaultValue: 7);

            // Make PaymentMode nullable (was NOT NULL, now nullable for non-payment transaction types)
            migrationBuilder.AlterColumn<int>(
                name: "PaymentMode",
                table: "FinancialTransactions",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            // Add TransactionType index
            migrationBuilder.CreateIndex(
                name: "IX_FinancialTransactions_TransactionType",
                table: "FinancialTransactions",
                column: "TransactionType");

            // Remove the defaultValue constraint so new rows must explicitly supply a TransactionType
            migrationBuilder.Sql(
                "ALTER TABLE \"FinancialTransactions\" ALTER COLUMN \"TransactionType\" DROP DEFAULT;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FinancialTransactions_TransactionType",
                table: "FinancialTransactions");

            migrationBuilder.DropColumn(
                name: "TransactionType",
                table: "FinancialTransactions");

            migrationBuilder.AlterColumn<int>(
                name: "PaymentMode",
                table: "FinancialTransactions",
                type: "integer",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_TransactionDate",
                table: "FinancialTransactions",
                newName: "IX_PaymentTransactions_TransactionDate");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_StudentNumber_AcademicTermId",
                table: "FinancialTransactions",
                newName: "IX_PaymentTransactions_StudentNumber_AcademicTermId");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_StudentNumber",
                table: "FinancialTransactions",
                newName: "IX_PaymentTransactions_StudentNumber");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_Status",
                table: "FinancialTransactions",
                newName: "IX_PaymentTransactions_Status");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_GradeId",
                table: "FinancialTransactions",
                newName: "IX_PaymentTransactions_GradeId");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialTransactions_AcademicTermId",
                table: "FinancialTransactions",
                newName: "IX_PaymentTransactions_AcademicTermId");

            migrationBuilder.RenameTable(
                name: "FinancialTransactions",
                newName: "PaymentTransactions");
        }
    }
}
