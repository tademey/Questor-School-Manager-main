using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetGradeScale;

public record GetGradeScaleQuery(LevelGroup LevelGroup) : IRequest<GradeScaleDTO?>;

public class GetGradeScaleQueryHandler : IRequestHandler<GetGradeScaleQuery, GradeScaleDTO?>
{
    private readonly IGradeScaleRepository _gradeScaleRepository;

    public GetGradeScaleQueryHandler(IGradeScaleRepository gradeScaleRepository)
        => _gradeScaleRepository = gradeScaleRepository;

    public async Task<GradeScaleDTO?> Handle(GetGradeScaleQuery request, CancellationToken cancellationToken)
    {
        var scale = await _gradeScaleRepository.GetByLevelGroupAsync(request.LevelGroup);
        if (scale is null) return null;

        return new GradeScaleDTO
        {
            Id = scale.Id.Value,
            LevelGroup = (int)scale.LevelGroup,
            LevelGroupName = scale.LevelGroup.ToString(),
            Bands = scale.Bands
                .OrderBy(b => b.SortOrder)
                .Select(b => new GradeScaleBandDTO
                {
                    Id = b.Id,
                    LowerBound = b.LowerBound,
                    UpperBound = b.UpperBound,
                    GradeLetter = b.GradeLetter,
                    Remarks = b.Remarks,
                    SortOrder = b.SortOrder
                })
                .ToList()
        };
    }
}
