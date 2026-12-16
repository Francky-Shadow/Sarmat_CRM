using System;
using System.Threading.Tasks;
using Sarmat.Crm.Authorization;
using Volo.Abp.DependencyInjection;

namespace Sarmat.Crm.Domain.Authorization;

/// <summary>
/// Temporary Phase 1 evaluator: grants AllCompanyRecords until organization structures exist.
/// </summary>
public class NullDataScopeEvaluator : IDataScopeEvaluator, ITransientDependency
{
    public Task<DataScope> GetCurrentUserDataScopeAsync()
    {
        return Task.FromResult(DataScope.AllCompanyRecords);
    }

    public Task<bool> CanAccessAsync(Guid? ownerUserId, Guid? teamId = null, Guid? branchId = null)
    {
        return Task.FromResult(true);
    }
}
