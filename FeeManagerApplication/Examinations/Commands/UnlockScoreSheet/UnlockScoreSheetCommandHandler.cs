using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.UnlockScoreSheet;

public class UnlockScoreSheetCommandHandler : IRequestHandler<UnlockScoreSheetCommand>
{
    private readonly ITermScoreSheetRepository _scoreSheetRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UnlockScoreSheetCommandHandler(ITermScoreSheetRepository scoreSheetRepository, IUnitOfWork unitOfWork)
    {
        _scoreSheetRepository = scoreSheetRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UnlockScoreSheetCommand request, CancellationToken cancellationToken)
    {
        var sheet = await _scoreSheetRepository.GetByGradeSubjectTermAsync(request.GradeId, request.SubjectId, request.TermId)
            ?? throw new InvalidOperationException("Score sheet not found.");

        sheet.Unlock();

        await _scoreSheetRepository.UpdateAsync(sheet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
