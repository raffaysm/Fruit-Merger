using UnityEngine;
using Voodoo.Utils;

public static class HapticsManager
{
    private const string Key = "HapticsOn";

    private static bool? isOn;

    public static bool IsOn => isOn ??= PlayerPrefs.GetInt(Key, 1) == 1;

    public static void Set(bool on)
    {
        isOn = on;
        PlayerPrefs.SetInt(Key, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void Play(HapticTypes type)
    {
        if (!IsOn) return;
        Vibrations.Haptic(type);
    }
}