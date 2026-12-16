using System;
using System.Threading.Tasks;
using Sarmat.Crm.Authorization;

namespace Sarmat.Crm.Domain.Authorization;

/// <summary>
/// Evaluates whether the current user may access a business record under the configured data scope.
/// Phase 1 provides the contract; Phase 2 binds it to Customers/Leads/Opportunities.
/// </summary>
public interface IDataScopeEvaluator
{
    Task<DataScope> GetCurrentUserDataScopeAsync();

    Task<bool> CanAccessAsync(
        Guid? ownerUserId,
        Guid? teamId = null,
        Guid? branchId = null);
}
