using MediatR;

namespace FeeManagerApplication.Examinations.Commands.FinalizeReport;

public record FinalizeReportCommand(Guid StudentId, Guid TermId) : IRequest;
public record UnfinalizeReportCommand(Guid StudentId, Guid TermId) : IRequest;
