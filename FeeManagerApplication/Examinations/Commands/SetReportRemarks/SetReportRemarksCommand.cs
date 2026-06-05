using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SetReportRemarks;

public record SetReportRemarksCommand(
    Guid StudentId,
    Guid TermId,
    string? ConductRemark,
    string? TeacherRemark,
    string? HeadTeacherRemark,
    PromotionStatus? PromotionStatus,
    DateTime? NextTermResumptionDate
) : IRequest;
