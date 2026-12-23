using Vintagestory.API.Common;

namespace WNG_CodeAtlas;

public class ConfigManager
{
    public static Config Get { get; private set; } = new();
    private const string configFile = "WNG CodeAtlas/config.json";

    public static void Load(ICoreAPI api)
    {
        try
        {
            Get = api.LoadModConfig<Config>(configFile) ?? new Config();
            Save(api);
        }
        catch (Exception ex)
        {
            api.Logger.Error($"[CodeAtlas] Failed to load config: {ex}");
            Get = new Config();
            Save(api);
        }
    }
    public static void Save(ICoreAPI api)
    {
        api.StoreModConfig(Get, configFile);
    }

    public static void ToggleDebug(ICoreAPI api)
    {
        Get.isDebug = !Get.isDebug;
        Save(api);
    }

    public static void ResetSettingsToDefaults(ICoreAPI api)
    {
        Get = new Config();
        Save(api);
    }
}
