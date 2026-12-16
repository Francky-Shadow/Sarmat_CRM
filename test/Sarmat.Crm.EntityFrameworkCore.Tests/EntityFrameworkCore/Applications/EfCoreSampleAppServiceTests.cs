using Sarmat.Crm.Samples;
using Xunit;

namespace Sarmat.Crm.EntityFrameworkCore.Applications;

[Collection(CrmTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<CrmEntityFrameworkCoreTestModule>
{

}
