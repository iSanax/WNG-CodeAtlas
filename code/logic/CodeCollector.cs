using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace WNG_CodeAtlas;

public class CodeCollector
{
    private readonly string entitiesFile;
    private readonly string blocksFile;

    private readonly HashSet<string> entities =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    private readonly HashSet<string> blocks =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public CodeCollector(ICoreClientAPI api)
    {
        string saveId = api.World.SavegameIdentifier;

        string folder = Path.Combine(
            api.GetOrCreateDataPath("ModData"),
            "WNG CodeAtlas"
        );

        Directory.CreateDirectory(folder);

        entitiesFile = Path.Combine(folder, "entities.txt");
        blocksFile = Path.Combine(folder, "blocks.txt");

        LoadExisting(entitiesFile, entities);
        LoadExisting(blocksFile, blocks);
    }

    public bool AddEntityCode(string code, Vintagestory.API.Datastructures.OrderedDictionary<string, string> variants)
    {
        return AddCode(
            $"{code} [ {string.Join(", ", variants.Select(v => $"{v.Key} = {v.Value}"))} ]",
            entities, 
            entitiesFile
        );
    }

    public bool AddBlockCode(string code, Vintagestory.API.Util.RelaxedReadOnlyDictionary<string, string> variants)
    {
        return AddCode(
            $"{code} [ {string.Join(", ", variants.Select(v => $"{v.Key} = {v.Value}"))} ]",
            blocks, 
            blocksFile
        );
    }

    private bool AddCode(
        string code,
        HashSet<string> collection,
        string file)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        code = code.Trim();

        if (!collection.Add(code))
            return false;

        try
        {
            string[] sorted = new string[collection.Count];
            collection.CopyTo(sorted);

            Array.Sort(
                sorted,
                StringComparer.OrdinalIgnoreCase
            );

            File.WriteAllLines(file, sorted, Encoding.UTF8);

            return true;
        }
        catch
        {
            collection.Remove(code);
            throw;
        }
    }

    private void LoadExisting(
        string file,
        HashSet<string> collection)
    {
        if (!File.Exists(file))
            return;

        foreach (string line in File.ReadAllLines(file))
        {
            if (!string.IsNullOrWhiteSpace(line))
                collection.Add(line.Trim());
        }
    }

    private string Sanitize(string value)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            value = value.Replace(c, '_');

        return value;
    }
}
