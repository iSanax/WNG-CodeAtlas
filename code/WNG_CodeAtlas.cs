using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace WNG_CodeAtlas;

public class WNG_CodeAtlas : ModSystem
{
    public const string HarmonyID = "WNG_Test";
    private Harmony? harmony;

    public override void StartClientSide(ICoreClientAPI api)
    {
        harmony = new Harmony(HarmonyID);
        harmony.UnpatchAll(HarmonyID);

        try
        {
            harmony.PatchAll(typeof(WNG_CodeAtlas).Assembly);
        }
        catch
        {
            harmony.UnpatchAll(HarmonyID);
            harmony = null;
            throw;
        }

        var hotkeyHandler = new HotKeyManager(api);
        hotkeyHandler.Register();
    }

    public override void Dispose()
    {
        try
        {
            harmony?.UnpatchAll(HarmonyID);
        }
        finally
        {
            harmony = null;
            base.Dispose();
        }
    }
}