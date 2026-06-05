using MediatR;

namespace FeeManagerApplication.Staff.Commands.CreateStaffUserAccount
{
    public record CreateStaffUserAccountCommand(
        Guid StaffId,
        string Email,
        string? PhoneNumber = null
    ) : IRequest<CreateStaffUserAccountResult>;

    public record CreateStaffUserAccountResult(
        bool IsSuccessful,
        string? TemporaryPassword,
        string? Error
    )
    {
        public static CreateStaffUserAccountResult Success(string temporaryPassword)
            => new(true, temporaryPassword, null);

        public static CreateStaffUserAccountResult Failure(string error)
            => new(false, null, error);
    }
}
