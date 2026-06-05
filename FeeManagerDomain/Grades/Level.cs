namespace FeeManagerDomain.Grades
{
    public class Level
    {
        public LevelId Id { get; set; }
        public int TenantId { get; set; }
        public int LevelNumber { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public static Level CreatePreschoolLevel(int tenantId)
        {
            return new Level
            {
                Id = LevelId.New(),
                TenantId = tenantId,
                LevelNumber = 1,
                LevelName = "Preschool"
            };
        }

        public static Level CreatePrimaryLevel(int tenantId)
        {
            return new Level
            {
                Id = LevelId.New(),
                TenantId = tenantId,
                LevelNumber = 2,
                LevelName = "Primary"
            };
        }

        public static Level CreateJuniorHighSchoolLevel(int tenantId)
        {
            return new Level
            {
                Id = LevelId.New(),
                TenantId = tenantId,
                LevelNumber = 3,
                LevelName = "Junior High School"
            };
        }

        public static Level CreateSeniorHighSchoolLevel(int tenantId)
        {
            return new Level
            {
                Id = LevelId.New(),
                TenantId = tenantId,
                LevelNumber = 4,
                LevelName = "Senior High School"
            };
        }
    }
}
