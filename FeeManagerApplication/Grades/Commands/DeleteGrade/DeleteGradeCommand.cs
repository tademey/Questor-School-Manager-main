using MediatR;

namespace FeeManagerApplication.Grades.Commands.DeleteGrade
{
    public record DeleteGradeCommand(Guid GradeId) : IRequest<bool>;
}
