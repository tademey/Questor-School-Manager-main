using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SaveScores;

public record StudentScoreInput(
    Guid StudentId,
    decimal? ClassScore,
    decimal? ExamScore,
    List<ComponentEntryInput>? ComponentEntries = null);

public record ComponentEntryInput(Guid ComponentDefinitionId, decimal RawScore);

public record SaveScoresCommand(
    Guid GradeId,
    Guid SubjectId,
    Guid TermId,
    List<StudentScoreInput> Scores
) : IRequest;
