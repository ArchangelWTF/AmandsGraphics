namespace AmandsGraphics;

internal static class MapProfiles
{
    public const string Hideout = "Hideout";
    public const string GroundZero = "Sandbox_Scripts";
    public const string Streets = "City_Scripts";
    public const string Labs = "Laboratory_Scripts";
    public const string LabsDark = "Laboratory_Dark";
    public const string Customs = "custom_Scripts";
    public const string Factory = "Factory_Rework_Day_Scripts";
    public const string FactoryNight = "Factory_Rework_Night_Scripts";
    public const string Lighthouse = "Lighthouse_Scripts";
    public const string Interchange = "Shopping_Mall_Scripts";
    public const string Woods = "woods_Scripts";
    public const string Reserve = "Reserve_Base_Scripts";
    public const string Shoreline = "shoreline_scripts";
    public const string Labyrinth = "Labyrinth_Scripts";
    public const string Terminal = "Terminal_Scripts";
    public const string Icebreaker = "Icebreaker_Scripts";
    public const string Unknown = "Unknown";

    private static readonly Dictionary<string, string> _locations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["hideout"] = Hideout,
        ["sandbox"] = GroundZero,
        ["sandbox_high"] = GroundZero,
        ["sandbox_start"] = GroundZero,
        ["tarkovstreets"] = Streets,
        ["laboratory"] = Labs,
        ["laboratory_event"] = Labs,
        ["laboratory_dark"] = LabsDark,
        ["bigmap"] = Customs,
        ["factory4_day"] = Factory,
        ["factory4_night"] = FactoryNight,
        ["factory_event"] = Factory,
        ["lighthouse"] = Lighthouse,
        ["interchange"] = Interchange,
        ["woods"] = Woods,
        ["rezervbase"] = Reserve,
        ["shoreline"] = Shoreline,
        ["labyrinth"] = Labyrinth,
        ["terminal"] = Terminal,
        ["icebreaker"] = Icebreaker
    };

    private static readonly Dictionary<string, string> _scenes = CreateScenes();

    public static string Resolve(string locationId, bool isHideout, string settingsScene, string activeScene, IEnumerable<string> loadedScenes)
    {
        if (isHideout)
        {
            return Hideout;
        }

        if (!string.IsNullOrEmpty(locationId) && _locations.TryGetValue(locationId, out var location))
        {
            return location;
        }

        if (TryScene(settingsScene, out var scene) && (scene != Hideout || string.IsNullOrEmpty(locationId)))
        {
            return scene;
        }

        if (TryScene(activeScene, out scene) && (scene != Hideout || string.IsNullOrEmpty(locationId)))
        {
            return scene;
        }

        // Labyrinth and Labs can leave the active scene empty, so check the loaded map scenes.
        // Give up if two different map scenes are loaded during a transition.
        var found = Unknown;
        foreach (var name in loadedScenes)
        {
            if (!TryScene(name, out var candidate) || candidate == Hideout || candidate == found)
            {
                continue;
            }

            if (found != Unknown)
            {
                return Unknown;
            }

            found = candidate;
        }

        return found;
    }

    private static bool TryScene(string name, out string scene)
    {
        scene = Unknown;
        return !string.IsNullOrEmpty(name) && _scenes.TryGetValue(name, out scene);
    }

    private static Dictionary<string, string> CreateScenes()
    {
        Dictionary<string, string> scenes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Factory_Day"] = Factory,
            ["Factory_Night"] = FactoryNight,
            ["Factory_Event_Scripts"] = Factory,
            ["Laboratory_Event_Scripts"] = Labs
        };

        foreach (var scene in _locations.Values)
        {
            scenes[scene] = scene;
        }

        return scenes;
    }
}
