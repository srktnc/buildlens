using System.Globalization;
using System.Text.RegularExpressions;

public record Item(string Path, string Group, long Bytes, long Previous);
public record Build(bool Compared, Item[] Items);

public static class BuildReader
{
    // Unity prints rounded binary units, so comparisons are approximate.
    private static readonly Regex Line = new(
        @"^\s*(\d+(?:[.,]\d+)?)\s*([kmgt]?i?b|bytes?)\s+(?:<?\s*[\d.,]+\s*%\s+)?(.+?)\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    public static Dictionary<string, long> Parse(IEnumerable<string> lines)
    {
        var sizes = new Dictionary<string, long>(StringComparer.Ordinal);
        bool header = false, done = false;
        foreach (var line in lines)
        {
            if (line.Contains("Used Assets and files", StringComparison.OrdinalIgnoreCase))
            {
                sizes.Clear(); header = true; done = false; continue;
            }
            if (done || string.IsNullOrWhiteSpace(line)) continue;
            var match = Line.Match(line);
            if (!match.Success)
            {
                if (header && sizes.Count > 0) done = true;
                continue;
            }
            string name = match.Groups[3].Value.Replace('\\', '/');
            if (!header && !name.StartsWith("Assets/", StringComparison.Ordinal) && !name.StartsWith("Packages/", StringComparison.Ordinal)) continue;
            var amount = decimal.Parse(match.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
            long scale = char.ToLowerInvariant(match.Groups[2].Value[0]) switch
            {
                'k' => 1L << 10,
                'm' => 1L << 20,
                'g' => 1L << 30,
                't' => 1L << 40,
                _ => 1
            };
            sizes[name] = checked(sizes.GetValueOrDefault(name) + (long)Math.Round(amount * scale, MidpointRounding.AwayFromZero));
        }
        if (sizes.Count == 0) throw new InvalidDataException("No Unity asset rows found in the last build. See examples/current.log.");
        return sizes;
    }
    public static string Group(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".png" or ".jpg" or ".jpeg" or ".tga" or ".tif" or ".exr" or ".psd" or ".dds" => "Textures",
        ".wav" or ".ogg" or ".mp3" or ".aiff" => "Audio",
        ".fbx" or ".obj" or ".blend" or ".mesh" => "Meshes",
        ".shader" or ".shadergraph" or ".compute" or ".hlsl" => "Shaders",
        ".unity" => "Scenes",
        _ => "Other"
    };
    public static Build Compare(Dictionary<string, long> current, Dictionary<string, long>? before = null)
    {
        var all = new SortedSet<string>(current.Keys, StringComparer.Ordinal);
        if (before != null) all.UnionWith(before.Keys);
        return new(before != null, all.Select(k => new Item(k, Group(k), current.GetValueOrDefault(k), before?.GetValueOrDefault(k) ?? 0)).OrderByDescending(r => r.Bytes).ToArray());
    }
}
