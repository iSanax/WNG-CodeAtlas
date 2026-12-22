using System.Xml.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace WNG_CodeAtlas;

public static class Constans
{
    public static readonly Hotkey Left = new(
        hotkeyCode: "WNG_LEFT",
        name: "WNG Left Mouse",
        key: (GlKeys)(KeyCombination.MouseStart + (int)EnumMouseButton.Left)
    );

    public static readonly Hotkey Right = new(
        hotkeyCode: "WNG_RIGHT",
        name: "WNG Right Mouse",
        key: (GlKeys)(KeyCombination.MouseStart + (int)EnumMouseButton.Right)
    );

    public class Hotkey
    {
        public string HotkeyCode { get; }
        public string Name { get; }
        public GlKeys Key { get; }

        public Hotkey(string hotkeyCode, string name, GlKeys key)
        {
            HotkeyCode = hotkeyCode;
            Name = name;
            Key = key;
        }
    }
}
