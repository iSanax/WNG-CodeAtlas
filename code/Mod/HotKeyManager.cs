using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace WNG_CodeAtlas;

public class HotKeyManager
{
    private readonly ICoreClientAPI capi;
    private readonly CodeCollector collector;

    public HotKeyManager(ICoreClientAPI api)
    {
        this.capi = api;
        this.collector = new CodeCollector(api);
    }

    public void Register()
    {
        capi.Input.RegisterHotKey("WNG_V", Lang.Get("WNG V"), GlKeys.V, HotkeyType.GUIOrOtherControls);
        capi.Input.SetHotKeyHandler("WNG_V", Action);

        capi.Input.RegisterHotKey("WNG_E", Lang.Get("WNG E"), GlKeys.E, HotkeyType.GUIOrOtherControls);
        capi.Input.SetHotKeyHandler("WNG_E", Action);

        capi.Input.RegisterHotKey("WNG_M", Lang.Get("WNG M"), GlKeys.M, HotkeyType.GUIOrOtherControls);
        capi.Input.SetHotKeyHandler("WNG_M", Action);

        capi.Input.RegisterHotKey("WNG_H", Lang.Get("WNG H"), GlKeys.H, HotkeyType.GUIOrOtherControls);
        capi.Input.SetHotKeyHandler("WNG_H", Action);

        capi.Input.RegisterHotKey("WNG_LEFT", "WNG Left Mouse", (GlKeys)(KeyCombination.MouseStart + (int)EnumMouseButton.Left), HotkeyType.MouseControls);
        capi.Input.SetHotKeyHandler("WNG_LEFT", Action);

        capi.Input.RegisterHotKey("WNG_RIGHT", "WNG Right Mouse", (GlKeys)(KeyCombination.MouseStart + (int)EnumMouseButton.Right), HotkeyType.GUIOrOtherControls);
        capi.Input.SetHotKeyHandler("WNG_RIGHT", Action);
    }

    private bool Action(KeyCombination comb)
    {
        var player = capi.World.Player;

        if (player == null)
            return true;

        var entitySelection = player.CurrentEntitySelection;

        if (entitySelection?.Entity != null)
        {
            var entity = entitySelection.Entity;
            bool added = collector.AddEntityCode(
                 entity.Code.ToString()
             );

            //capi.ShowChatMessage($"Code: {entity.Code}");
            //capi.ShowChatMessage($"Name: {entity.GetName()}");
            //capi.ShowChatMessage($"Class: {entity.GetType().FullName}");
            //capi.ShowChatMessage($"Class Name: {entity.Class}");

            return true;
        }

        var blockSelection = player.CurrentBlockSelection;

        if (blockSelection?.Block != null)
        {
            var block = blockSelection.Block;
            var position = blockSelection.Position;
            bool added = collector.AddBlockCode(
                block.Code.ToString()
            );

            //capi.ShowChatMessage($"Code: {block.Code}");
            //capi.ShowChatMessage($"Name: {block.GetPlacedBlockName(capi.World, position)}");
            //capi.ShowChatMessage($"Material: {block.BlockMaterial}");

            return true;
        }

        capi.ShowChatMessage("[WNG] Nie patrzysz na żaden obiekt.");

        return true;
    }
}