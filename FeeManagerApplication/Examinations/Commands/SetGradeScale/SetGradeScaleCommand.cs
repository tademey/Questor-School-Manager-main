using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SetGradeScale;

public record GradeScaleBandInput(
    decimal LowerBound,
    decimal UpperBound,
    string GradeLetter,
    string? Remarks,
    int SortOrder);

public record SetGradeScaleCommand(
    LevelGroup LevelGroup,
    List<GradeScaleBandInput> Bands
) : IRequest<Guid>;
