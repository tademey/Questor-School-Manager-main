using FeeManagerApplication.Examinations.DTOs;

namespace FeeManagerApplication.Examinations;

/// <summary>
/// Generates a PDF byte array for a student terminal report card.
/// Implemented in the Web layer using QuestPDF.
/// </summary>
public interface IReportPdfService
{
    /// <summary>
    /// Generates an A4 PDF report card for the given student report.
    /// The template is selected based on the LevelGroup encoded in the report.
    /// </summary>
    byte[] GenerateReportPdf(StudentTermReportDTO report, TenantBrandingDTO branding, int levelGroup);
}
