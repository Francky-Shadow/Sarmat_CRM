namespace Sarmat.Crm.Features;

/// <summary>
/// Feature flags controlled per subscription plan (ABP Feature Management).
/// Prices and plan limits must not be hard-coded in domain rules — load from configuration/DB.
/// </summary>
public static class CrmFeatures
{
    public const string GroupName = "Crm.Features";

    public const string AiCopilot = GroupName + ".AiCopilot";
    public const string AiLeadScoring = GroupName + ".AiLeadScoring";
    public const string WhatsAppIntegration = GroupName + ".WhatsAppIntegration";
    public const string AdvancedAnalytics = GroupName + ".AdvancedAnalytics";
    public const string WorkflowAutomation = GroupName + ".WorkflowAutomation";
    public const string MultiBranch = GroupName + ".MultiBranch";
    public const string CustomFields = GroupName + ".CustomFields";
    public const string ApiAccess = GroupName + ".ApiAccess";
    public const string DocumentGeneration = GroupName + ".DocumentGeneration";

    public static class Limits
    {
        public const string MaxUsers = GroupName + ".MaxUsers";
        public const string MaxBranches = GroupName + ".MaxBranches";
        public const string MaxContacts = GroupName + ".MaxContacts";
        public const string MaxStorageBytes = GroupName + ".MaxStorageBytes";
        public const string MaxAiRequests = GroupName + ".MaxAiRequests";
        public const string MaxAiTokens = GroupName + ".MaxAiTokens";
        public const string MaxWorkflowExecutions = GroupName + ".MaxWorkflowExecutions";
        public const string MaxMonthlyMessages = GroupName + ".MaxMonthlyMessages";
        public const string MaxApiRequests = GroupName + ".MaxApiRequests";
    }
}
