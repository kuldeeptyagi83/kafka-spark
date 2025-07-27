using System;
using DotNetEnv;

namespace SoapApiClient.Utils
{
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
    }
}
