using Shouldly;
using Sarmat.Crm.Features;
using Xunit;

namespace Sarmat.Crm.Features;

public class CrmFeatureDefinitionTests
{
    [Fact]
    public void Feature_names_must_use_stable_Crm_Features_prefix()
    {
        CrmFeatures.AiCopilot.ShouldStartWith("Crm.Features.");
        CrmFeatures.Limits.MaxUsers.ShouldStartWith("Crm.Features.");
    }
}
