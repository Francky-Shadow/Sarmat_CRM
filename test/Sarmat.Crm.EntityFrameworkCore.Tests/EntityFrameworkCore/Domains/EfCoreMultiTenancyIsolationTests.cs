using Sarmat.Crm.MultiTenancy;
using Xunit;

namespace Sarmat.Crm.EntityFrameworkCore.Domains;

[Collection(CrmTestConsts.CollectionDefinitionName)]
public class EfCoreMultiTenancyIsolationTests : MultiTenancyIsolationTests<CrmEntityFrameworkCoreTestModule>
{
}
