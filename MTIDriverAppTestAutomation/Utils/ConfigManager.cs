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
                var deserializer = new DeserializerBuilder()
                    .WithNamingConvention(CamelCaseNamingConvention.Instance)
                    .Build();
                    
                using var reader = new StreamReader("TestData/config.yaml");
                _config = deserializer.Deserialize<Dictionary<string, object>>(reader);
                _logger.LogInformation("Configuration loaded successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load config.yaml");
                throw new Exception("Failed to load config.yaml", ex);
            }
        }
        
        public static ConfigManager Instance => _instance ??= new ConfigManager();
        
        public string? GetProperty(string key, string? defaultValue = null)
        {
            try
            {
                // Handle nested keys like "appium.server_ip" or "bluetooth.terminal.name"
                string[] parts = key.Split('.');
                
                if (parts.Length == 1)
                {
                    if (_config.TryGetValue(parts[0], out var value))
                    {
                        return value?.ToString() ?? defaultValue;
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
                
                return current?.ToString() ?? defaultValue;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error getting property {Key}", key);
                return defaultValue;
            }
        }
        
        public int GetIntProperty(string key, int defaultValue = 0)
        {
            string value = GetProperty(key);
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return defaultValue;
        }
        
        public bool GetBoolProperty(string key, bool defaultValue = false)
        {
            string value = GetProperty(key);
            if (bool.TryParse(value, out bool result))
            {
                return result;
            }
            return defaultValue;
        }
    }
}
