using FeeManagerDomain.Students;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Messaging;

public interface IMessageTemplateService
{
    string RenderTemplate(string templateText, Dictionary<string, string> variables);
    Task<Dictionary<string, string>> GetStudentVariablesAsync(StudentId studentId);
}

public class MessageTemplateService : IMessageTemplateService
{
    private readonly FeeManagerDbContext _context;

    public MessageTemplateService(FeeManagerDbContext context)
    {
        _context = context;
    }

    public string RenderTemplate(string templateText, Dictionary<string, string> variables)
    {
        var rendered = templateText;
        foreach (var kvp in variables)
        {
            rendered = rendered.Replace($"{{{kvp.Key}}}", kvp.Value);
        }
        return rendered;
    }

    public async Task<Dictionary<string, string>> GetStudentVariablesAsync(StudentId studentId)
    {
        var student = await _context.Students
            .Include(s => s.Grade)
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student == null)
            return new Dictionary<string, string>();

        var account = await _context.StudentAccounts
            .FirstOrDefaultAsync(a => a.StudentId == studentId);

        var vars = new Dictionary<string, string>
        {
            ["student_name"] = $"{student.Name.FirstName} {student.Name.LastName}",
            ["first_name"] = student.Name.FirstName,
            ["last_name"] = student.Name.LastName,
            ["student_number"] = student.StudentNumber?.Value ?? "",
            ["admission_number"] = student.AdmissionNumber?.Value.ToString() ?? "",
            ["grade"] = student.Grade?.GradeName ?? "",
            ["guardian_name"] = student.GuardianName ?? "Parent/Guardian",
            ["guardian_phone"] = student.GuardianPhone ?? "",
            ["student_phone"] = student.PhoneNumber ?? "",
            ["balance"] = account?.Balance.Amount.ToString("N2") ?? "0.00",
            ["total_billed"] = "0.00", // Computed from bills, not stored
            ["total_paid"] = "0.00" // Computed from payments, not stored
        };

        return vars;
    }
}
