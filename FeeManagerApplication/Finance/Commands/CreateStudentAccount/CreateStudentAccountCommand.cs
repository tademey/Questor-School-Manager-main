using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateStudentAccount
{
    /// <summary>
    /// Creates a StudentAccount for an existing Student.
    /// </summary>
    public record CreateStudentAccountCommand(StudentId StudentId) : IRequest<Guid>;
}


