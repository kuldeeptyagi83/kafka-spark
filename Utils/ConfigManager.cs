using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Utils
{
    public class ConfigManager
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger<ConfigManager>();
        private static ConfigManager _instance;
        private readonly Dictionary<string, object> _config;

        private ConfigManager()
        {
            try
            {
                // Ensure environment variables are loaded first
                EnvironmentConfigManager.LoadEnvironmentVariables();
                
                var deserializer = new DeserializerBuilder()
                    .WithNamingConvention(CamelCaseNamingConvention.Instance)
                    .Build();

                string configFile = GetConfigFilePath();
                _logger.LogInformation("Loading configuration from: {ConfigFile}", configFile);
                
                using var reader = new StreamReader(configFile);
                _config = deserializer.Deserialize<Dictionary<string, object>>(reader);
                _logger.LogInformation("Configuration loaded successfully from {ConfigFile}", configFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load configuration file");
                throw new Exception("Failed to load configuration file", ex);
            }
        }

        private string GetConfigFilePath()
        {
            // 1. Check for explicit config file specification via environment variable or .env file
            string? explicitConfigFile = GetTestConfigFile();
            if (!string.IsNullOrEmpty(explicitConfigFile))
            {
                string explicitPath = explicitConfigFile.StartsWith("TestData/") ? explicitConfigFile : $"TestData/{explicitConfigFile}";
                if (File.Exists(explicitPath))
                {
                    _logger.LogInformation("Using explicitly specified config file: {ConfigFile}", explicitPath);
                    return explicitPath;
                }
                else
                {
                    _logger.LogWarning("Explicitly specified config file not found: {ConfigFile}", explicitPath);
                }
            }
            
            throw new FileNotFoundException($"No configuration file found. Tried: '{explicitConfigFile}'");
        }

        private string? GetTestConfigFile()
        {
            // First check environment variable (highest priority)
            string? envVar = Environment.GetEnvironmentVariable("TEST_CONFIG_FILE");
            if (!string.IsNullOrEmpty(envVar))
            {
                _logger.LogInformation("TEST_CONFIG_FILE found in environment variable: {ConfigFile}", envVar);
                return envVar;
            }

            // Then check .env file
            string envFilePath = ".env";
            if (File.Exists(envFilePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(envFilePath);
                    foreach (string line in lines)
                    {
                        string trimmedLine = line.Trim();
                        if (trimmedLine.StartsWith("TEST_CONFIG_FILE=") && !trimmedLine.StartsWith("#"))
                        {
                            string value = trimmedLine.Substring("TEST_CONFIG_FILE=".Length).Trim();
                            if (!string.IsNullOrEmpty(value))
                            {
                                _logger.LogInformation("TEST_CONFIG_FILE found in .env file: {ConfigFile}", value);
                                return value;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error reading .env file for TEST_CONFIG_FILE");
                }
            }

            return null;
        }

        public static ConfigManager Instance => _instance ??= new ConfigManager();

        public string? GetProperty(string key, string? defaultValue = null)
        {
            try
            {
                // Handle nested keys like "Default.AdminPin" or "Bluetooth.TerminalName"
                string[] parts = key.Split('.');
                
                if (parts.Length == 1)
                {
                    if (_config.TryGetValue(parts[0], out var value))
                    {
                        return ExpandEnvironmentVariables(value?.ToString()) ?? defaultValue;
                    }
                    return defaultValue;
                }
                
                // Handle nested properties - navigate through the hierarchy
                object current = _config;
                
                for (int i = 0; i < parts.Length; i++)
                {
                    if (current is Dictionary<object, object> dict)
                    {
                        // Try the exact key first
                        if (dict.TryGetValue(parts[i], out var value))
                        {
                            current = value;
                        }
                        // Try with underscore conversion (for YAML naming convention)
                        else if (dict.TryGetValue(parts[i].Replace("_", "_"), out value))
                        {
                            current = value;
                        }
                        else
                        {
                            return defaultValue;
                        }
                    }
                    else if (current is Dictionary<string, object> stringDict)
                    {
                        // Try the exact key first
                        if (stringDict.TryGetValue(parts[i], out var value))
                        {
                            current = value;
                        }
                        else
                        {
                            return defaultValue;
                        }
                    }
                    else
                    {
                        return defaultValue;
                    }
                }
                
                return ExpandEnvironmentVariables(current?.ToString()) ?? defaultValue;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error getting property {Key}", key);
                return defaultValue;
            }
        }

        private string? ExpandEnvironmentVariables(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            // Replace ${VARIABLE_NAME} with environment variable values
            var result = value;
            var regex = new System.Text.RegularExpressions.Regex(@"\$\{([^}]+)\}");
            var matches = regex.Matches(value);

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                var variableName = match.Groups[1].Value;
                var environmentValue = Environment.GetEnvironmentVariable(variableName);
                
                if (!string.IsNullOrEmpty(environmentValue))
                {
                    result = result.Replace(match.Value, environmentValue);
                    _logger.LogDebug("Expanded environment variable {Variable} in config value", variableName);
                }
                else
                {
                    _logger.LogWarning("Environment variable {Variable} not found, keeping placeholder", variableName);
                }
            }

            return result;
        }

        public int GetIntProperty(string key, int defaultValue = 0)
        {
            string? value = GetProperty(key);
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return defaultValue;
        }

        public bool GetBoolProperty(string key, bool defaultValue = false)
        {
            string? value = GetProperty(key);
            if (bool.TryParse(value, out bool result))
            {
                return result;
            }
            return defaultValue;
        }
    }
}
