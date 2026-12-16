using Volo.Abp.Modularity;

namespace Sarmat.Crm;

[DependsOn(
    typeof(CrmDomainModule),
    typeof(CrmTestBaseModule)
)]
public class CrmDomainTestModule : AbpModule
{

}
