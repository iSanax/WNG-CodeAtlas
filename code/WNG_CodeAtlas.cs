using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace WNG_CodeAtlas;

public class WNG_CodeAtlas : ModSystem
{
    private ICoreClientAPI capi;

    public override void StartClientSide(ICoreClientAPI api)
    {
        capi = api;

        var hotkeyHandler = new HotKeyManager(api);
        hotkeyHandler.Register();

        capi.Event.LevelFinalize += ResetHotkeys;
    }

    private void ResetHotkeys()
    {
        foreach (var hotkey in Constans.GetHotkeys())
        {
            var registeredHotkey = capi.Input.GetHotKeyByCode(hotkey.HotkeyCode);

            if (registeredHotkey != null)
            {
                registeredHotkey.CurrentMapping = registeredHotkey.DefaultMapping.Clone();
            }
        }
    }

    public override void Dispose()
    {
        if (capi != null)
        {
            capi.Event.LevelFinalize -= ResetHotkeys;
        }

        base.Dispose();
    }
}