using System;
using System.IO;
using System.Linq;
using DotNetEnv;

namespace MTIDriverAppTestAutomation.Utils
{
    public static class EnvironmentConfigManager
    {
        static EnvironmentConfigManager()
        {
            // Load environment variables from .env file
            LoadEnvironmentFile();
        }
        private static void LoadEnvironmentFile()
        {
            // Try to load .env from current directory first
            if (File.Exists(".env"))
            {
                Env.Load();
                return;
            }

            // If not found, try to find .env file by traversing up the directory tree
            var currentDir = Directory.GetCurrentDirectory();
            var projectRoot = FindProjectRoot(currentDir);

            if (projectRoot != null)
            {
                var envPath = Path.Combine(projectRoot, ".env");
                if (File.Exists(envPath))
                {
                    Env.Load(envPath);
                    return;
                }
                else
                {
                    throw new FileNotFoundException("Could not find .env file. Please make sure this file is under root folder look for sample .env-example file");
                }
            }

            throw new FileNotFoundException("Could not find .env file. Please make sure this file is under root folder look for sample .env-example file");
        }

        private static string FindProjectRoot(string startPath)
        {
            var currentDir = new DirectoryInfo(startPath);

            while (currentDir != null)
            {
                // Look for project file or .env file to identify project root
                if (currentDir.GetFiles("*.csproj").Any() ||
                    currentDir.GetFiles(".env").Any())
                {
                    return currentDir.FullName;
                }
                currentDir = currentDir.Parent;
            }

            return null;
        }

        public static string GetSoapApiBaseUrl()
        {
            var baseUrl = Environment.GetEnvironmentVariable("SOAP_API_BASE_URL");
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new InvalidOperationException("SOAP_API_BASE_URL environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return baseUrl;
        }

        public static string GetSoapApiUsername()
        {
            var username = Environment.GetEnvironmentVariable("SOAP_API_USERNAME");
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new InvalidOperationException("SOAP_API_USERNAME environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return username;
        }

        public static string GetSoapApiPassword()
        {
            var password = Environment.GetEnvironmentVariable("SOAP_API_PASSWORD");
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("SOAP_API_PASSWORD environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return password;
        }

        public static void LoadEnvironmentVariables()
        {
            // Explicitly load .env file if needed
            Env.Load();
        }

        public static string GetBaseUrl13Cabs()
        {
            var baseUrl = Environment.GetEnvironmentVariable("THIRTEEN_CABS_BASE_URL");
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new InvalidOperationException("THIRTEEN_CABS_BASE_URL environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return baseUrl;
        }

        public static string GetUsername13Cabs()
        {
            var username = Environment.GetEnvironmentVariable("THIRTEEN_CABS_USERNAME");
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new InvalidOperationException("THIRTEEN_CABS_USERNAME environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return username;
        }

        public static string GetPassword13Cabs()
        {
            var password = Environment.GetEnvironmentVariable("THIRTEEN_CABS_PASSWORD");
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("THIRTEEN_CABS_PASSWORD environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return password;
        }

        public static string GetApiBaseUrl13Cabs()
        {
            var apiBaseUrl = Environment.GetEnvironmentVariable("THIRTEEN_CABS_API_BASE_URL");
            if (string.IsNullOrWhiteSpace(apiBaseUrl))
            {
                throw new InvalidOperationException("THIRTEEN_CABS_API_BASE_URL environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return apiBaseUrl;
        }

        public static string GetWebTelOpsBaseUrl()
        {
            var environment = GetWebTelOpsEnvironment();
            var baseUrl = Environment.GetEnvironmentVariable($"WEB_TELOPS_{environment}_BASE_URL");
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new InvalidOperationException($"WEB_TELOPS_{environment}_BASE_URL environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return baseUrl;
        }

        public static string GetWebTelOpsApiBaseUrl()
        {
            var environment = GetWebTelOpsEnvironment();
            var apiBaseUrl = Environment.GetEnvironmentVariable($"WEB_TELOPS_{environment}_API_BASE_URL");
            if (string.IsNullOrWhiteSpace(apiBaseUrl))
            {
                throw new InvalidOperationException($"WEB_TELOPS_{environment}_API_BASE_URL environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return apiBaseUrl;
        }

        public static string GetWebTelOpsEnvironment()
        {
            var environment = Environment.GetEnvironmentVariable("DEFAULT_WEB_TELOPS_ENV");
            if (string.IsNullOrWhiteSpace(environment))
            {
                return "STAGING"; // Default to STAGING if not set
            }
            return environment.ToUpper();
        }

        public static string GetWebTelOpsTenantId()
        {
            var environment = GetWebTelOpsEnvironment();
            var tenantId = Environment.GetEnvironmentVariable($"WEB_TELOPS_{environment}_TENANT_ID");
            if (string.IsNullOrWhiteSpace(tenantId))
            {
                throw new InvalidOperationException($"WEB_TELOPS_{environment}_TENANT_ID environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return tenantId;
        }

        public static string GetWebTelOpsSubscriptionKey()
        {
            var environment = GetWebTelOpsEnvironment();
            var subscriptionKey = Environment.GetEnvironmentVariable($"WEB_TELOPS_{environment}_SUBSCRIPTION_KEY");
            if (string.IsNullOrWhiteSpace(subscriptionKey))
            {
                throw new InvalidOperationException($"WEB_TELOPS_{environment}_SUBSCRIPTION_KEY environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return subscriptionKey;
        }

        public static string GetWebTelOpsTestingTenantId()
        {
            var tenantId = Environment.GetEnvironmentVariable("WEB_TELOPS_TESTING_TENANT_ID");
            if (string.IsNullOrWhiteSpace(tenantId))
            {
                throw new InvalidOperationException("WEB_TELOPS_TESTING_TENANT_ID environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return tenantId;
        }

        public static string GetWebTelOpsStagingTenantId()
        {
            var tenantId = Environment.GetEnvironmentVariable("WEB_TELOPS_STAGING_TENANT_ID");
            if (string.IsNullOrWhiteSpace(tenantId))
            {
                throw new InvalidOperationException("WEB_TELOPS_STAGING_TENANT_ID environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return tenantId;
        }

        public static string GetWebTelOpsUsername()
        {
            var username = Environment.GetEnvironmentVariable("WEB_TELOPS_USERNAME");
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new InvalidOperationException("WEB_TELOPS_USERNAME environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return username;
        }

        public static string GetWebTelOpsPassword()
        {
            var password = Environment.GetEnvironmentVariable("WEB_TELOPS_PASSWORD");
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("WEB_TELOPS_PASSWORD environment variable is required but not set. Please configure it in your .env file or environment variables.");
            }
            return password;
        }
    }
}
