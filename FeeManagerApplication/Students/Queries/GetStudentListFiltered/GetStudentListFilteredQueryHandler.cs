using FeeManagerApplication.Students.DTOs;
using FeeManagerApplication.Students.Queries.GetStudent;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Queries.GetStudentListFiltered
{
    public class GetStudentListFilteredQueryHandler
        : IRequestHandler<GetStudentListFilteredQuery, StudentListDTO>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentListFilteredQueryHandler(IStudentRepository studentRepository)
            => _studentRepository = studentRepository;

        public async Task<StudentListDTO> Handle(
            GetStudentListFilteredQuery request,
            CancellationToken cancellationToken)
        {
            IEnumerable<Student> students;

            if (request.ActiveOnly == true)
                students = await _studentRepository.GetActiveStudentsAsync();
            else if (request.ActiveOnly == false)
                students = await _studentRepository.GetInactiveStudentsAsync();
            else
                students = await _studentRepository.GetAllAsync();

            var allStudents = students.ToList();
            var activeCount = allStudents.Count(s => s.IsActive);
            var inactiveCount = allStudents.Count(s => !s.IsActive);

            IEnumerable<Student> filtered = allStudents;

            if (request.GradeId.HasValue)
                filtered = filtered.Where(s => s.GradeId.Value == request.GradeId.Value);

            if (request.LevelId.HasValue)
                filtered = filtered.Where(s => s.Grade?.LevelId.Value == request.LevelId.Value);

            if (request.InactiveReason.HasValue)
                filtered = filtered.Where(s => (int)s.InactiveReason == request.InactiveReason.Value);

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var term = request.SearchText.ToLower();
                filtered = filtered.Where(s =>
                    s.Name.FirstName.ToLower().Contains(term) ||
                    s.Name.LastName.ToLower().Contains(term) ||
                    s.StudentNumber.Value.ToLower().Contains(term) ||
                    s.AdmissionNumber.Value.ToString().Contains(term));
            }

            filtered = (request.SortBy ?? string.Empty).ToLower() switch
            {
                "firstname" => request.SortDescending
                    ? filtered.OrderByDescending(s => s.Name.FirstName)
                    : filtered.OrderBy(s => s.Name.FirstName),
                "lastname" => request.SortDescending
                    ? filtered.OrderByDescending(s => s.Name.LastName)
                    : filtered.OrderBy(s => s.Name.LastName),
                "studentnumber" => request.SortDescending
                    ? filtered.OrderByDescending(s => s.StudentNumber.Value)
                    : filtered.OrderBy(s => s.StudentNumber.Value),
                "admissionnumber" => request.SortDescending
                    ? filtered.OrderByDescending(s => s.AdmissionNumber.Value)
                    : filtered.OrderBy(s => s.AdmissionNumber.Value),
                "grade" => request.SortDescending
                    ? filtered.OrderByDescending(s => s.Grade?.GradeName)
                    : filtered.OrderBy(s => s.Grade?.GradeName),
                "dateofbirth" => request.SortDescending
                    ? filtered.OrderByDescending(s => s.DateOfBirth)
                    : filtered.OrderBy(s => s.DateOfBirth),
                _ => request.SortDescending
                    ? filtered.OrderByDescending(s => s.Name.LastName)
                    : filtered.OrderBy(s => s.Name.LastName)
            };

            var filteredList = filtered.ToList();
            var totalCount = filteredList.Count;
            var pageSize = request.PageSize < 1 ? 50 : request.PageSize;
            var currentPage = request.Page < 1 ? 1 : request.Page;
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var paged = filteredList
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .Select(GetStudentQueryHandler.MapToDTO)
                .ToList();

            return new StudentListDTO
            {
                Students = paged,
                TotalCount = totalCount,
                ActiveCount = activeCount,
                InactiveCount = inactiveCount,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalPages = totalPages,
                FilterGradeName = request.GradeId.HasValue
                    ? filteredList.FirstOrDefault(s => s.GradeId.Value == request.GradeId.Value)?.Grade?.GradeName
                    : null,
                FilterLevelName = request.LevelId.HasValue
                    ? filteredList.FirstOrDefault(s => s.Grade?.LevelId.Value == request.LevelId.Value)?.Grade?.Level?.LevelName
                    : null
            };
        }
    }
}
