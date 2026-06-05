namespace FeeManagerDomain.Finance;
public enum PaymentMode
    {
        Cash = 1,
        Card = 2,
        BankTransfer = 3,
        Cheque = 4,
        MobileMoney_MTN = 5,
        MobileMoney_Vodafone = 6,
        MobileMoney_AirtelTigo = 7,
        GovernmentGrant = 8,
        InternalTransfer = 9,
        Other = 10
    }

public enum TransactionType
{
    BillAssigned           = 1,
    BillAmountChanged      = 2,
    BillRemoved            = 3,
    WaiverApplied          = 4,
    WaiverModified         = 5,
    WaiverRemoved          = 6,
    PaymentReceived        = 7,
    RefundIssued           = 8,
    ServiceSubscriptionBilled = 9,
    BalanceCarryForward    = 10,
    ManualAdjustment       = 11
}

