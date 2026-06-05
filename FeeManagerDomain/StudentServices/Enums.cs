namespace FeeManagerDomain.StudentServices;

public enum ServiceCategory
{
    Accommodation = 1,
    Feeding = 2,
    Transport = 3,
    AfterSchoolCare = 4,
    ExtraCurricular = 5,
    HealthCare = 6,
    Library = 7,
    ICTLab = 8,
    Laundry = 9,
    Uniform = 10,
    Other = 99
}

public enum BillingFrequency
{
    PerTerm = 1,
    Monthly = 2,
    OneTime = 3,
    Annual = 4
}

public enum SubscriptionStatus
{
    Active = 1,
    Suspended = 2,
    Terminated = 3,
    Expired = 4
}

public enum BillingRuleType
{
    FlatRate = 1,
    RouteBased = 2,
    OccupancyBased = 3,
    MealPlanBased = 4,
    EarlyBirdDiscount = 5,
    SiblingDiscount = 6,
    StaffChildRate = 7
}
