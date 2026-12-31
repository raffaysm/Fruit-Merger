using UnityEngine;
using UnityEngine.UI;
using Voodoo.Utils;

public class AudioManager : MonoBehaviour
{
    public static AudioManager am;

    private const string BgmKey = "BgmOn";
    private const string SfxKey = "SfxOn";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundMusic = null;
    [SerializeField] private AudioSource soundEffects = null;

    [Header("AudioClips")]
    [SerializeField] private AudioClip bg1 = null; 
    [SerializeField] private AudioClip win1 = null;
    [SerializeField] private AudioClip button = null;
    [SerializeField] private AudioClip merge = null;
    [SerializeField] private AudioClip fail = null;

    public bool IsBgmOn => PlayerPrefs.GetInt(BgmKey, 1) == 1;
    public bool IsSfxOn => PlayerPrefs.GetInt(SfxKey, 1) == 1;

    private void Awake()
    {
        am = this;

        backgroundMusic.mute = !IsBgmOn;
        soundEffects.mute = !IsSfxOn;
    }
    private void Start()
    {
        foreach (Button b in FindObjectsOfType<Button>(true)) // buttons already in the scene
            Register(b);

        BGM();
    }
    private void PlayBGM(AudioClip clip)
    {
        if (backgroundMusic.clip == clip && backgroundMusic.isPlaying) return;

        backgroundMusic.clip = clip;
        backgroundMusic.loop = true;
        backgroundMusic.Play();
    }
    public void BGM()
    {
        PlayBGM(bg1);
    }
    public void SetBgm(bool on)
    {
        backgroundMusic.mute = !on;
        PlayerPrefs.SetInt(BgmKey, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetSfx(bool on)
    {
        soundEffects.mute = !on;
        PlayerPrefs.SetInt(SfxKey, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void GameOver()
    {
        backgroundMusic.loop = false;
        backgroundMusic.clip = fail;
        backgroundMusic.Play();
    }

    public void Win()
    {
        backgroundMusic.loop = false;
        backgroundMusic.clip = win1;
        backgroundMusic.Play();
    }
    public void Merge()
    {
        soundEffects.PlayOneShot(merge, 0.5f);
    }

    public void ButtonClick()
    {
        soundEffects.PlayOneShot(button);
        HapticsManager.Play(HapticTypes.LightImpact);
    }

    public void RegisterButtons(GameObject root)
    {
        foreach (Button b in root.GetComponentsInChildren<Button>(true))
            Register(b);
    }
    private void Register(Button b)
    {
        if (!b.CompareTag("Button")) return;

        b.onClick.RemoveListener(ButtonClick);
        b.onClick.AddListener(ButtonClick);
    }

}