using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Examinations;
using FeeManagerDomain.Examinations.Attendance;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.GenerateClassTermReports;

public class GenerateClassTermReportsCommandHandler : IRequestHandler<GenerateClassTermReportsCommand, int>
{
    private readonly ITermScoreSheetRepository _scoreSheetRepository;
    private readonly IStudentTermReportRepository _reportRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IGradeScaleRepository _gradeScaleRepository;
    private readonly IAttendanceSessionRepository _attendanceRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IGradeRepository _gradeRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public GenerateClassTermReportsCommandHandler(
        ITermScoreSheetRepository scoreSheetRepository,
        IStudentTermReportRepository reportRepository,
        ISubjectRepository subjectRepository,
        IGradeScaleRepository gradeScaleRepository,
        IAttendanceSessionRepository attendanceRepository,
        IStudentRepository studentRepository,
        IGradeRepository gradeRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _scoreSheetRepository = scoreSheetRepository;
        _reportRepository = reportRepository;
        _subjectRepository = subjectRepository;
        _gradeScaleRepository = gradeScaleRepository;
        _attendanceRepository = attendanceRepository;
        _studentRepository = studentRepository;
        _gradeRepository = gradeRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<int> Handle(GenerateClassTermReportsCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context.");

        // Load grade + term snapshots
        var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.GradeId))
            ?? throw new InvalidOperationException($"Grade {request.GradeId} not found.");
        var term = await _academicPeriodRepository.GetTermByIdAsync(new AcademicTermId(request.TermId))
            ?? throw new InvalidOperationException($"Term {request.TermId} not found.");
        var year = await _academicPeriodRepository.GetYearByIdAsync(term.AcademicYearId)
            ?? throw new InvalidOperationException("Academic year not found.");

        // Load all locked score sheets for this class+term
        var lockedSheets = (await _scoreSheetRepository.GetLockedForGradeTermAsync(request.GradeId, request.TermId)).ToList();
        if (!lockedSheets.Any())
            throw new InvalidOperationException("No locked score sheets found for this class and term.");

        // Build subject lookup
        var subjectIds = lockedSheets.Select(s => s.SubjectId).Distinct().ToList();
        var allSubjects = (await _subjectRepository.GetAllForTenantAsync())
            .Where(s => subjectIds.Contains(s.Id.Value))
            .ToDictionary(s => s.Id.Value);

        // Determine level group for grade scale lookup
        var levelGroup = allSubjects.Values.FirstOrDefault()?.LevelGroup
            ?? throw new InvalidOperationException("Cannot determine level group from subjects.");
        var gradeScale = await _gradeScaleRepository.GetByLevelGroupAsync(levelGroup)
            ?? throw new InvalidOperationException($"No grade scale configured for {levelGroup}.");

        // Load all students in grade
        var students = (await _studentRepository.FindByGradeIdAndActiveStatusAsync(new GradeId(request.GradeId), true)).ToList();
        if (!students.Any())
            return 0;

        // Load attendance summary for the term
        var attendanceSummary = (await _attendanceRepository.GetTermAttendanceSummaryAsync(request.GradeId, request.TermId))
            .ToDictionary(a => a.studentId);

        // Build per-student subject data from locked sheets
        // Key: studentId → list of subject lines
        var studentSubjectMap = new Dictionary<Guid, List<(Guid subjectId, string name, string code, int sortOrder,
            decimal? classScore, decimal? examScore, decimal? total, string? gradeLetter, string? remarks, int? position)>>();

        foreach (var sheet in lockedSheets)
        {
            if (!allSubjects.TryGetValue(sheet.SubjectId, out var subject)) continue;
            decimal totalMaxMark = subject.ExamConfig.ClassScoreMaxMark + subject.ExamConfig.ExamScoreMaxMark;

            foreach (var score in sheet.Scores)
            {
                if (!studentSubjectMap.TryGetValue(score.StudentId, out var lines))
                {
                    lines = new List<(Guid, string, string, int, decimal?, decimal?, decimal?, string?, string?, int?)>();
                    studentSubjectMap[score.StudentId] = lines;
                }

                string? gradeLetter = null;
                string? remarks = null;
                if (score.Total.HasValue)
                {
                    var band = gradeScale.GetBandForScore(score.Total.Value, totalMaxMark);
                    gradeLetter = band?.GradeLetter;
                    remarks = band?.Remarks;
                }

                lines.Add((subject.Id.Value, subject.Name, subject.Code, subject.SortOrder,
                    score.ClassScore, score.ExamScore, score.Total,
                    score.GradeLetter ?? gradeLetter, remarks, score.SubjectPosition));
            }
        }

        // Compute overall positions: rank by sum of all subject totals descending
        var studentTotals = studentSubjectMap
            .Select(kvp => (studentId: kvp.Key, total: kvp.Value.Sum(l => l.total ?? 0m)))
            .OrderByDescending(x => x.total)
            .ToList();

        int classSize = students.Count;
        var positionMap = new Dictionary<Guid, int>();
        int rank = 1;
        for (int i = 0; i < studentTotals.Count; i++)
        {
            if (i > 0 && studentTotals[i].total < studentTotals[i - 1].total)
                rank = i + 1;
            positionMap[studentTotals[i].studentId] = rank;
        }

        int generated = 0;
        foreach (var student in students)
        {
            var studentGuid = student.Id.Value;

            var subjectData = studentSubjectMap.TryGetValue(studentGuid, out var lines)
                ? lines.Select(l => (
                    subjectId: l.subjectId, subjectName: l.name, subjectCode: l.code, sortOrder: l.sortOrder,
                    classScore: l.classScore, examScore: l.examScore, total: l.total,
                    gradeLetter: l.gradeLetter, gradeRemarks: l.remarks, subjectPosition: l.position))
                : Enumerable.Empty<(Guid subjectId, string subjectName, string subjectCode, int sortOrder, decimal? classScore, decimal? examScore, decimal? total, string? gradeLetter, string? gradeRemarks, int? subjectPosition)>();

            decimal totalAggregate = subjectData.Sum(l => l.total ?? 0m);
            int overallPosition = positionMap.TryGetValue(studentGuid, out var pos) ? pos : 0;

            attendanceSummary.TryGetValue(studentGuid, out var att);
            int daysPresent = att.daysPresent;
            int daysTotal = att.totalSessions;

            var report = StudentTermReport.Create(
                tenantId,
                studentGuid,
                request.TermId,
                request.GradeId,
                $"{student.Name.LastName} {student.Name.FirstName}",
                student.StudentNumber.Value,
                grade.GradeName,
                term.TermFullName ?? $"Term {term.TermNumber}",
                year.YearName);

            report.PopulateResults(subjectData, overallPosition, classSize, totalAggregate, daysPresent, daysTotal);

            await _reportRepository.UpsertAsync(report);
            generated++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return generated;
    }
}
