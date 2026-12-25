using AmandsGraphics.Enums;
using BepInEx.Configuration;
using UnityEngine;

namespace AmandsGraphics;

internal sealed class MapSettings
{
    private static readonly Dictionary<string, MapSettings> _maps = [];
    private static MapSettings _unknown;

    public ConfigEntry<ETonemap> Tonemap { get; init; }
    public ConfigEntry<Vector3> ACES { get; init; }
    public ConfigEntry<Vector3> ACESS { get; init; }
    public ConfigEntry<Vector3> Filmic { get; init; }
    public ConfigEntry<Vector3> FilmicS { get; init; }
    public ConfigEntry<float> FogLevel { get; init; }
    public ConfigEntry<float> NightLight { get; init; }
    public ConfigEntry<float> MysticalGlowIntensity { get; init; }
    public ConfigEntry<float> HBAOIntensity { get; init; } = AmandsGraphicsPlugin.HBAOIntensity;
    public ConfigEntry<float> HBAOSaturation { get; init; } = AmandsGraphicsPlugin.HBAOSaturation;
    public ConfigEntry<float> HBAOAlbedoMultiplier { get; init; } = AmandsGraphicsPlugin.HBAOAlbedoMultiplier;
    public ConfigEntry<float> NightAmbientContrast { get; init; } = AmandsGraphicsPlugin.NightAmbientContrast;
    public ConfigEntry<float> NVGAmbientContrast { get; init; } = AmandsGraphicsPlugin.NVGAmbientContrast;
    public ConfigEntry<float> NVGNoiseIntensity { get; init; } = AmandsGraphicsPlugin.NVGNoiseIntensity;
    public ConfigEntry<float> NVGOriginalSkyColor { get; init; } = AmandsGraphicsPlugin.NVGOriginalSkyColor;

    public static MapSettings Find(string scene)
    {
        return _maps.GetValueOrDefault(scene, _unknown);
    }

    public static void Load()
    {
        _unknown = new MapSettings();

        _maps[MapProfiles.GroundZero] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.GroundZeroTonemap,
            ACES = AmandsGraphicsPlugin.GroundZeroACES,
            ACESS = AmandsGraphicsPlugin.GroundZeroACESS,
            Filmic = AmandsGraphicsPlugin.GroundZeroFilmic,
            FilmicS = AmandsGraphicsPlugin.GroundZeroFilmicS,
            FogLevel = AmandsGraphicsPlugin.GroundZeroFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.GroundZeroMysticalGlowIntensity
        };

        _maps[MapProfiles.Streets] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.StreetsTonemap,
            ACES = AmandsGraphicsPlugin.StreetsACES,
            ACESS = AmandsGraphicsPlugin.StreetsACESS,
            Filmic = AmandsGraphicsPlugin.StreetsFilmic,
            FilmicS = AmandsGraphicsPlugin.StreetsFilmicS,
            FogLevel = AmandsGraphicsPlugin.StreetsFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.StreetsMysticalGlowIntensity
        };

        _maps[MapProfiles.Labs] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.LabsTonemap,
            ACES = AmandsGraphicsPlugin.LabsACES,
            ACESS = AmandsGraphicsPlugin.LabsACESS,
            Filmic = AmandsGraphicsPlugin.LabsFilmic,
            FilmicS = AmandsGraphicsPlugin.LabsFilmicS,
            HBAOIntensity = AmandsGraphicsPlugin.LabsHBAOIntensity,
            HBAOSaturation = AmandsGraphicsPlugin.LabsHBAOSaturation,
            HBAOAlbedoMultiplier = AmandsGraphicsPlugin.LabsHBAOAlbedoMultiplier
        };

        _maps[MapProfiles.LabsDark] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.LabsDarkTonemap,
            ACES = AmandsGraphicsPlugin.LabsDarkACES,
            ACESS = AmandsGraphicsPlugin.LabsDarkACESS,
            Filmic = AmandsGraphicsPlugin.LabsDarkFilmic,
            FilmicS = AmandsGraphicsPlugin.LabsDarkFilmicS,
            HBAOIntensity = AmandsGraphicsPlugin.LabsDarkHBAOIntensity,
            HBAOSaturation = AmandsGraphicsPlugin.LabsDarkHBAOSaturation,
            HBAOAlbedoMultiplier = AmandsGraphicsPlugin.LabsDarkHBAOAlbedoMultiplier
        };

        _maps[MapProfiles.Customs] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.CustomsTonemap,
            ACES = AmandsGraphicsPlugin.CustomsACES,
            ACESS = AmandsGraphicsPlugin.CustomsACESS,
            Filmic = AmandsGraphicsPlugin.CustomsFilmic,
            FilmicS = AmandsGraphicsPlugin.CustomsFilmicS,
            FogLevel = AmandsGraphicsPlugin.CustomsFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.CustomsMysticalGlowIntensity
        };

        _maps[MapProfiles.Factory] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.FactoryTonemap,
            ACES = AmandsGraphicsPlugin.FactoryACES,
            ACESS = AmandsGraphicsPlugin.FactoryACESS,
            Filmic = AmandsGraphicsPlugin.FactoryFilmic,
            FilmicS = AmandsGraphicsPlugin.FactoryFilmicS,
            MysticalGlowIntensity = AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity
        };

        _maps[MapProfiles.FactoryNight] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.FactoryNightTonemap,
            ACES = AmandsGraphicsPlugin.FactoryNightACES,
            ACESS = AmandsGraphicsPlugin.FactoryNightACESS,
            Filmic = AmandsGraphicsPlugin.FactoryNightFilmic,
            FilmicS = AmandsGraphicsPlugin.FactoryNightFilmicS,
            MysticalGlowIntensity = AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity
        };

        _maps[MapProfiles.Lighthouse] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.LighthouseTonemap,
            ACES = AmandsGraphicsPlugin.LighthouseACES,
            ACESS = AmandsGraphicsPlugin.LighthouseACESS,
            Filmic = AmandsGraphicsPlugin.LighthouseFilmic,
            FilmicS = AmandsGraphicsPlugin.LighthouseFilmicS,
            FogLevel = AmandsGraphicsPlugin.LighthouseFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.LighthouseMysticalGlowIntensity
        };

        _maps[MapProfiles.Interchange] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.InterchangeTonemap,
            ACES = AmandsGraphicsPlugin.InterchangeACES,
            ACESS = AmandsGraphicsPlugin.InterchangeACESS,
            Filmic = AmandsGraphicsPlugin.InterchangeFilmic,
            FilmicS = AmandsGraphicsPlugin.InterchangeFilmicS,
            FogLevel = AmandsGraphicsPlugin.InterchangeFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.InterchangeMysticalGlowIntensity,
            NightAmbientContrast = AmandsGraphicsPlugin.InterchangeNightAmbientContrast,
            NVGAmbientContrast = AmandsGraphicsPlugin.InterchangeNVGAmbientContrast,
            NVGNoiseIntensity = AmandsGraphicsPlugin.InterchangeNVGNoiseIntensity,
            NVGOriginalSkyColor = AmandsGraphicsPlugin.InterchangeNVGOriginalSkyColor
        };

        _maps[MapProfiles.Woods] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.WoodsTonemap,
            ACES = AmandsGraphicsPlugin.WoodsACES,
            ACESS = AmandsGraphicsPlugin.WoodsACESS,
            Filmic = AmandsGraphicsPlugin.WoodsFilmic,
            FilmicS = AmandsGraphicsPlugin.WoodsFilmicS,
            FogLevel = AmandsGraphicsPlugin.WoodsFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.WoodsMysticalGlowIntensity
        };

        _maps[MapProfiles.Reserve] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.ReserveTonemap,
            ACES = AmandsGraphicsPlugin.ReserveACES,
            ACESS = AmandsGraphicsPlugin.ReserveACESS,
            Filmic = AmandsGraphicsPlugin.ReserveFilmic,
            FilmicS = AmandsGraphicsPlugin.ReserveFilmicS,
            FogLevel = AmandsGraphicsPlugin.ReserveFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.ReserveMysticalGlowIntensity
        };

        _maps[MapProfiles.Shoreline] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.ShorelineTonemap,
            ACES = AmandsGraphicsPlugin.ShorelineACES,
            ACESS = AmandsGraphicsPlugin.ShorelineACESS,
            Filmic = AmandsGraphicsPlugin.ShorelineFilmic,
            FilmicS = AmandsGraphicsPlugin.ShorelineFilmicS,
            FogLevel = AmandsGraphicsPlugin.ShorelineFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity
        };

        _maps[MapProfiles.Labyrinth] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.LabyrinthTonemap,
            ACES = AmandsGraphicsPlugin.LabyrinthACES,
            ACESS = AmandsGraphicsPlugin.LabyrinthACESS,
            Filmic = AmandsGraphicsPlugin.LabyrinthFilmic,
            FilmicS = AmandsGraphicsPlugin.LabyrinthFilmicS,
            FogLevel = AmandsGraphicsPlugin.LabyrinthFogLevel,
            HBAOIntensity = AmandsGraphicsPlugin.LabyrinthHBAOIntensity,
            HBAOSaturation = AmandsGraphicsPlugin.LabyrinthHBAOSaturation,
            HBAOAlbedoMultiplier = AmandsGraphicsPlugin.LabyrinthHBAOAlbedoMultiplier
        };

        _maps[MapProfiles.Terminal] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.TerminalTonemap,
            ACES = AmandsGraphicsPlugin.TerminalACES,
            ACESS = AmandsGraphicsPlugin.TerminalACESS,
            Filmic = AmandsGraphicsPlugin.TerminalFilmic,
            FilmicS = AmandsGraphicsPlugin.TerminalFilmicS,
            FogLevel = AmandsGraphicsPlugin.TerminalFogLevel,
            MysticalGlowIntensity = AmandsGraphicsPlugin.TerminalMysticalGlowIntensity
        };

        _maps[MapProfiles.Icebreaker] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.IcebreakerTonemap,
            ACES = AmandsGraphicsPlugin.IcebreakerACES,
            ACESS = AmandsGraphicsPlugin.IcebreakerACESS,
            Filmic = AmandsGraphicsPlugin.IcebreakerFilmic,
            FilmicS = AmandsGraphicsPlugin.IcebreakerFilmicS,
            FogLevel = AmandsGraphicsPlugin.IcebreakerFogLevel,
            NightLight = AmandsGraphicsPlugin.IcebreakerNightLight,
            MysticalGlowIntensity = AmandsGraphicsPlugin.IcebreakerMysticalGlowIntensity
        };

        _maps[MapProfiles.Hideout] = new MapSettings
        {
            Tonemap = AmandsGraphicsPlugin.HideoutTonemap,
            ACES = AmandsGraphicsPlugin.HideoutACES,
            ACESS = AmandsGraphicsPlugin.HideoutACESS,
            Filmic = AmandsGraphicsPlugin.HideoutFilmic,
            FilmicS = AmandsGraphicsPlugin.HideoutFilmicS
        };
    }
}
