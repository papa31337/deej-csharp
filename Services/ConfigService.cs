using System;
using System.IO;
using Deej.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Deej.Services
{
    public class ConfigService
    {
        private const string CONFIG_FILENAME = "config.yaml";
        private string configPath;
        
        public DeejConfig Config { get; private set; }

        public ConfigService()
        {
            configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CONFIG_FILENAME);
            LoadConfig();
        }

        private void LoadConfig()
        {
            if (!File.Exists(configPath))
            {
                CreateDefaultConfig();
            }

            var yaml = File.ReadAllText(configPath);
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(UnderscoredNamingConvention.Instance)
                .Build();

            Config = deserializer.Deserialize<DeejConfig>(yaml);
        }

        public void Reload()
        {
            LoadConfig();
        }

        private void CreateDefaultConfig()
        {
            var defaultConfig = new DeejConfig
            {
                ComPort = "COM4",
                BaudRate = 9600,
                InvertSliders = false,
                NoiseReduction = "default"
            };

            defaultConfig.SliderMapping[0] = "master";
            defaultConfig.SliderMapping[1] = "chrome.exe";
            defaultConfig.SliderMapping[2] = "spotify.exe";
            defaultConfig.SliderMapping[3] = new System.Collections.Generic.List<string> 
            { 
                "discord.exe", 
                "slack.exe" 
            };
            defaultConfig.SliderMapping[4] = "deej.unmapped";

            var serializer = new SerializerBuilder()
                .WithNamingConvention(UnderscoredNamingConvention.Instance)
                .Build();

            var yaml = serializer.Serialize(defaultConfig);
            File.WriteAllText(configPath, yaml);
        }
    }
}