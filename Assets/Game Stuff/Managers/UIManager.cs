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

    private readonly List<GameObject> openMenus = new List<GameObject>();

    #endregion

    #region Unity Methods

    private void Awake()
    {
        ui = this;
    }

    private void Start()
    {
        Open(Menu.Splash);
    }

    #endregion

    #region Public Methods
    public void TitleScreen()
    {
        CloseAllMenus();
        Open(Menu.Title);
    }
    public void Play()
    {
        CloseAllMenus();
        Open(Menu.Hud);
    }

    public void Open(Menu menu)
    {
        GameObject spawnedMenu = Instantiate(menuPrefabs[(int)menu]);
        openMenus.Add(spawnedMenu);
        AudioManager.am.RegisterButtons(spawnedMenu);
    }
    public void CloseCurrentMenu()
    {
        if (openMenus.Count == 0) return;

        int last = openMenus.Count - 1;
        Destroy(openMenus[last]);
        openMenus.RemoveAt(last);
    }
    public void CloseAllMenus()
    {
        for (int i = 0; i < openMenus.Count; i++)
        {
            Destroy(openMenus[i]);
        }

        openMenus.Clear();
    }

    #endregion
}
