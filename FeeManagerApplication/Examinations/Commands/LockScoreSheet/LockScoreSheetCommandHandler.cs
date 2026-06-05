using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.LockScoreSheet;

public class LockScoreSheetCommandHandler : IRequestHandler<LockScoreSheetCommand>
{
    private readonly ITermScoreSheetRepository _scoreSheetRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IGradeScaleRepository _gradeScaleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LockScoreSheetCommandHandler(
        ITermScoreSheetRepository scoreSheetRepository,
        ISubjectRepository subjectRepository,
        IGradeScaleRepository gradeScaleRepository,
        IUnitOfWork unitOfWork)
    {
        _scoreSheetRepository = scoreSheetRepository;
        _subjectRepository = subjectRepository;
        _gradeScaleRepository = gradeScaleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(LockScoreSheetCommand request, CancellationToken cancellationToken)
    {
        var sheet = await _scoreSheetRepository.GetByGradeSubjectTermAsync(request.GradeId, request.SubjectId, request.TermId)
            ?? throw new InvalidOperationException("Score sheet not found.");

        var subject = await _subjectRepository.GetByIdAsync(new SubjectId(request.SubjectId))
            ?? throw new InvalidOperationException($"Subject {request.SubjectId} not found.");

        var gradeScale = await _gradeScaleRepository.GetByLevelGroupAsync(subject.LevelGroup)
            ?? throw new InvalidOperationException($"No grade scale configured for {subject.LevelGroup}.");

        decimal totalMaxMark = subject.ExamConfig.ClassScoreMaxMark + subject.ExamConfig.ExamScoreMaxMark;
        sheet.Lock(gradeScale, totalMaxMark);

        await _scoreSheetRepository.UpdateAsync(sheet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
