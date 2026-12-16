using Volo.Abp.Settings;

namespace Sarmat.Crm.Settings;

public class CrmSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(CrmSettings.MySetting1));
    }
}
