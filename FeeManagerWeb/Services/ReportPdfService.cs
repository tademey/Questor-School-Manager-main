using FeeManagerApplication.Examinations;
using FeeManagerApplication.Examinations.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FeeManagerWeb.Services;

/// <summary>
/// QuestPDF-based report card generator.
/// Supports three layout variants by LevelGroup:
///   1 = PreschoolAndPrimary — simplified layout, no class/exam split
///   2 = JHS                — standard GES 3-column layout
///   3 = SHS                — same structure as JHS; future extension point
/// </summary>
public class ReportPdfService : IReportPdfService
{
    // Colour palette
    private static readonly string HeaderBlue = "#1a3c6e";
    private static readonly string SubHeaderBlue = "#2d5a9e";
    private static readonly string LightGrey = "#f5f5f5";
    private static readonly string MediumGrey = "#cccccc";
    private static readonly string DarkText = "#1a1a1a";

    public byte[] GenerateReportPdf(StudentTermReportDTO report, TenantBrandingDTO branding, int levelGroup)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(20, Unit.Point);
                page.MarginVertical(18, Unit.Point);
                page.DefaultTextStyle(ts => ts.FontSize(9).FontColor(DarkText));

                page.Content().Column(col =>
                {
                    col.Spacing(6);

                    // ── HEADER ──
                    RenderHeader(col, report, branding);

                    // ── STUDENT INFO BAR ──
                    RenderStudentInfoBar(col, report);

                    // ── SUBJECT SCORES TABLE ──
                    if (levelGroup == 1)
                        RenderPrimaryScoreTable(col, report);
                    else
                        RenderJhsShsScoreTable(col, report);

                    // ── AGGREGATE SUMMARY ──
                    RenderAggregateSummary(col, report);

                    // ── ATTENDANCE ──
                    RenderAttendance(col, report);

                    // ── REMARKS ──
                    RenderRemarks(col, report);

                    // ── PROMOTION & FOOTER ──
                    RenderFooter(col, report, branding);
                });
            });
        });

        return doc.GeneratePdf();
    }

    // ─────────────────────────────────────────────────────────────
    // HEADER
    // ─────────────────────────────────────────────────────────────
    private static void RenderHeader(ColumnDescriptor col, StudentTermReportDTO report, TenantBrandingDTO branding)
    {
        col.Item().Row(row =>
        {
            // Logo
            if (branding.LogoImageData is { Length: > 0 })
            {
                row.ConstantItem(70).Image(branding.LogoImageData, ImageScaling.FitArea);
            }

            // School name & info
            row.RelativeItem().Column(inner =>
            {
                inner.Item()
                    .AlignCenter()
                    .Text(branding.SchoolName.ToUpperInvariant())
                    .FontSize(16).Bold().FontColor(HeaderBlue);

                if (!string.IsNullOrWhiteSpace(branding.Motto))
                    inner.Item().AlignCenter().Text($"\"{branding.Motto}\"").Italic().FontSize(9).FontColor(SubHeaderBlue);

                if (!string.IsNullOrWhiteSpace(branding.Address))
                    inner.Item().AlignCenter().Text(branding.Address).FontSize(8);

                inner.Item().AlignCenter().Text("STUDENT TERMINAL REPORT").Bold().FontSize(11).FontColor(HeaderBlue);
                inner.Item().AlignCenter()
                    .Text($"{report.AcademicYearName}  |  {report.TermName}")
                    .FontSize(9).FontColor(SubHeaderBlue);
            });

            // Right spacer (mirror of logo)
            if (branding.LogoImageData is { Length: > 0 })
                row.ConstantItem(70).AlignRight().AlignMiddle().Text("").FontSize(8);
        });

        // Horizontal rule
        col.Item().LineHorizontal(1.5f).LineColor(HeaderBlue);
    }

    // ─────────────────────────────────────────────────────────────
    // STUDENT INFO BAR
    // ─────────────────────────────────────────────────────────────
    private static void RenderStudentInfoBar(ColumnDescriptor col, StudentTermReportDTO report)
    {
        col.Item().Background(LightGrey).Padding(6).Row(row =>
        {
            LabelValue(row, "Name", report.StudentName, 3);
            LabelValue(row, "Student No.", report.StudentNumber, 2);
            LabelValue(row, "Class", report.GradeName, 2);
            LabelValue(row, "Term", report.TermName, 2);
            LabelValue(row, "Position", report.OverallPosition.HasValue
                ? $"{report.OverallPosition} of {report.ClassSize}" : "—", 2);
        });
    }

    // ─────────────────────────────────────────────────────────────
    // PRIMARY SCORE TABLE (no class/exam split — single total column)
    // ─────────────────────────────────────────────────────────────
    private static void RenderPrimaryScoreTable(ColumnDescriptor col, StudentTermReportDTO report)
    {
        col.Item().Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.ConstantColumn(20);   // #
                c.RelativeColumn(4);    // Subject
                c.RelativeColumn(1.5f); // Total
                c.RelativeColumn(1);    // Grade
                c.RelativeColumn(1);    // Remarks
            });

            // Header
            TableHeader(table, "#", "Subject", "Total", "Grade", "Remarks");

            // Rows
            int i = 1;
            foreach (var line in report.SubjectLines.OrderBy(l => l.SortOrder))
            {
                var bg = i % 2 == 0 ? LightGrey : "#ffffff";
                table.Cell().Background(bg).PaddingHorizontal(4).PaddingVertical(3)
                    .Text(i.ToString()).FontSize(8).AlignRight();
                table.Cell().Background(bg).PaddingHorizontal(4).PaddingVertical(3)
                    .Text(line.SubjectName).FontSize(9);
                table.Cell().Background(bg).PaddingHorizontal(4).PaddingVertical(3).AlignCenter()
                    .Text(line.Total?.ToString("0.0") ?? "—").FontSize(9);
                table.Cell().Background(bg).PaddingHorizontal(4).PaddingVertical(3).AlignCenter()
                    .Text(line.GradeLetter ?? "—").Bold().FontSize(9);
                table.Cell().Background(bg).PaddingHorizontal(4).PaddingVertical(3)
                    .Text(line.GradeRemarks ?? "").FontSize(8).Italic();
                i++;
            }
        });
    }

    // ─────────────────────────────────────────────────────────────
    // JHS / SHS SCORE TABLE (class score + exam score + total)
    // ─────────────────────────────────────────────────────────────
    private static void RenderJhsShsScoreTable(ColumnDescriptor col, StudentTermReportDTO report)
    {
        col.Item().Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.ConstantColumn(20);   // #
                c.RelativeColumn(4);    // Subject
                c.RelativeColumn(1.5f); // Class (30)
                c.RelativeColumn(1.5f); // Exam (70)
                c.RelativeColumn(1.5f); // Total
                c.RelativeColumn(1);    // Grade
                c.RelativeColumn(1.5f); // Remarks
                c.RelativeColumn(1);    // Position
            });

            TableHeader(table, "#", "Subject", "Class (30)", "Exam (70)", "Total", "Grade", "Remarks", "Pos.");

            int i = 1;
            foreach (var line in report.SubjectLines.OrderBy(l => l.SortOrder))
            {
                var bg = i % 2 == 0 ? LightGrey : "#ffffff";
                table.Cell().Background(bg).Padding(3).Text(i.ToString()).FontSize(8).AlignRight();
                table.Cell().Background(bg).Padding(3).Text(line.SubjectName).FontSize(9);
                table.Cell().Background(bg).Padding(3).AlignCenter()
                    .Text(line.ClassScore?.ToString("0.0") ?? "—").FontSize(9);
                table.Cell().Background(bg).Padding(3).AlignCenter()
                    .Text(line.ExamScore?.ToString("0.0") ?? "—").FontSize(9);
                table.Cell().Background(bg).Padding(3).AlignCenter()
                    .Text(line.Total?.ToString("0.0") ?? "—").Bold().FontSize(9);
                table.Cell().Background(bg).Padding(3).AlignCenter()
                    .Text(line.GradeLetter ?? "—").Bold().FontSize(9);
                table.Cell().Background(bg).Padding(3)
                    .Text(line.GradeRemarks ?? "").FontSize(8).Italic();
                table.Cell().Background(bg).Padding(3).AlignCenter()
                    .Text(line.SubjectPosition.HasValue ? line.SubjectPosition.Value.ToString() : "—")
                    .FontSize(8);
                i++;
            }
        });
    }

    // ─────────────────────────────────────────────────────────────
    // AGGREGATE SUMMARY
    // ─────────────────────────────────────────────────────────────
    private static void RenderAggregateSummary(ColumnDescriptor col, StudentTermReportDTO report)
    {
        col.Item().Background(SubHeaderBlue).Padding(5).Row(row =>
        {
            WhiteLabel(row, "Total Aggregate", report.TotalAggregate.ToString("0.00"), 2);
            WhiteLabel(row, "Average", report.AverageScore.HasValue ? report.AverageScore.Value.ToString("0.00") : "—", 2);
            WhiteLabel(row, "Overall Position", report.OverallPosition.HasValue
                ? $"{report.OverallPosition} / {report.ClassSize}" : "—", 2);
            WhiteLabel(row, "Class Size", report.ClassSize.ToString(), 1);
        });
    }

    // ─────────────────────────────────────────────────────────────
    // ATTENDANCE
    // ─────────────────────────────────────────────────────────────
    private static void RenderAttendance(ColumnDescriptor col, StudentTermReportDTO report)
    {
        decimal pct = report.AttendanceDaysTotal > 0
            ? Math.Round((decimal)report.AttendanceDaysPresent / report.AttendanceDaysTotal * 100, 1)
            : 0;

        col.Item().Row(row =>
        {
            row.RelativeItem().BorderBottom(0.5f).BorderColor(MediumGrey).PaddingBottom(3).Column(inner =>
            {
                inner.Item().Text("ATTENDANCE").Bold().FontSize(9).FontColor(HeaderBlue);
                inner.Item().Row(r =>
                {
                    LabelValue(r, "Days Present", report.AttendanceDaysPresent.ToString(), 1);
                    LabelValue(r, "Total Days", report.AttendanceDaysTotal.ToString(), 1);
                    LabelValue(r, "Attendance %", $"{pct}%", 1);
                });
            });
        });
    }

    // ─────────────────────────────────────────────────────────────
    // REMARKS
    // ─────────────────────────────────────────────────────────────
    private static void RenderRemarks(ColumnDescriptor col, StudentTermReportDTO report)
    {
        col.Item().Column(inner =>
        {
            inner.Item().Text("REMARKS").Bold().FontSize(9).FontColor(HeaderBlue);
            inner.Spacing(4);

            RemarkBox(inner, "Conduct / Behaviour", report.ConductRemark);
            RemarkBox(inner, "Class Teacher's Remark", report.TeacherRemark);
            RemarkBox(inner, "Head Teacher's Remark", report.HeadTeacherRemark);
        });
    }

    // ─────────────────────────────────────────────────────────────
    // FOOTER — promotion, signatures, resumption
    // ─────────────────────────────────────────────────────────────
    private static void RenderFooter(ColumnDescriptor col, StudentTermReportDTO report, TenantBrandingDTO branding)
    {
        col.Item().LineHorizontal(0.5f).LineColor(MediumGrey);

        col.Item().Row(row =>
        {
            // Promotion status
            row.RelativeItem().Column(inner =>
            {
                var promotionText = report.PromotionStatus switch
                {
                    1 => "PROMOTED",
                    2 => "RETAINED",
                    _ => "PENDING"
                };
                var promotionColour = report.PromotionStatus == 1 ? "#1a7a3c" : report.PromotionStatus == 2 ? "#c0392b" : "#888888";

                inner.Item().Text("PROMOTION STATUS").Bold().FontSize(8).FontColor(HeaderBlue);
                inner.Item().Text(promotionText).Bold().FontSize(12).FontColor(promotionColour);

                if (report.NextTermResumptionDate.HasValue)
                {
                    inner.Item().PaddingTop(4)
                        .Text($"Next Term Resumes: {report.NextTermResumptionDate.Value:dd MMMM yyyy}")
                        .FontSize(8);
                }
            });

            // Head teacher signature
            row.RelativeItem().Column(inner =>
            {
                inner.Item().Text("Head Teacher's Signature").FontSize(8).AlignCenter();
                inner.Item().PaddingTop(4);
                if (branding.PrincipalSignatureImageData is { Length: > 0 })
                {
                    inner.Item().Height(40).AlignCenter().Image(branding.PrincipalSignatureImageData, ImageScaling.FitArea);
                }
                else
                {
                    inner.Item().Height(40).BorderBottom(1).BorderColor(MediumGrey);
                }
                inner.Item().PaddingTop(2).Text(branding.PrincipalName ?? string.Empty).Bold().FontSize(8).AlignCenter();
            });

            // Date & stamp area
            row.RelativeItem().Column(inner =>
            {
                inner.Item().Text("Date Issued").FontSize(8).AlignCenter();
                inner.Item().PaddingTop(4).Text(
                    report.GeneratedDate.HasValue
                        ? report.GeneratedDate.Value.ToString("dd/MM/yyyy")
                        : DateTime.UtcNow.ToString("dd/MM/yyyy")
                ).Bold().FontSize(9).AlignCenter();
            });
        });
    }

    // ─────────────────────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────────────────────
    private static void LabelValue(RowDescriptor row, string label, string value, float width)
    {
        row.RelativeItem(width).Column(c =>
        {
            c.Item().Text(label).FontSize(7).FontColor("#666666");
            c.Item().Text(value).FontSize(9).Bold();
        });
    }

    private static void WhiteLabel(RowDescriptor row, string label, string value, float width)
    {
        row.RelativeItem(width).Column(c =>
        {
            c.Item().Text(label).FontSize(7).FontColor(Colors.White);
            c.Item().Text(value).FontSize(10).Bold().FontColor(Colors.White);
        });
    }

    private static void RemarkBox(ColumnDescriptor col, string label, string? text)
    {
        col.Item().Row(row =>
        {
            row.ConstantItem(110).Text(label + ":").Bold().FontSize(8);
            row.RelativeItem()
                .Border(0.5f).BorderColor(MediumGrey).Padding(4)
                .Text(string.IsNullOrWhiteSpace(text) ? "—" : text)
                .FontSize(9);
        });
    }

    private static void TableHeader(TableDescriptor table, params string[] headers)
    {
        foreach (var h in headers)
        {
            table.Cell().Background(HeaderBlue).Padding(4)
                .Text(h).Bold().FontSize(8).FontColor(Colors.White).AlignCenter();
        }
    }
}
