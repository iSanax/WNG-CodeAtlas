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
        var left = capi.Input.GetHotKeyByCode(Constans.Left.HotkeyCode);
        if (left != null)
        {
            left.CurrentMapping = left.DefaultMapping.Clone();
        }

        var right = capi.Input.GetHotKeyByCode(Constans.Right.HotkeyCode);
        if (right != null)
        {
            right.CurrentMapping = right.DefaultMapping.Clone();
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