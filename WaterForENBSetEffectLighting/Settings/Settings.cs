using Mutagen.Bethesda.Synthesis.Settings;

namespace WaterForENBSetEffectLighting.Settings;

public class Settings
{
    [SynthesisSettingName("Sunrise Red")]
    [SynthesisTooltip("Effect Lighting red channel for sunrise weather (default 64).")]
    public byte SunriseRed { get; set; } = 64;

    [SynthesisSettingName("Sunrise Green")]
    [SynthesisTooltip("Effect Lighting green channel for sunrise weather (default 64).")]
    public byte SunriseGreen { get; set; } = 64;

    [SynthesisSettingName("Sunrise Blue")]
    [SynthesisTooltip("Effect Lighting blue channel for sunrise weather (default 64).")]
    public byte SunriseBlue { get; set; } = 64;

    [SynthesisSettingName("Day Red")]
    [SynthesisTooltip("Effect Lighting red channel for day weather (default 128).")]
    public byte DayRed { get; set; } = 128;

    [SynthesisSettingName("Day Green")]
    [SynthesisTooltip("Effect Lighting green channel for day weather (default 128).")]
    public byte DayGreen { get; set; } = 128;

    [SynthesisSettingName("Day Blue")]
    [SynthesisTooltip("Effect Lighting blue channel for day weather (default 128).")]
    public byte DayBlue { get; set; } = 128;

    [SynthesisSettingName("Sunset Red")]
    [SynthesisTooltip("Effect Lighting red channel for sunset weather (default 64).")]
    public byte SunsetRed { get; set; } = 64;

    [SynthesisSettingName("Sunset Green")]
    [SynthesisTooltip("Effect Lighting green channel for sunset weather (default 64).")]
    public byte SunsetGreen { get; set; } = 64;

    [SynthesisSettingName("Sunset Blue")]
    [SynthesisTooltip("Effect Lighting blue channel for sunset weather (default 64).")]
    public byte SunsetBlue { get; set; } = 64;

    [SynthesisSettingName("Night Red")]
    [SynthesisTooltip("Effect Lighting red channel for night weather (default 32).")]
    public byte NightRed { get; set; } = 32;

    [SynthesisSettingName("Night Green")]
    [SynthesisTooltip("Effect Lighting green channel for night weather (default 32).")]
    public byte NightGreen { get; set; } = 32;

    [SynthesisSettingName("Night Blue")]
    [SynthesisTooltip("Effect Lighting blue channel for night weather (default 32).")]
    public byte NightBlue { get; set; } = 32;
}
