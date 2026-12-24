using AmandsGraphics.Enums;
using BepInEx.Configuration;
using UnityEngine;

namespace AmandsGraphics;

/// <summary>
/// The settings that apply on one map. Settings a map doesn't override point to the ones that are shared by all maps.
/// </summary>
internal sealed class MapSettings
{
    public string Name { get; private init; }

    /// <summary>
    /// Null on maps that keep their fog.
    /// </summary>
    public ConfigEntry<float> FogLevel { get; private init; }

    /// <summary>
    /// Null on maps that keep their sky color.
    /// </summary>
    public ConfigEntry<float> MysticalGlowIntensity { get; private init; }

    public ConfigEntry<ETonemap> Tonemap { get; private init; }
    public ConfigEntry<Vector3> ACES { get; private init; }
    public ConfigEntry<Vector3> ACESS { get; private init; }
    public ConfigEntry<Vector3> Filmic { get; private init; }
    public ConfigEntry<Vector3> FilmicS { get; private init; }

    public ConfigEntry<float> HBAOIntensity { get; private init; } = AmandsGraphicsPlugin.HBAOIntensity;
    public ConfigEntry<float> HBAOSaturation { get; private init; } = AmandsGraphicsPlugin.HBAOSaturation;
    public ConfigEntry<float> HBAOAlbedoMultiplier { get; private init; } = AmandsGraphicsPlugin.HBAOAlbedoMultiplier;

    public ConfigEntry<float> NightAmbientContrast { get; private init; } = AmandsGraphicsPlugin.NightAmbientContrast;

    /// <summary>
    /// Null on maps that keep their contrast while night vision is on.
    /// </summary>
    public ConfigEntry<float> NVGAmbientContrast { get; private init; } = AmandsGraphicsPlugin.NVGAmbientContrast;

    public ConfigEntry<float> NVGNoiseIntensity { get; private init; } = AmandsGraphicsPlugin.NVGNoiseIntensity;
    public ConfigEntry<float> NVGOriginalSkyColor { get; private init; } = AmandsGraphicsPlugin.NVGOriginalSkyColor;

    public bool IsHideout { get; private init; }

    public static MapSettings Hideout()
    {
        return new MapSettings
        {
            Name = "Hideout",
            IsHideout = true,
            Tonemap = AmandsGraphicsPlugin.HideoutTonemap,
            ACES = AmandsGraphicsPlugin.HideoutACES,
            ACESS = AmandsGraphicsPlugin.HideoutACESS,
            Filmic = AmandsGraphicsPlugin.HideoutFilmic,
            FilmicS = AmandsGraphicsPlugin.HideoutFilmicS
        };
    }

    /// <summary>
    /// Finds the settings of a raid map by the name of its active scene.
    /// </summary>
    public static MapSettings ForScene(string scene)
    {
        switch (scene)
        {
            case "Sandbox_Scripts":
            case "Sandbox_SL_Scripts":
                return new MapSettings
                {
                    Name = "GroundZero",
                    FogLevel = AmandsGraphicsPlugin.GroundZeroFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.GroundZeroMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.GroundZeroTonemap,
                    ACES = AmandsGraphicsPlugin.GroundZeroACES,
                    ACESS = AmandsGraphicsPlugin.GroundZeroACESS,
                    Filmic = AmandsGraphicsPlugin.GroundZeroFilmic,
                    FilmicS = AmandsGraphicsPlugin.GroundZeroFilmicS
                };
            case "City_Scripts":
                return new MapSettings
                {
                    Name = "Streets",
                    FogLevel = AmandsGraphicsPlugin.StreetsFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.StreetsMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.StreetsTonemap,
                    ACES = AmandsGraphicsPlugin.StreetsACES,
                    ACESS = AmandsGraphicsPlugin.StreetsACESS,
                    Filmic = AmandsGraphicsPlugin.StreetsFilmic,
                    FilmicS = AmandsGraphicsPlugin.StreetsFilmicS
                };
            case "Laboratory_Scripts":
            case "Laboratory_Event_Scripts":
                return new MapSettings
                {
                    Name = "Labs",
                    Tonemap = AmandsGraphicsPlugin.LabsTonemap,
                    ACES = AmandsGraphicsPlugin.LabsACES,
                    ACESS = AmandsGraphicsPlugin.LabsACESS,
                    Filmic = AmandsGraphicsPlugin.LabsFilmic,
                    FilmicS = AmandsGraphicsPlugin.LabsFilmicS,
                    HBAOIntensity = AmandsGraphicsPlugin.LabsHBAOIntensity,
                    HBAOSaturation = AmandsGraphicsPlugin.LabsHBAOSaturation,
                    HBAOAlbedoMultiplier = AmandsGraphicsPlugin.LabsHBAOAlbedoMultiplier,
                    NVGAmbientContrast = null
                };
            case "custom_Scripts":
                return new MapSettings
                {
                    Name = "Customs",
                    FogLevel = AmandsGraphicsPlugin.CustomsFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.CustomsMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.CustomsTonemap,
                    ACES = AmandsGraphicsPlugin.CustomsACES,
                    ACESS = AmandsGraphicsPlugin.CustomsACESS,
                    Filmic = AmandsGraphicsPlugin.CustomsFilmic,
                    FilmicS = AmandsGraphicsPlugin.CustomsFilmicS
                };
            case "Factory_Rework_Day_Scripts":
            case "Factory_Event_Scripts":
                return new MapSettings
                {
                    Name = "Factory",
                    MysticalGlowIntensity = AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.FactoryTonemap,
                    ACES = AmandsGraphicsPlugin.FactoryACES,
                    ACESS = AmandsGraphicsPlugin.FactoryACESS,
                    Filmic = AmandsGraphicsPlugin.FactoryFilmic,
                    FilmicS = AmandsGraphicsPlugin.FactoryFilmicS
                };
            case "Factory_Rework_Night_Scripts":
                return new MapSettings
                {
                    Name = "FactoryNight",
                    MysticalGlowIntensity = AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.FactoryNightTonemap,
                    ACES = AmandsGraphicsPlugin.FactoryNightACES,
                    ACESS = AmandsGraphicsPlugin.FactoryNightACESS,
                    Filmic = AmandsGraphicsPlugin.FactoryNightFilmic,
                    FilmicS = AmandsGraphicsPlugin.FactoryNightFilmicS
                };
            case "Lighthouse_Scripts":
                return new MapSettings
                {
                    Name = "Lighthouse",
                    FogLevel = AmandsGraphicsPlugin.LighthouseFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.LighthouseMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.LighthouseTonemap,
                    ACES = AmandsGraphicsPlugin.LighthouseACES,
                    ACESS = AmandsGraphicsPlugin.LighthouseACESS,
                    Filmic = AmandsGraphicsPlugin.LighthouseFilmic,
                    FilmicS = AmandsGraphicsPlugin.LighthouseFilmicS
                };
            case "Shopping_Mall_Scripts":
                return new MapSettings
                {
                    Name = "Interchange",
                    FogLevel = AmandsGraphicsPlugin.InterchangeFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.InterchangeMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.InterchangeTonemap,
                    ACES = AmandsGraphicsPlugin.InterchangeACES,
                    ACESS = AmandsGraphicsPlugin.InterchangeACESS,
                    Filmic = AmandsGraphicsPlugin.InterchangeFilmic,
                    FilmicS = AmandsGraphicsPlugin.InterchangeFilmicS,
                    NightAmbientContrast = AmandsGraphicsPlugin.InterchangeNightAmbientContrast,
                    NVGAmbientContrast = AmandsGraphicsPlugin.InterchangeNVGAmbientContrast,
                    NVGNoiseIntensity = AmandsGraphicsPlugin.InterchangeNVGNoiseIntensity,
                    NVGOriginalSkyColor = AmandsGraphicsPlugin.InterchangeNVGOriginalSkyColor
                };
            case "woods_Scripts":
                return new MapSettings
                {
                    Name = "Woods",
                    FogLevel = AmandsGraphicsPlugin.WoodsFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.WoodsMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.WoodsTonemap,
                    ACES = AmandsGraphicsPlugin.WoodsACES,
                    ACESS = AmandsGraphicsPlugin.WoodsACESS,
                    Filmic = AmandsGraphicsPlugin.WoodsFilmic,
                    FilmicS = AmandsGraphicsPlugin.WoodsFilmicS
                };
            case "Reserve_Base_Scripts":
                return new MapSettings
                {
                    Name = "Reserve",
                    FogLevel = AmandsGraphicsPlugin.ReserveFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.ReserveMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.ReserveTonemap,
                    ACES = AmandsGraphicsPlugin.ReserveACES,
                    ACESS = AmandsGraphicsPlugin.ReserveACESS,
                    Filmic = AmandsGraphicsPlugin.ReserveFilmic,
                    FilmicS = AmandsGraphicsPlugin.ReserveFilmicS
                };
            case "shoreline_scripts":
                return new MapSettings
                {
                    Name = "Shoreline",
                    FogLevel = AmandsGraphicsPlugin.ShorelineFogLevel,
                    MysticalGlowIntensity = AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity,
                    Tonemap = AmandsGraphicsPlugin.ShorelineTonemap,
                    ACES = AmandsGraphicsPlugin.ShorelineACES,
                    ACESS = AmandsGraphicsPlugin.ShorelineACESS,
                    Filmic = AmandsGraphicsPlugin.ShorelineFilmic,
                    FilmicS = AmandsGraphicsPlugin.ShorelineFilmicS
                };
            default:
                // Maps without a section of their own (Icebreaker, Labyrinth, Terminal) keep their fog and sky color
                return new MapSettings
                {
                    Name = scene,
                    Tonemap = AmandsGraphicsPlugin.CustomsTonemap,
                    ACES = AmandsGraphicsPlugin.CustomsACES,
                    ACESS = AmandsGraphicsPlugin.CustomsACESS,
                    Filmic = AmandsGraphicsPlugin.CustomsFilmic,
                    FilmicS = AmandsGraphicsPlugin.CustomsFilmicS
                };
        }
    }
}
