using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeeManagerInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExaminationModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "LogoImageData",
                table: "Tenants",
                type: "bytea",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogoImageMimeType",
                table: "Tenants",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                collation: "default");

            migrationBuilder.AddColumn<byte[]>(
                name: "PrincipalSignatureImageData",
                table: "Tenants",
                type: "bytea",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrincipalSignatureImageMimeType",
                table: "Tenants",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                collation: "default");

            migrationBuilder.CreateTable(
                name: "AttendanceSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    GradeId = table.Column<Guid>(type: "uuid", nullable: false),
                    TermId = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecordedByStaffId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GradeScales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    LevelGroup = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeScales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GradeSubjectAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    GradeId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeSubjectAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentTermReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TermId = table.Column<Guid>(type: "uuid", nullable: false),
                    GradeId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, collation: "default"),
                    StudentNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, collation: "default"),
                    GradeName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "default"),
                    TermName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "default"),
                    AcademicYearName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, collation: "default"),
                    TotalAggregate = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    AverageScore = table.Column<decimal>(type: "numeric(6,2)", nullable: true),
                    OverallPosition = table.Column<int>(type: "integer", nullable: true),
                    ClassSize = table.Column<int>(type: "integer", nullable: false),
                    AttendanceDaysPresent = table.Column<int>(type: "integer", nullable: false),
                    AttendanceDaysTotal = table.Column<int>(type: "integer", nullable: false),
                    ConductRemark = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true, collation: "default"),
                    TeacherRemark = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true, collation: "default"),
                    HeadTeacherRemark = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true, collation: "default"),
                    PromotionStatus = table.Column<int>(type: "integer", nullable: true),
                    NextTermResumptionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsGenerated = table.Column<bool>(type: "boolean", nullable: false),
                    IsFinalized = table.Column<bool>(type: "boolean", nullable: false),
                    GeneratedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTermReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, collation: "default"),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, collation: "default"),
                    LevelGroup = table.Column<int>(type: "integer", nullable: false),
                    IsCore = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClassScoreMaxMark = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    ExamScoreMaxMark = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    HasComponents = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubjectTeacherAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    StaffId = table.Column<Guid>(type: "uuid", nullable: false),
                    GradeId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    TermId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectTeacherAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TermScoreSheets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    TermId = table.Column<Guid>(type: "uuid", nullable: false),
                    GradeId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SubmittedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LockedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TermScoreSheets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentAttendanceEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AttendanceSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAttendanceEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentAttendanceEntries_AttendanceSessions_AttendanceSessi~",
                        column: x => x.AttendanceSessionId,
                        principalTable: "AttendanceSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GradeScaleBands",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GradeScaleId = table.Column<Guid>(type: "uuid", nullable: false),
                    LowerBound = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    UpperBound = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    GradeLetter = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, collation: "default"),
                    Remarks = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "default"),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeScaleBands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeScaleBands_GradeScales_GradeScaleId",
                        column: x => x.GradeScaleId,
                        principalTable: "GradeScales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubjectReportLines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentTermReportId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, collation: "default"),
                    SubjectCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, collation: "default"),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    ClassScore = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    ExamScore = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    Total = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    GradeLetter = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, collation: "default"),
                    GradeRemarks = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, collation: "default"),
                    SubjectPosition = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectReportLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectReportLines_StudentTermReports_StudentTermReportId",
                        column: x => x.StudentTermReportId,
                        principalTable: "StudentTermReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubjectComponentDefs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "default"),
                    MaxMark = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectComponentDefs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectComponentDefs_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentSubjectScores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TermScoreSheetId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassScore = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    ExamScore = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    SubjectPosition = table.Column<int>(type: "integer", nullable: true),
                    GradeLetter = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, collation: "default")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSubjectScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentSubjectScores_TermScoreSheets_TermScoreSheetId",
                        column: x => x.TermScoreSheetId,
                        principalTable: "TermScoreSheets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassScoreComponentEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentSubjectScoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    ComponentDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RawScore = table.Column<decimal>(type: "numeric(8,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassScoreComponentEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassScoreComponentEntries_StudentSubjectScores_StudentSubj~",
                        column: x => x.StudentSubjectScoreId,
                        principalTable: "StudentSubjectScores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSession_Tenant_Grade_Date",
                table: "AttendanceSessions",
                columns: new[] { "TenantId", "GradeId", "SessionDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSession_Tenant_Grade_Term",
                table: "AttendanceSessions",
                columns: new[] { "TenantId", "GradeId", "TermId" });

            migrationBuilder.CreateIndex(
                name: "IX_ClassScoreComponentEntries_StudentSubjectScoreId",
                table: "ClassScoreComponentEntries",
                column: "StudentSubjectScoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassScoreComponentEntry_ComponentDef",
                table: "ClassScoreComponentEntries",
                column: "ComponentDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScaleBands_GradeScaleId",
                table: "GradeScaleBands",
                column: "GradeScaleId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScale_Tenant_LevelGroup",
                table: "GradeScales",
                columns: new[] { "TenantId", "LevelGroup" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GradeSubjectAssignment_Grade_Subject",
                table: "GradeSubjectAssignments",
                columns: new[] { "GradeId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendanceEntries_AttendanceSessionId",
                table: "StudentAttendanceEntries",
                column: "AttendanceSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendanceEntry_Student",
                table: "StudentAttendanceEntries",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubjectScore_Student",
                table: "StudentSubjectScores",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubjectScores_TermScoreSheetId",
                table: "StudentSubjectScores",
                column: "TermScoreSheetId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTermReport_Tenant_Grade_Term",
                table: "StudentTermReports",
                columns: new[] { "TenantId", "GradeId", "TermId" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentTermReport_Tenant_Student_Term",
                table: "StudentTermReports",
                columns: new[] { "TenantId", "StudentId", "TermId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubjectComponentDefs_SubjectId",
                table: "SubjectComponentDefs",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectReportLines_StudentTermReportId",
                table: "SubjectReportLines",
                column: "StudentTermReportId");

            migrationBuilder.CreateIndex(
                name: "IX_Subject_Tenant_LevelGroup_Code",
                table: "Subjects",
                columns: new[] { "TenantId", "LevelGroup", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubjectTeacherAssignment_Staff_Grade_Subject_Term",
                table: "SubjectTeacherAssignments",
                columns: new[] { "StaffId", "GradeId", "SubjectId", "TermId" });

            migrationBuilder.CreateIndex(
                name: "IX_TermScoreSheet_Tenant_Grade_Subject_Term",
                table: "TermScoreSheets",
                columns: new[] { "TenantId", "GradeId", "SubjectId", "TermId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassScoreComponentEntries");

            migrationBuilder.DropTable(
                name: "GradeScaleBands");

            migrationBuilder.DropTable(
                name: "GradeSubjectAssignments");

            migrationBuilder.DropTable(
                name: "StudentAttendanceEntries");

            migrationBuilder.DropTable(
                name: "SubjectComponentDefs");

            migrationBuilder.DropTable(
                name: "SubjectReportLines");

            migrationBuilder.DropTable(
                name: "SubjectTeacherAssignments");

            migrationBuilder.DropTable(
                name: "StudentSubjectScores");

            migrationBuilder.DropTable(
                name: "GradeScales");

            migrationBuilder.DropTable(
                name: "AttendanceSessions");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "StudentTermReports");

            migrationBuilder.DropTable(
                name: "TermScoreSheets");

            migrationBuilder.DropColumn(
                name: "LogoImageData",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "LogoImageMimeType",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "PrincipalSignatureImageData",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "PrincipalSignatureImageMimeType",
                table: "Tenants");
        }
    }
}
