namespace FeeManagerDomain.Staff
{
    public enum StaffType
    {
        Teaching = 1,
        NonTeaching = 2
    }

    public enum StaffCategory
    {
        Administration = 1,
        Security = 2,
        Maintenance = 3,
        Librarian = 4,
        LabTechnician = 5,
        NurseHealthStaff = 6,
        Other = 99
    }

    public enum EmploymentType
    {
        Permanent = 1,
        Contract = 2,
        PartTime = 3,
        Volunteer = 4
    }

    public enum StaffInactiveReason
    {
        Resigned = 1,
        Terminated = 2,
        Retired = 3,
        Deceased = 4,
        Other = 99
    }
}
