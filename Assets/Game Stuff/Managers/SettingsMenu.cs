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

    private bool haptics = true;
    private bool darkMode = true;
    private void Start()
    {
        bgmButton.onClick.AddListener(ToggleBgm);
        sfxButton.onClick.AddListener(ToggleSfx);
        hapticsButton.onClick.AddListener(ToggleHaptics);
        darkModeButton.onClick.AddListener(ToggleDarkMode);
        Refresh(); 
    }

    private void ToggleBgm()
    {
        AudioManager.am.SetBgm(!AudioManager.am.IsBgmOn);
        Refresh();
    }

    private void ToggleSfx()
    {
        AudioManager.am.SetSfx(!AudioManager.am.IsSfxOn);
        Refresh();
    }
    private void ToggleHaptics()
    {
        haptics = !haptics;
        Refresh();
    }
    private void ToggleDarkMode()
    {
        darkMode = !darkMode;
        Refresh();
    }

    private void Refresh()
    {
        bgmButton.image.sprite = AudioManager.am.IsBgmOn ? onSprite : offSprite;
        sfxButton.image.sprite = AudioManager.am.IsSfxOn ? onSprite : offSprite;
        hapticsButton.image.sprite = haptics ? onSprite : offSprite;
        darkModeButton.image.sprite = darkMode ? onSprite : offSprite;
    }

    public void Close()
    {
        UIManager.ui.CloseCurrentMenu();
    }
}