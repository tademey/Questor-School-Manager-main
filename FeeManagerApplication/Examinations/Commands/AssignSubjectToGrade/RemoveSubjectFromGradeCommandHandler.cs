using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.AssignSubjectToGrade;

public record RemoveSubjectFromGradeCommand(Guid GradeId, Guid SubjectId) : IRequest;

public class RemoveSubjectFromGradeCommandHandler : IRequestHandler<RemoveSubjectFromGradeCommand>
{
    private readonly IGradeSubjectAssignmentRepository _assignmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveSubjectFromGradeCommandHandler(
        IGradeSubjectAssignmentRepository assignmentRepository,
        IUnitOfWork unitOfWork)
    {
        _assignmentRepository = assignmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RemoveSubjectFromGradeCommand request, CancellationToken cancellationToken)
    {
        await _assignmentRepository.DeleteAsync(request.GradeId, request.SubjectId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
