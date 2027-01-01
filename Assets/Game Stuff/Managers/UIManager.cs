using System.Collections.Generic;
using UnityEngine;

public enum Menu
{
    Splash,
    Title,
    Settings,
    Shop,
    RaceMode,
    Multiplayer,
    FruitMart,
    Hud,
    Profile,
    Tutorial,
    RemoveAds,
    Pause,
    LevelComplete,
    GameOver
}

public class UIManager : MonoBehaviour
{
    #region Fields

    public static UIManager ui = null;

    [SerializeField] private GameObject[] menuPrefabs = null;
    [SerializeField] private AdController adControllerPrefab = null;

    private readonly List<GameObject> openMenus = new List<GameObject>();

    #endregion

    #region Unity Methods

    private void Awake()
    {
        ui = this;
    }

    private void Start()
    {
        SetupAds();
        Open(Menu.Splash);
    }

    #endregion

    #region Public Methods

    // Closes all active menus and opens the title screen
    public void TitleScreen()
    {
        CloseAllMenus();
        Open(Menu.Title);
    }

    // Closes all active menus and opens the gameplay HUD
    public void Play()
    {
        CloseAllMenus();
        Open(Menu.Hud);
    }

    // Instantiates the requested menu prefab, tracks it, and registers its button audio
    public void Open(Menu menu)
    {
        GameObject spawnedMenu = Instantiate(menuPrefabs[(int)menu]);
        openMenus.Add(spawnedMenu);

        if (AudioManager.am != null)
        {
            AudioManager.am.RegisterButtons(spawnedMenu);
        }
    }

    // Destroys and removes the most recently opened menu
    public void CloseCurrentMenu()
    {
        if (openMenus.Count == 0)
        {
            return;
        }

        int lastMenuIndex = openMenus.Count - 1;
        Destroy(openMenus[lastMenuIndex]);
        openMenus.RemoveAt(lastMenuIndex);
    }

    // Destroys every open menu and clears the open menu list
    public void CloseAllMenus()
    {
        for (int i = 0; i < openMenus.Count; i++)
        {
            Destroy(openMenus[i]);
        }

        openMenus.Clear();
    }

    #endregion

    #region Ads

    // Creates the AdController if the scene has none, then starts it
    private void SetupAds()
    {
        if (AdController.instance == null)
        {
            if (adControllerPrefab == null)
            {
                Debug.LogError("[Ads] Ad Controller Prefab is not assigned");
                return;
            }

            Instantiate(adControllerPrefab);
        }

        if (AdController.instance == null)
        {
            Debug.LogError("[Ads] AdController.instance is still null after Instantiate");
            return;
        }

        Debug.Log("[Ads] AdController ready, SDK initialized: " + AdController.instance.isSdkInitialized);

        //if (AdController.instance.isSdkInitialized)
        //{
        //    ShowBanner();
        //}
        //else
        //{
        //    AdController.maxSdkInitializationAddition += ShowBanner;
        //    AdController.instance.StartAdController();
        //}
    }

    //private void ShowBanner()
    //{
    //    Debug.Log("[Ads] SDK initialized, showing banner");
    //    AdController.maxSdkInitializationAddition -= ShowBanner;
    //    AdController.instance.ShowBannerAd(AdController.BannerAdTypes.BANNER);
    //}

    //private void OnDestroy()
    //{
    //    AdController.maxSdkInitializationAddition -= ShowBanner;
    //}

    public void ShowInterstitialAd()
    {
        ShowAd(AdController.AdType.INTERSTITIAL);
    }

    public void ShowAd(AdController.AdType adType)
    {
        if (AdController.Instance != null)
        {
            AdController.Instance.ShowAd(adType);
        }
    }

    #endregion
}