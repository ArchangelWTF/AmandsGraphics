namespace AmandsGraphics;

internal static class MapProfiles
{
    public const string Hideout = "Hideout";
    public const string Labyrinth = "Labyrinth_Scripts";
    public const string Unknown = "Unknown";

    private static readonly Dictionary<string, string> Locations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["hideout"] = Hideout,
        ["labyrinth"] = Labyrinth,
        ["laboratory"] = "Laboratory_Scripts",
        ["bigmap"] = "custom_Scripts",
        ["factory4_day"] = "Factory_Rework_Day_Scripts",
        ["factory4_night"] = "Factory_Rework_Night_Scripts",
        ["woods"] = "woods_Scripts",
        ["shoreline"] = "shoreline_scripts",
        ["rezervbase"] = "Reserve_Base_Scripts",
        ["interchange"] = "Shopping_Mall_Scripts",
        ["lighthouse"] = "Lighthouse_Scripts",
        ["tarkovstreets"] = "City_Scripts",
        ["sandbox"] = "Sandbox_Scripts",
        ["sandbox_high"] = "Sandbox_Scripts"
    };

    private static readonly Dictionary<string, string> Scenes = Locations.Values.Distinct()
        .ToDictionary(scene => scene, scene => scene, StringComparer.OrdinalIgnoreCase);

    public static string Resolve(string locationId, bool isHideout, string settingsScene, string activeScene, IEnumerable<string> loadedScenes)
    {
        if (isHideout) return Hideout;
        if (!string.IsNullOrEmpty(locationId) && Locations.TryGetValue(locationId, out var location)) return location;
        if (TryScene(settingsScene, out var scene) && (scene != Hideout || string.IsNullOrEmpty(locationId))) return scene;
        if (TryScene(activeScene, out scene) && (scene != Hideout || string.IsNullOrEmpty(locationId))) return scene;

        // Labyrinth and Labs can leave the active scene empty, so check the loaded map scenes.
        // Give up if two different map scenes are loaded during a transition.
        var candidates = loadedScenes.Select(name => TryScene(name, out var candidate) ? candidate : Unknown)
            .Where(candidate => candidate != Unknown && candidate != Hideout).Distinct().ToArray();
        return candidates.Length == 1 ? candidates[0] : Unknown;
    }

    private static bool TryScene(string name, out string scene)
    {
        scene = Unknown;
        if (string.IsNullOrEmpty(name)) return false;
        if (name.Equals("Factory_Day", StringComparison.OrdinalIgnoreCase)) { scene = "Factory_Rework_Day_Scripts"; return true; }
        if (name.Equals("Factory_Night", StringComparison.OrdinalIgnoreCase)) { scene = "Factory_Rework_Night_Scripts"; return true; }
        return Scenes.TryGetValue(name, out scene);
    }
}
