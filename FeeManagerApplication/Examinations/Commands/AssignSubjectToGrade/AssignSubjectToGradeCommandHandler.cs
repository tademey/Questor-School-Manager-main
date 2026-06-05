using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.AssignSubjectToGrade;

public class AssignSubjectToGradeCommandHandler : IRequestHandler<AssignSubjectToGradeCommand, Guid>
{
    private readonly IGradeSubjectAssignmentRepository _assignmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public AssignSubjectToGradeCommandHandler(
        IGradeSubjectAssignmentRepository assignmentRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _assignmentRepository = assignmentRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Guid> Handle(AssignSubjectToGradeCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        var existing = await _assignmentRepository.GetByGradeAndSubjectAsync(request.GradeId, request.SubjectId);
        if (existing is not null)
            return existing.Id;

        var assignment = GradeSubjectAssignment.Assign(request.GradeId, request.SubjectId, tenantId);
        await _assignmentRepository.AddAsync(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return assignment.Id;
    }
}
