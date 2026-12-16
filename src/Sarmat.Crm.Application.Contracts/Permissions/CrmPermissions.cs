namespace Sarmat.Crm.Permissions;

/// <summary>
/// Granular CRM permission names. Prefer these over hard-coded role names.
/// </summary>
public static class CrmPermissions
{
    public const string GroupName = "Crm";

    public static class Customers
    {
        public const string Default = GroupName + ".Customers";
        public const string View = Default + ".View";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
        public const string Merge = Default + ".Merge";
    }

    public static class Contacts
    {
        public const string Default = GroupName + ".Contacts";
        public const string View = Default + ".View";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
    }

    public static class Leads
    {
        public const string Default = GroupName + ".Leads";
        public const string View = Default + ".View";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
        public const string Assign = Default + ".Assign";
        public const string Qualify = Default + ".Qualify";
        public const string Convert = Default + ".Convert";
        public const string Disqualify = Default + ".Disqualify";
    }

    public static class Opportunities
    {
        public const string Default = GroupName + ".Opportunities";
        public const string View = Default + ".View";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
        public const string ChangeStage = Default + ".ChangeStage";
        public const string Close = Default + ".Close";
        public const string Reopen = Default + ".Reopen";
    }

    public static class Pipelines
    {
        public const string Default = GroupName + ".Pipelines";
        public const string View = Default + ".View";
        public const string Manage = Default + ".Manage";
    }

    public static class Activities
    {
        public const string Default = GroupName + ".Activities";
        public const string View = Default + ".View";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
    }

    public static class Quotations
    {
        public const string Default = GroupName + ".Quotations";
        public const string View = Default + ".View";
        public const string Create = Default + ".Create";
        public const string Update = Default + ".Update";
        public const string Delete = Default + ".Delete";
        public const string Approve = Default + ".Approve";
        public const string Send = Default + ".Send";
    }

    public static class Organizations
    {
        public const string Default = GroupName + ".Organizations";
        public const string View = Default + ".View";
        public const string Manage = Default + ".Manage";
    }

    public static class Intelligence
    {
        public const string Default = GroupName + ".Intelligence";
        public const string UseCopilot = Default + ".UseCopilot";
        public const string ViewRecommendations = Default + ".ViewRecommendations";
        public const string ManageConfiguration = Default + ".ManageConfiguration";
    }

    public static class Analytics
    {
        public const string Default = GroupName + ".Analytics";
        public const string View = Default + ".View";
        public const string Export = Default + ".Export";
    }

    public static class Subscriptions
    {
        public const string Default = GroupName + ".Subscriptions";
        public const string View = Default + ".View";
        public const string Manage = Default + ".Manage";
    }

    public static class Imports
    {
        public const string Default = GroupName + ".Imports";
        public const string Execute = Default + ".Execute";
    }
}
