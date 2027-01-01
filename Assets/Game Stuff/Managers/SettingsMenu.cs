using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button bgmButton;
    [SerializeField] private Button sfxButton;
    [SerializeField] private Button hapticsButton;
    [SerializeField] private Button darkModeButton;

    [Header("Sprites")]
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;

    private bool darkMode = true;
    private bool darkModeIsOn = true;
    private void Start()
    {
        Refresh();
    }

    public void ToggleBgm()
    {
        AudioManager.am.SetBgm(!AudioManager.am.IsBgmOn);
        Refresh();
    }

    public void ToggleSfx()
    {
        AudioManager.am.SetSfx(!AudioManager.am.IsSfxOn);
        Refresh();
    }
    public void ToggleHaptics()
    {
        HapticsManager.Set(!HapticsManager.IsOn);
        Refresh();
    }
    public void ToggleDarkMode()
    {
        darkMode = !darkModeIsOn;
        darkModeIsOn = !darkModeIsOn;
        Refresh();
    }

    private void Refresh()
    {
        bgmButton.image.sprite = AudioManager.am.IsBgmOn ? onSprite : offSprite;
        sfxButton.image.sprite = AudioManager.am.IsSfxOn ? onSprite : offSprite;
        hapticsButton.image.sprite = HapticsManager.IsOn ? onSprite : offSprite;
        darkModeButton.image.sprite = darkMode ? onSprite : offSprite;
    }

    public void Close()
    {
        UIManager.ui.CloseCurrentMenu();
    }
}