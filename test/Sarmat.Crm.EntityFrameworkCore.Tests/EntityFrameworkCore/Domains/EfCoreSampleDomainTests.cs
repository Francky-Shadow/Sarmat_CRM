using Sarmat.Crm.Samples;
using Xunit;

namespace Sarmat.Crm.EntityFrameworkCore.Domains;

[Collection(CrmTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<CrmEntityFrameworkCoreTestModule>
{

}
