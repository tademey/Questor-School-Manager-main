using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SubmitScoreSheet;

public class SubmitScoreSheetCommandHandler : IRequestHandler<SubmitScoreSheetCommand>
{
    private readonly ITermScoreSheetRepository _scoreSheetRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitScoreSheetCommandHandler(ITermScoreSheetRepository scoreSheetRepository, IUnitOfWork unitOfWork)
    {
        _scoreSheetRepository = scoreSheetRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(SubmitScoreSheetCommand request, CancellationToken cancellationToken)
    {
        var sheet = await _scoreSheetRepository.GetByGradeSubjectTermAsync(request.GradeId, request.SubjectId, request.TermId)
            ?? throw new InvalidOperationException("Score sheet not found.");

        sheet.Submit();

        await _scoreSheetRepository.UpdateAsync(sheet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
