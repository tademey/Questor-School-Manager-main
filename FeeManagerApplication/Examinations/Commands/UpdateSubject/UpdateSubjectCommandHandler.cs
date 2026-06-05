using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.UpdateSubject;

public class UpdateSubjectCommandHandler : IRequestHandler<UpdateSubjectCommand>
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSubjectCommandHandler(ISubjectRepository subjectRepository, IUnitOfWork unitOfWork)
    {
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
    {
        var subject = await _subjectRepository.GetByIdAsync(new SubjectId(request.SubjectId))
            ?? throw new InvalidOperationException($"Subject {request.SubjectId} not found.");

        if (await _subjectRepository.CodeExistsAsync(request.Code, request.LevelGroup, new SubjectId(request.SubjectId)))
            throw new InvalidOperationException($"Subject code '{request.Code}' already in use.");

        subject.UpdateDetails(
            request.Name, request.Code, request.LevelGroup,
            request.IsCore, request.SortOrder,
            request.ClassScoreMaxMark, request.ExamScoreMaxMark, request.HasComponents);

        await _subjectRepository.UpdateAsync(subject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
