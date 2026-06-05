using MediatR;

namespace FeeManagerApplication.Students.Commands.BulkGraduateStudents
{
    public record BulkGraduateStudentsCommand(
        IEnumerable<Guid> StudentIds,
        string Notes = "Student has successfully completed their education"
    ) : IRequest<bool>;
}
