using System;
using DotNetEnv;

public static class ConfigurationHelper
{
    static ConfigurationHelper()
    {
        // Load environment variables from .env file
        Env.Load();
    }

    public static string GetBaseUrl()
    {
        var baseUrl = Environment.GetEnvironmentVariable("BASE_URL");
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("BASE_URL environment variable is required but not set. Please configure it in your .env file or environment variables.");
        }
        return baseUrl;
    }

    public static string GetUsername()
    {
        var username = Environment.GetEnvironmentVariable("USERNAME");
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new InvalidOperationException("USERNAME environment variable is required but not set. Please configure it in your .env file or environment variables.");
        }
        return username;
    }

    public static string GetPassword()
    {
        var password = Environment.GetEnvironmentVariable("PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("PASSWORD environment variable is required but not set. Please configure it in your .env file or environment variables.");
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
        var baseUrl = Environment.GetEnvironmentVariable("BASE_URL_13CABS");
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("BASE_URL_13CABS environment variable is required but not set. Please configure it in your .env file or environment variables.");
        }
        return baseUrl;
    }

    public static string GetUsername13Cabs()
    {
        var username = Environment.GetEnvironmentVariable("USERNAME_13CABS");
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new InvalidOperationException("USERNAME_13CABS environment variable is required but not set. Please configure it in your .env file or environment variables.");
        }
        return username;
    }

    public static string GetPassword13Cabs()
    {
        var password = Environment.GetEnvironmentVariable("PASSWORD_13CABS");
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("PASSWORD_13CABS environment variable is required but not set. Please configure it in your .env file or environment variables.");
        }
        return password;
    }

    public static string GetApiBaseUrl13Cabs()
    {
        var apiBaseUrl = Environment.GetEnvironmentVariable("API_BASE_URL_13CABS");
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            throw new InvalidOperationException("API_BASE_URL_13CABS environment variable is required but not set. Please configure it in your .env file or environment variables.");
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


}
