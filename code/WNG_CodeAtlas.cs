using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace WNG_CodeAtlas;

public class WNG_CodeAtlas : ModSystem
{
    private ICoreClientAPI capi;

    public override void StartClientSide(ICoreClientAPI api)
    {
        ConfigManager.Load(api);
        capi = api;

        var hotkeyHandler = new HotKeyManager(api);
        hotkeyHandler.Register();
        ChatCommands();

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

    //  /wmg-debug
    private void ChatCommands()
    {
        capi.ChatCommands.Create("wmg")
            .WithDescription("Toggle debug mode")
            .RequiresPrivilege(Privilege.controlserver)
            .HandleWith(args =>
            {
                ConfigManager.Get.isDebug = !ConfigManager.Get.isDebug;

                return TextCommandResult.Success(
                    $"Debug mode: {(ConfigManager.Get.isDebug ? "ON" : "OFF")}"
                );
            });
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