using FeeManagerApplication.Students.DTOs;
using MediatR;

namespace FeeManagerApplication.Students.Queries.GetStudentListFiltered
{
    public record GetStudentListFilteredQuery(
        Guid? GradeId = null,
        Guid? LevelId = null,
        bool? ActiveOnly = null,
        string? SearchText = null,
        string? SortBy = null,
        bool SortDescending = false,
        int Page = 1,
        int PageSize = 50,
        int? InactiveReason = null
    ) : IRequest<StudentListDTO>;
}
