using Sarmat.Crm.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Sarmat.Crm.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(CrmEntityFrameworkCoreModule),
    typeof(CrmApplicationContractsModule)
)]
public class CrmDbMigratorModule : AbpModule
{
}
