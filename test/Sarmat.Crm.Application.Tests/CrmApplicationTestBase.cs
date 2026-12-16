using Volo.Abp.Modularity;

namespace Sarmat.Crm;

public abstract class CrmApplicationTestBase<TStartupModule> : CrmTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
