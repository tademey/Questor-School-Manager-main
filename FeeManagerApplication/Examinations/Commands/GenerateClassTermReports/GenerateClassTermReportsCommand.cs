using MediatR;

namespace FeeManagerApplication.Examinations.Commands.GenerateClassTermReports;

/// <summary>
/// Generates (or re-generates) StudentTermReport for every student in a class for a term.
/// All score sheets for the class+term must be locked before calling this.
/// </summary>
public record GenerateClassTermReportsCommand(Guid GradeId, Guid TermId) : IRequest<int>;
