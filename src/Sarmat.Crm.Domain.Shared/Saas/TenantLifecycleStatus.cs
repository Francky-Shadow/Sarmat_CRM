namespace Sarmat.Crm.Saas;

/// <summary>
/// Commercial lifecycle of a Sarmat CRM tenant (company customer of the platform).
/// Full persistence is introduced with the Billing module; this enum defines the target states.
/// </summary>
public enum TenantLifecycleStatus
{
    PendingActivation = 0,
    Trial = 1,
    Active = 2,
    PastDue = 3,
    Suspended = 4,
    Cancelled = 5,
    Archived = 6
}
