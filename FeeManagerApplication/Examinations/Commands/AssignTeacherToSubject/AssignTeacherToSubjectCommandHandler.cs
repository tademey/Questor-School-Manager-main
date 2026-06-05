using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.AssignTeacherToSubject;

public class AssignTeacherToSubjectCommandHandler : IRequestHandler<AssignTeacherToSubjectCommand, Guid>
{
    private readonly ISubjectTeacherAssignmentRepository _assignmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public AssignTeacherToSubjectCommandHandler(
        ISubjectTeacherAssignmentRepository assignmentRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _assignmentRepository = assignmentRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Guid> Handle(AssignTeacherToSubjectCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        var existing = await _assignmentRepository.GetByStaffGradeSubjectTermAsync(
            request.StaffId, request.GradeId, request.SubjectId, request.TermId);

        if (existing is not null)
            return existing.Id;

        var assignment = SubjectTeacherAssignment.Assign(
            request.StaffId, request.GradeId, request.SubjectId, request.TermId, tenantId);

        await _assignmentRepository.AddAsync(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return assignment.Id;
    }
}
