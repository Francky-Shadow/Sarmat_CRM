using Sarmat.Crm.Localization;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.Validation.StringValues;

namespace Sarmat.Crm.Features;

public class CrmFeatureDefinitionProvider : FeatureDefinitionProvider
{
    public override void Define(IFeatureDefinitionContext context)
    {
        var group = context.AddGroup(CrmFeatures.GroupName, L("Feature:CrmGroup"));

        group.AddFeature(CrmFeatures.AiCopilot, defaultValue: "false", L("Feature:AiCopilot"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.AiLeadScoring, defaultValue: "false", L("Feature:AiLeadScoring"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.WhatsAppIntegration, defaultValue: "false", L("Feature:WhatsAppIntegration"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.AdvancedAnalytics, defaultValue: "false", L("Feature:AdvancedAnalytics"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.WorkflowAutomation, defaultValue: "false", L("Feature:WorkflowAutomation"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.MultiBranch, defaultValue: "false", L("Feature:MultiBranch"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.CustomFields, defaultValue: "true", L("Feature:CustomFields"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.ApiAccess, defaultValue: "false", L("Feature:ApiAccess"), valueType: new ToggleStringValueType());
        group.AddFeature(CrmFeatures.DocumentGeneration, defaultValue: "false", L("Feature:DocumentGeneration"), valueType: new ToggleStringValueType());

        group.AddFeature(CrmFeatures.Limits.MaxUsers, defaultValue: "3", L("Feature:MaxUsers"), valueType: new FreeTextStringValueType(new NumericValueValidator(1, 100000)));
        group.AddFeature(CrmFeatures.Limits.MaxBranches, defaultValue: "1", L("Feature:MaxBranches"), valueType: new FreeTextStringValueType(new NumericValueValidator(1, 10000)));
        group.AddFeature(CrmFeatures.Limits.MaxContacts, defaultValue: "1000", L("Feature:MaxContacts"), valueType: new FreeTextStringValueType(new NumericValueValidator(1)));
        group.AddFeature(CrmFeatures.Limits.MaxStorageBytes, defaultValue: "1073741824", L("Feature:MaxStorageBytes"), valueType: new FreeTextStringValueType());
        group.AddFeature(CrmFeatures.Limits.MaxAiRequests, defaultValue: "100", L("Feature:MaxAiRequests"), valueType: new FreeTextStringValueType(new NumericValueValidator(0)));
        group.AddFeature(CrmFeatures.Limits.MaxAiTokens, defaultValue: "100000", L("Feature:MaxAiTokens"), valueType: new FreeTextStringValueType(new NumericValueValidator(0)));
        group.AddFeature(CrmFeatures.Limits.MaxWorkflowExecutions, defaultValue: "500", L("Feature:MaxWorkflowExecutions"), valueType: new FreeTextStringValueType(new NumericValueValidator(0)));
        group.AddFeature(CrmFeatures.Limits.MaxMonthlyMessages, defaultValue: "500", L("Feature:MaxMonthlyMessages"), valueType: new FreeTextStringValueType(new NumericValueValidator(0)));
        group.AddFeature(CrmFeatures.Limits.MaxApiRequests, defaultValue: "10000", L("Feature:MaxApiRequests"), valueType: new FreeTextStringValueType(new NumericValueValidator(0)));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CrmResource>(name);
    }
}
