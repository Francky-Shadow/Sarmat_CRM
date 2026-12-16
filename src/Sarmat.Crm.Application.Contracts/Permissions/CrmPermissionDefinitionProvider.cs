using Sarmat.Crm.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Sarmat.Crm.Permissions;

public class CrmPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(CrmPermissions.GroupName, L("Permission:Crm"));

        var customers = group.AddPermission(CrmPermissions.Customers.Default, L("Permission:Customers"), MultiTenancySides.Tenant);
        customers.AddChild(CrmPermissions.Customers.View, L("Permission:Customers.View"));
        customers.AddChild(CrmPermissions.Customers.Create, L("Permission:Customers.Create"));
        customers.AddChild(CrmPermissions.Customers.Update, L("Permission:Customers.Update"));
        customers.AddChild(CrmPermissions.Customers.Delete, L("Permission:Customers.Delete"));
        customers.AddChild(CrmPermissions.Customers.Export, L("Permission:Customers.Export"));
        customers.AddChild(CrmPermissions.Customers.Merge, L("Permission:Customers.Merge"));

        var contacts = group.AddPermission(CrmPermissions.Contacts.Default, L("Permission:Contacts"), MultiTenancySides.Tenant);
        contacts.AddChild(CrmPermissions.Contacts.View, L("Permission:Contacts.View"));
        contacts.AddChild(CrmPermissions.Contacts.Create, L("Permission:Contacts.Create"));
        contacts.AddChild(CrmPermissions.Contacts.Update, L("Permission:Contacts.Update"));
        contacts.AddChild(CrmPermissions.Contacts.Delete, L("Permission:Contacts.Delete"));

        var leads = group.AddPermission(CrmPermissions.Leads.Default, L("Permission:Leads"), MultiTenancySides.Tenant);
        leads.AddChild(CrmPermissions.Leads.View, L("Permission:Leads.View"));
        leads.AddChild(CrmPermissions.Leads.Create, L("Permission:Leads.Create"));
        leads.AddChild(CrmPermissions.Leads.Update, L("Permission:Leads.Update"));
        leads.AddChild(CrmPermissions.Leads.Delete, L("Permission:Leads.Delete"));
        leads.AddChild(CrmPermissions.Leads.Assign, L("Permission:Leads.Assign"));
        leads.AddChild(CrmPermissions.Leads.Qualify, L("Permission:Leads.Qualify"));
        leads.AddChild(CrmPermissions.Leads.Convert, L("Permission:Leads.Convert"));
        leads.AddChild(CrmPermissions.Leads.Disqualify, L("Permission:Leads.Disqualify"));

        var opportunities = group.AddPermission(CrmPermissions.Opportunities.Default, L("Permission:Opportunities"), MultiTenancySides.Tenant);
        opportunities.AddChild(CrmPermissions.Opportunities.View, L("Permission:Opportunities.View"));
        opportunities.AddChild(CrmPermissions.Opportunities.Create, L("Permission:Opportunities.Create"));
        opportunities.AddChild(CrmPermissions.Opportunities.Update, L("Permission:Opportunities.Update"));
        opportunities.AddChild(CrmPermissions.Opportunities.Delete, L("Permission:Opportunities.Delete"));
        opportunities.AddChild(CrmPermissions.Opportunities.ChangeStage, L("Permission:Opportunities.ChangeStage"));
        opportunities.AddChild(CrmPermissions.Opportunities.Close, L("Permission:Opportunities.Close"));
        opportunities.AddChild(CrmPermissions.Opportunities.Reopen, L("Permission:Opportunities.Reopen"));

        var pipelines = group.AddPermission(CrmPermissions.Pipelines.Default, L("Permission:Pipelines"), MultiTenancySides.Tenant);
        pipelines.AddChild(CrmPermissions.Pipelines.View, L("Permission:Pipelines.View"));
        pipelines.AddChild(CrmPermissions.Pipelines.Manage, L("Permission:Pipelines.Manage"));

        var activities = group.AddPermission(CrmPermissions.Activities.Default, L("Permission:Activities"), MultiTenancySides.Tenant);
        activities.AddChild(CrmPermissions.Activities.View, L("Permission:Activities.View"));
        activities.AddChild(CrmPermissions.Activities.Create, L("Permission:Activities.Create"));
        activities.AddChild(CrmPermissions.Activities.Update, L("Permission:Activities.Update"));
        activities.AddChild(CrmPermissions.Activities.Delete, L("Permission:Activities.Delete"));

        var quotations = group.AddPermission(CrmPermissions.Quotations.Default, L("Permission:Quotations"), MultiTenancySides.Tenant);
        quotations.AddChild(CrmPermissions.Quotations.View, L("Permission:Quotations.View"));
        quotations.AddChild(CrmPermissions.Quotations.Create, L("Permission:Quotations.Create"));
        quotations.AddChild(CrmPermissions.Quotations.Update, L("Permission:Quotations.Update"));
        quotations.AddChild(CrmPermissions.Quotations.Delete, L("Permission:Quotations.Delete"));
        quotations.AddChild(CrmPermissions.Quotations.Approve, L("Permission:Quotations.Approve"));
        quotations.AddChild(CrmPermissions.Quotations.Send, L("Permission:Quotations.Send"));

        var organizations = group.AddPermission(CrmPermissions.Organizations.Default, L("Permission:Organizations"), MultiTenancySides.Tenant);
        organizations.AddChild(CrmPermissions.Organizations.View, L("Permission:Organizations.View"));
        organizations.AddChild(CrmPermissions.Organizations.Manage, L("Permission:Organizations.Manage"));

        var intelligence = group.AddPermission(CrmPermissions.Intelligence.Default, L("Permission:Intelligence"), MultiTenancySides.Tenant);
        intelligence.AddChild(CrmPermissions.Intelligence.UseCopilot, L("Permission:Intelligence.UseCopilot"));
        intelligence.AddChild(CrmPermissions.Intelligence.ViewRecommendations, L("Permission:Intelligence.ViewRecommendations"));
        intelligence.AddChild(CrmPermissions.Intelligence.ManageConfiguration, L("Permission:Intelligence.ManageConfiguration"));

        var analytics = group.AddPermission(CrmPermissions.Analytics.Default, L("Permission:Analytics"), MultiTenancySides.Tenant);
        analytics.AddChild(CrmPermissions.Analytics.View, L("Permission:Analytics.View"));
        analytics.AddChild(CrmPermissions.Analytics.Export, L("Permission:Analytics.Export"));

        var subscriptions = group.AddPermission(CrmPermissions.Subscriptions.Default, L("Permission:Subscriptions"), MultiTenancySides.Tenant);
        subscriptions.AddChild(CrmPermissions.Subscriptions.View, L("Permission:Subscriptions.View"));
        subscriptions.AddChild(CrmPermissions.Subscriptions.Manage, L("Permission:Subscriptions.Manage"));

        var imports = group.AddPermission(CrmPermissions.Imports.Default, L("Permission:Imports"), MultiTenancySides.Tenant);
        imports.AddChild(CrmPermissions.Imports.Execute, L("Permission:Imports.Execute"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CrmResource>(name);
    }
}
