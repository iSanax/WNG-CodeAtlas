using System.Reflection;
using System.Xml.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace WNG_CodeAtlas;

public static class Constans
{
    public static readonly WNGHotkey MouseLeft = new(
        hotkeyCode: "WNG_LEFT",
        name: "WNG Left Mouse",
        key: (GlKeys)(KeyCombination.MouseStart + (int)EnumMouseButton.Left)
    );

    public static readonly WNGHotkey MouseRight = new(
        hotkeyCode: "WNG_RIGHT",
        name: "WNG Right Mouse",
        key: (GlKeys)(KeyCombination.MouseStart + (int)EnumMouseButton.Right)
    );

    public static IEnumerable<WNGHotkey> GetHotkeys()
    {
        return typeof(Constans)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(WNGHotkey))
            .Select(f => (WNGHotkey)f.GetValue(null)!);
    }
}