using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public enum ConfigLoadResult
{
    Missing,
    Success,
    Failed
}

public static class ConfigLoader
{
    private const string ConfigDirectoryName = "Config";
    private const string ConfigFileName = "game-config.json";

    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        MissingMemberHandling = MissingMemberHandling.Error
    };

    public static Task<string> PreloadedJson { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private static void Preload()
    {
        string path = ConfigPath;

        PreloadedJson = Task.Run(() =>
            File.Exists(path) ? File.ReadAllText(path) : null
        );
    }

    public static string ConfigDirectoryPath => Path.GetFullPath(Path.Combine(Application.dataPath, "..", ConfigDirectoryName));
    public static string ConfigPath => Path.Combine(ConfigDirectoryPath, ConfigFileName);

    public static string GetModelPath(string unitId)
    {
        return Path.Combine(ConfigDirectoryPath, "Models", $"{unitId}.glb");
    }

    public static string GetUnitIconPath(string unitId)
    {
        return Path.Combine(ConfigDirectoryPath, "Icons", "Units", $"{unitId}.png");
    }

    public static string GetGenreIconPath(string genreId)
    {
        return Path.Combine(ConfigDirectoryPath, "Icons", "Genres", $"{genreId}.png");
    }

    public static async Task<(ConfigLoadResult Result, ConfigData Config, string Error)> LoadAsync()
    {
        string path = ConfigPath;

        try
        {
            string json = await (PreloadedJson ?? Task.Run(() =>
                File.Exists(path) ? File.ReadAllText(path) : null
            ));

            if (json == null)
                return (ConfigLoadResult.Missing, null, null);

            ConfigData config = JsonConvert.DeserializeObject<ConfigData>(json, SerializerSettings);

            if (config == null)
                return (ConfigLoadResult.Failed, null, $"Config file contains no configuration data: {path}");

            return (ConfigLoadResult.Success, config, null);
        }
        catch (JsonException exception)
        {
            return (ConfigLoadResult.Failed, null, $"Failed to parse game config '{path}':\n{exception.Message}");
        }
        catch (Exception exception)
        {
            return (ConfigLoadResult.Failed, null, $"Failed to read game config '{path}':\n{exception.Message}");
        }
    }
}