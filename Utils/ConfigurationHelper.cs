using System;
using DotNetEnv;
using YamlDotNet.RepresentationModel;

namespace DispatchSoapApiClient.Utils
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
         /// <summary>
        /// Get a connection string by key from the config.yaml
        /// </summary>
        public static string GetConnectionString(string yamlPath, string key)
        {
            var yaml = new YamlStream();
            using (var reader = new StreamReader(yamlPath))
            {
                yaml.Load(reader);
            }

            var root = (YamlMappingNode)yaml.Documents[0].RootNode;
            if (!root.Children.TryGetValue(new YamlScalarNode("connectionStrings"), out var connNode))
                throw new KeyNotFoundException("connectionStrings section not found in YAML.");

            var connections = (YamlMappingNode)connNode;
            if (!connections.Children.TryGetValue(new YamlScalarNode(key), out var valueNode))
                throw new KeyNotFoundException($"Connection string '{key}' not found in YAML.");

            return valueNode.ToString();
        }

        /// <summary>
        /// Get fleetID from the Setup section
        /// </summary>
        public static int GetFleetID(string yamlPath)
        {
            var yaml = new YamlStream();
            using (var reader = new StreamReader(yamlPath))
            {
                yaml.Load(reader);
            }

            var root = (YamlMappingNode)yaml.Documents[0].RootNode;
            if (!root.Children.TryGetValue(new YamlScalarNode("Setup"), out var setupNode))
                throw new KeyNotFoundException("Setup section not found in YAML.");

            var setupMapping = (YamlMappingNode)setupNode;
            if (!setupMapping.Children.TryGetValue(new YamlScalarNode("fleetID"), out var fleetNode))
                throw new KeyNotFoundException("fleetID not found in Setup section of YAML.");

            return int.Parse(fleetNode.ToString());
        }
    
    }
}
