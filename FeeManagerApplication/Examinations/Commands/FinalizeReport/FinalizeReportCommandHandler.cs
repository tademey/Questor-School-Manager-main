using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.FinalizeReport;

public class FinalizeReportCommandHandler : IRequestHandler<FinalizeReportCommand>
{
    private readonly IStudentTermReportRepository _reportRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FinalizeReportCommandHandler(IStudentTermReportRepository reportRepository, IUnitOfWork unitOfWork)
    {
        _reportRepository = reportRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(FinalizeReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _reportRepository.GetForStudentTermAsync(request.StudentId, request.TermId)
            ?? throw new InvalidOperationException("Report not found.");

        report.FinalizeReport();
        await _reportRepository.UpdateAsync(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public class UnfinalizeReportCommandHandler : IRequestHandler<UnfinalizeReportCommand>
{
    private readonly IStudentTermReportRepository _reportRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UnfinalizeReportCommandHandler(IStudentTermReportRepository reportRepository, IUnitOfWork unitOfWork)
    {
        _reportRepository = reportRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UnfinalizeReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _reportRepository.GetForStudentTermAsync(request.StudentId, request.TermId)
            ?? throw new InvalidOperationException("Report not found.");

        report.UnfinalizeReport();
        await _reportRepository.UpdateAsync(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
