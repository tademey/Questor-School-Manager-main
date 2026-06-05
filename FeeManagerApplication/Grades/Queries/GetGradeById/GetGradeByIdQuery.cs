using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetGradeById
{
    public record GetGradeByIdQuery(Guid GradeId) : IRequest<GradeDTO?>;
}
