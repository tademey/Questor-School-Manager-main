using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    StaffNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Sex = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, collation: "default"),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true, collation: "default"),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "default"),
                    NationalIdNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, collation: "default"),
                    StreetAddress = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, collation: "default"),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "default"),
                    State = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "default"),
                    PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, collation: "default"),
                    StaffType = table.Column<int>(type: "integer", nullable: false),
                    StaffCategory = table.Column<int>(type: "integer", nullable: true),
                    Department = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "default"),
                    EmploymentType = table.Column<int>(type: "integer", nullable: false),
                    DateOfEmployment = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Qualification = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, collation: "default"),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    InactiveReason = table.Column<int>(type: "integer", nullable: true),
                    InactiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InactiveNotes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, collation: "default"),
                    UserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Staff_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "StaffGradeAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StaffId = table.Column<Guid>(type: "uuid", nullable: false),
                    GradeId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsClassTeacher = table.Column<bool>(type: "boolean", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffGradeAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffGradeAssignments_Staff_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Staff_UserId",
                table: "Staff",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffGradeAssignment_Grade_ClassTeacher",
                table: "StaffGradeAssignments",
                columns: new[] { "GradeId", "IsClassTeacher" });

            migrationBuilder.CreateIndex(
                name: "IX_StaffGradeAssignment_Staff_Grade",
                table: "StaffGradeAssignments",
                columns: new[] { "StaffId", "GradeId" },
                unique: true);

            // Per-tenant unique index on StaffNumber (owned entity — added via raw SQL)
            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX \"IX_Staff_TenantId_StaffNumber\" ON \"Staff\" (\"TenantId\", \"StaffNumber\");");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Staff_TenantId_StaffNumber\";");

            migrationBuilder.DropTable(
                name: "StaffGradeAssignments");

            migrationBuilder.DropTable(
                name: "Staff");
        }
    }
}
