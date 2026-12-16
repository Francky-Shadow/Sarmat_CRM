namespace Sarmat.Crm.Authorization;

/// <summary>
/// Visibility scope for tenant business data. Enforced on the backend independently of UI.
/// Full evaluation against teams/branches is implemented with CRM Core (Phase 2).
/// </summary>
public enum DataScope
{
    OwnRecords = 0,
    TeamRecords = 1,
    BranchRecords = 2,
    AllCompanyRecords = 3
}
