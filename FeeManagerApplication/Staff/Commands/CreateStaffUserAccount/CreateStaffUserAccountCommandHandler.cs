using FeeManagerDomain.Common;
using FeeManagerDomain.Identity;
using FeeManagerDomain.Staff;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FeeManagerApplication.Staff.Commands.CreateStaffUserAccount
{
    public class CreateStaffUserAccountCommandHandler : IRequestHandler<CreateStaffUserAccountCommand, CreateStaffUserAccountResult>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStaffUserAccountCommandHandler(
            IStaffRepository staffRepository,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateStaffUserAccountResult> Handle(CreateStaffUserAccountCommand request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId))
                ?? throw new InvalidOperationException($"Staff member with ID {request.StaffId} not found.");

            if (staff.UserId.HasValue)
                return CreateStaffUserAccountResult.Failure("A login account is already linked to this staff record.");

            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return CreateStaffUserAccountResult.Failure($"A user account with email '{request.Email}' already exists.");

            var temporaryPassword = GenerateTemporaryPassword();

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = staff.Name.FirstName,
                LastName = staff.Name.LastName,
                EmployeeNumber = staff.StaffNumber.Value,
                PhoneNumber = request.PhoneNumber,
                TenantId = staff.TenantId,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user, temporaryPassword);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                return CreateStaffUserAccountResult.Failure($"Failed to create user account: {errors}");
            }

            if (await _roleManager.RoleExistsAsync("User"))
                await _userManager.AddToRoleAsync(user, "User");

            staff.LinkUserAccount(user.Id);
            await _staffRepository.UpdateAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CreateStaffUserAccountResult.Success(temporaryPassword);
        }

        private static string GenerateTemporaryPassword()
        {
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "!@#$%";
            const string all = upper + lower + digits + special;

            var random = new Random();
            var password = new char[10];
            password[0] = upper[random.Next(upper.Length)];
            password[1] = lower[random.Next(lower.Length)];
            password[2] = digits[random.Next(digits.Length)];
            password[3] = special[random.Next(special.Length)];
            for (int i = 4; i < password.Length; i++)
                password[i] = all[random.Next(all.Length)];

            return new string(password.OrderBy(_ => random.Next()).ToArray());
        }
    }
}
