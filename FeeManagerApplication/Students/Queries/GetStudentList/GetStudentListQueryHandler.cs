using FeeManagerApplication.Students.DTOs;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Queries.GetStudentList
{
    public class GetStudentListQueryHandler
        : IRequestHandler<GetStudentListQuery, IEnumerable<StudentDTO>>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentListQueryHandler(IStudentRepository studentRepository)
            => _studentRepository = studentRepository;

        public async Task<IEnumerable<StudentDTO>> Handle(
            GetStudentListQuery request,
            CancellationToken cancellationToken)
        {
            IEnumerable<Student> students;

            if (request.GradeId.HasValue)
            {
                students = await _studentRepository.FindByGradeIdAndActiveStatusAsync(
                    new GradeId(request.GradeId.Value), request.ActiveOnly);
            }
            else if (request.ActiveOnly)
            {
                students = await _studentRepository.GetActiveStudentsAsync();
            }
            else
            {
                students = await _studentRepository.GetAllAsync();
            }

            return students.Select(GetStudent.GetStudentQueryHandler.MapToDTO);
        }
    }
}
