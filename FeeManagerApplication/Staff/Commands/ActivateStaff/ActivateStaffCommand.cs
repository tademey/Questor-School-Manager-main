using MediatR;

namespace FeeManagerApplication.Staff.Commands.ActivateStaff
{
    public record ActivateStaffCommand(Guid StaffId) : IRequest<bool>;
}
