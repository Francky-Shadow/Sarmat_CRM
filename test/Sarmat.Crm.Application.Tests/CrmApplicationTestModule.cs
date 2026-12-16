using Volo.Abp.Modularity;

namespace Sarmat.Crm;

[DependsOn(
    typeof(CrmApplicationModule),
    typeof(CrmDomainTestModule)
)]
public class CrmApplicationTestModule : AbpModule
{

}
