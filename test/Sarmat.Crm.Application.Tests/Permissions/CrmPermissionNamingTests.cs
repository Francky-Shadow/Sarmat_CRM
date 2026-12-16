using Shouldly;
using Sarmat.Crm.Permissions;
using Xunit;

namespace Sarmat.Crm.Permissions;

public class CrmPermissionNamingTests
{
    [Fact]
    public void Permission_names_must_use_stable_Crm_prefix()
    {
        CrmPermissions.Customers.View.ShouldBe("Crm.Customers.View");
        CrmPermissions.Leads.Convert.ShouldBe("Crm.Leads.Convert");
        CrmPermissions.Intelligence.UseCopilot.ShouldBe("Crm.Intelligence.UseCopilot");
    }
}
