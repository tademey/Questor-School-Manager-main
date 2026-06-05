using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SaveScores;

public class SaveScoresCommandHandler : IRequestHandler<SaveScoresCommand>
{
    private readonly ITermScoreSheetRepository _scoreSheetRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public SaveScoresCommandHandler(
        ITermScoreSheetRepository scoreSheetRepository,
        ISubjectRepository subjectRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _scoreSheetRepository = scoreSheetRepository;
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task Handle(SaveScoresCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        var subject = await _subjectRepository.GetByIdAsync(new SubjectId(request.SubjectId))
            ?? throw new InvalidOperationException($"Subject {request.SubjectId} not found.");

        var sheet = await _scoreSheetRepository.GetByGradeSubjectTermAsync(request.GradeId, request.SubjectId, request.TermId);
        if (sheet is null)
        {
            sheet = TermScoreSheet.Create(tenantId, request.TermId, request.GradeId, request.SubjectId);
            await _scoreSheetRepository.AddAsync(sheet);
        }

        var studentScores = request.Scores.Select(s =>
            (s.StudentId,
             s.ClassScore,
             s.ExamScore,
             (IEnumerable<(Guid componentDefId, decimal rawScore)>?)s.ComponentEntries?
                 .Select(c => (c.ComponentDefinitionId, c.RawScore))));

        sheet.SaveScores(studentScores, subject.ExamConfig.HasComponents);

        await _scoreSheetRepository.UpdateAsync(sheet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
