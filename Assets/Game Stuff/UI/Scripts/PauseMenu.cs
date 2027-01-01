using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public void Close()
    {
        Time.timeScale = 1f;
        UIManager.ui.CloseCurrentMenu();
    }
    public void Restart()
    {
        UIManager.ui.ShowInterstitialAd();
        UIManager.ui.CloseCurrentMenu();
        FindFirstObjectByType<FruitSpawner>().RestartGame();
    }
    public void Home()
    {
        UIManager.ui.CloseAllMenus();
        UIManager.ui.Open(Menu.Title);
        Time.timeScale = 1f;
    }
}
