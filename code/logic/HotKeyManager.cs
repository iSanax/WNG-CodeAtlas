using Vintagestory.API.Client;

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
            capi.Input.RegisterHotKey(hotkey.HotkeyCode, hotkey.Name, hotkey.Key, HotkeyType.GUIOrOtherControls);
            capi.Input.SetHotKeyHandler(hotkey.HotkeyCode, Action);
        }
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
                 entity.Code.ToString(),
                 entity.Properties.Variant
             );

            if (ConfigManager.Get.isDebug) {
                capi.ShowChatMessage($"");
                capi.ShowChatMessage($"Name: {entity.GetName()}");
                capi.ShowChatMessage($"Code: " + entity.Code);

                capi.ShowChatMessage(entity.GetType().FullName);
                foreach (var variant in entity.Properties.Variant)
                {
                    capi.ShowChatMessage(
                        $"Variant: {variant.Key} = {variant.Value}"
                    );
                }
            }

            return true;
        }

        var blockSelection = player.CurrentBlockSelection;

        if (blockSelection?.Block != null)
        {
            var block = blockSelection.Block;
            var position = blockSelection.Position;

            bool added = collector.AddBlockCode(
                block.Code.ToString(),
                block.Variant
            );

            if (ConfigManager.Get.isDebug)
            {
                capi.ShowChatMessage($"");
                capi.ShowChatMessage($"Name: {block.GetPlacedBlockName(capi.World, blockSelection.Position)}");
                capi.ShowChatMessage($"Code: {block.Code}");
                capi.ShowChatMessage($"Material: {block.BlockMaterial}");

                capi.ShowChatMessage(block.GetType().FullName);
                foreach (var variant in block.Variant)
                {
                    capi.ShowChatMessage(
                        $"Variant: {variant.Key} = {variant.Value}"
                    );
                }
            }

            return true;
        }

        return true;
    }
}