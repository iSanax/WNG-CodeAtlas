using Vintagestory.API.Client;

namespace WNG_CodeAtlas;

public class WNGHotkey
{
    public string HotkeyCode { get; }
    public string Name { get; }
    public GlKeys Key { get; }

    public WNGHotkey(string hotkeyCode, string name, GlKeys key)
    {
        HotkeyCode = hotkeyCode;
        Name = name;
        Key = key;
    }
}
