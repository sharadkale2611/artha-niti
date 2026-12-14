namespace ArthaNiti.Domain.Enums;

public enum TenantSubscriptionStatus
{
    Trial = 1,
    Active = 2,
    PendingPayment = 3,
    Expired = 4,
    Cancelled = 5,
    Suspended = 6,
    GracePeriod = 7
}