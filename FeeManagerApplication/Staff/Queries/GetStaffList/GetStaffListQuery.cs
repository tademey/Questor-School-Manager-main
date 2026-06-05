using FeeManagerApplication.Staff.DTOs;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Queries.GetStaffList
{
    public record GetStaffListQuery(StaffFilterDTO Filter) : IRequest<StaffListDTO>;

    public class GetStaffListQueryHandler : IRequestHandler<GetStaffListQuery, StaffListDTO>
    {
        private readonly IStaffRepository _staffRepository;

        public GetStaffListQueryHandler(IStaffRepository staffRepository)
            => _staffRepository = staffRepository;

        public async Task<StaffListDTO> Handle(GetStaffListQuery request, CancellationToken cancellationToken)
        {
            var filter = request.Filter;

            // Fetch by type if specified, otherwise all
            IReadOnlyList<FeeManagerDomain.Staff.Staff> allStaff;
            if (filter.StaffType.HasValue)
                allStaff = await _staffRepository.GetByTypeAsync(filter.StaffType.Value, activeOnly: false);
            else
            {
                var teaching = await _staffRepository.GetByTypeAsync(StaffType.Teaching, activeOnly: false);
                var nonTeaching = await _staffRepository.GetByTypeAsync(StaffType.NonTeaching, activeOnly: false);
                allStaff = teaching.Concat(nonTeaching).ToList().AsReadOnly();
            }

            // Apply filters
            var query = allStaff.AsQueryable();

            if (filter.IsActive.HasValue)
                query = query.Where(s => s.IsActive == filter.IsActive.Value);

            if (filter.StaffCategory.HasValue)
                query = query.Where(s => s.StaffCategory == filter.StaffCategory.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                var search = filter.SearchText.Trim().ToLower();
                query = query.Where(s =>
                    s.Name.FirstName.ToLower().Contains(search) ||
                    s.Name.LastName.ToLower().Contains(search) ||
                    s.StaffNumber.Value.ToLower().Contains(search) ||
                    (s.Email != null && s.Email.ToLower().Contains(search)));
            }

            var totalCount = query.Count();
            var activeCount = allStaff.Count(s => s.IsActive);
            var inactiveCount = allStaff.Count(s => !s.IsActive);

            // Sort
            query = filter.SortBy?.ToLower() switch
            {
                "firstname" => filter.SortDescending ? query.OrderByDescending(s => s.Name.FirstName) : query.OrderBy(s => s.Name.FirstName),
                "staffnumber" => filter.SortDescending ? query.OrderByDescending(s => s.StaffNumber.Value) : query.OrderBy(s => s.StaffNumber.Value),
                "stafftype" => filter.SortDescending ? query.OrderByDescending(s => s.StaffType) : query.OrderBy(s => s.StaffType),
                _ => filter.SortDescending ? query.OrderByDescending(s => s.Name.LastName) : query.OrderBy(s => s.Name.LastName)
            };

            var totalPages = (int)Math.Ceiling((double)totalCount / filter.PageSize);
            var items = query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(StaffDTO.FromDomain)
                .ToList();

            return new StaffListDTO
            {
                Items = items,
                TotalCount = totalCount,
                ActiveCount = activeCount,
                InactiveCount = inactiveCount,
                CurrentPage = filter.Page,
                PageSize = filter.PageSize,
                TotalPages = totalPages
            };
        }
    }
}
