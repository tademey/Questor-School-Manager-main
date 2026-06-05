using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SetGradeScale;

public class SetGradeScaleCommandHandler : IRequestHandler<SetGradeScaleCommand, Guid>
{
    private readonly IGradeScaleRepository _gradeScaleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public SetGradeScaleCommandHandler(
        IGradeScaleRepository gradeScaleRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _gradeScaleRepository = gradeScaleRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Guid> Handle(SetGradeScaleCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        var existing = await _gradeScaleRepository.GetByLevelGroupAsync(request.LevelGroup);

        GradeScale scale;
        if (existing is null)
        {
            scale = GradeScale.Create(tenantId, request.LevelGroup);
            await _gradeScaleRepository.AddAsync(scale);
        }
        else
        {
            scale = existing;
        }

        var bandInputs = request.Bands.Select(b =>
            (b.LowerBound, b.UpperBound, b.GradeLetter, b.Remarks, b.SortOrder));

        scale.SetBands(bandInputs);

        if (existing is not null)
            await _gradeScaleRepository.UpdateAsync(scale);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return scale.Id.Value;
    }
}
