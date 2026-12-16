using Xunit;

namespace Sarmat.Crm.EntityFrameworkCore;

[CollectionDefinition(CrmTestConsts.CollectionDefinitionName)]
public class CrmEntityFrameworkCoreCollection : ICollectionFixture<CrmEntityFrameworkCoreFixture>
{

}
