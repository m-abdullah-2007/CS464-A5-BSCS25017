using UnityEngine;

// One row per scene build index. Row 0 is the menu: flat and bright.
public readonly struct LevelLook
{
    public readonly Color sun, ambient, fog;
    public readonly float intensity, fogDensity;

    public LevelLook(string sunHex, float sunIntensity, string ambientHex, string fogHex, float density)
    {
        sun = Hex(sunHex);
        intensity = sunIntensity;
        ambient = Hex(ambientHex);
        fog = Hex(fogHex);
        fogDensity = density;
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
}

public static class LevelLooks
{
    public static readonly LevelLook[] All =
    {
        new LevelLook("#FFFFFF", 0.60f, "#4A5568", "#000000", 0.000f), // 0 menu
        new LevelLook("#FFE9C8", 1.10f, "#6E86A8", "#9AA9BE", 0.000f), // 1 morning
        new LevelLook("#FFC178", 0.95f, "#5A6B8C", "#C0B49E", 0.004f), // 2 late afternoon
        new LevelLook("#4A5A78", 0.28f, "#232C44", "#0E131C", 0.010f), // 3 night, by the fire
        new LevelLook("#BFE6FF", 0.55f, "#3E5C78", "#16324A", 0.020f), // 4 ice cavern
        new LevelLook("#C8CFDC", 0.50f, "#55606E", "#3A4048", 0.030f), // 5 the storm
    };
}
