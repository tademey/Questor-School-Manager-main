using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SetReportRemarks;

public class SetReportRemarksCommandHandler : IRequestHandler<SetReportRemarksCommand>
{
    private readonly IStudentTermReportRepository _reportRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SetReportRemarksCommandHandler(IStudentTermReportRepository reportRepository, IUnitOfWork unitOfWork)
    {
        _reportRepository = reportRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(SetReportRemarksCommand request, CancellationToken cancellationToken)
    {
        var report = await _reportRepository.GetForStudentTermAsync(request.StudentId, request.TermId)
            ?? throw new InvalidOperationException("Report not found for student/term.");

        report.SetRemarks(request.ConductRemark, request.TeacherRemark, request.HeadTeacherRemark);

        if (request.PromotionStatus.HasValue)
            report.SetPromotionStatus(request.PromotionStatus);

        if (request.NextTermResumptionDate.HasValue)
            report.SetNextTermResumptionDate(request.NextTermResumptionDate);

        await _reportRepository.UpdateAsync(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
