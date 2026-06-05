using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.CreateSubject;

public class CreateSubjectCommandHandler : IRequestHandler<CreateSubjectCommand, Guid>
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public CreateSubjectCommandHandler(
        ISubjectRepository subjectRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Guid> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        if (await _subjectRepository.CodeExistsAsync(request.Code, request.LevelGroup))
            throw new InvalidOperationException($"Subject code '{request.Code}' already exists for this level group.");

        var subject = Subject.Create(
            tenantId,
            request.Name,
            request.Code,
            request.LevelGroup,
            request.IsCore,
            request.SortOrder,
            request.ClassScoreMaxMark,
            request.ExamScoreMaxMark,
            request.HasComponents);

        await _subjectRepository.AddAsync(subject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return subject.Id.Value;
    }
}
