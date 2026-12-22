using Vintagestory.API.Client;
using Vintagestory.API.Common;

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
        foreach (var hotkey in Constans.GetHotkeys())
        {
            CreateHotKey(hotkey);
        }
    }

    private void CreateHotKey(WNGHotkey hotKey)
    {
        capi.Input.RegisterHotKey(hotKey.HotkeyCode, hotKey.Name, hotKey.Key, HotkeyType.GUIOrOtherControls);
        capi.Input.SetHotKeyHandler(hotKey.HotkeyCode, Action);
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

        return true;
    }
}