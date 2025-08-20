namespace MTIDriverAppTestAutomation.Utils
{
    public static class APIConstants
    {
        // Environment-specific WebTelOps file paths
        public static string BEARER_TOKEN_WEBTELOPS_FILE_PATH => 
            $"../webtelops_{ConfigurationHelper.GetWebTelOpsEnvironment().ToLower()}_bearer_token_info.json";
        
        public static string AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH => 
            $"../webtelops_{ConfigurationHelper.GetWebTelOpsEnvironment().ToLower()}_auth_storage_state.json";
        
        // Non-environment specific constants
        public const string AUTH_STORAGE_STATE_CNP_FILE_PATH = "../cnp_auth_storage_state.json";
    }
}
