using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{
    [SerializeField] public GameObject skinsTab = null;
    [SerializeField] public GameObject powerupsTab = null;
    [SerializeField] public GameObject coinsTab = null;

    [SerializeField] public Button skinsButton = null;
    void Start()
    {
        SkinsTab();
        skinsButton.Select();
    }

    public void SkinsTab()
    {
        skinsTab.SetActive(true);
        powerupsTab.SetActive(false);
        coinsTab.SetActive(false);

    }
    public void PowerupsTab()
    {
        skinsTab.SetActive(false);
        powerupsTab.SetActive(true);
        coinsTab.SetActive(false);

    }
    public void CoinsTab()
    {
        skinsTab.SetActive(false);
        powerupsTab.SetActive(false);
        coinsTab.SetActive(true);

    }
    public void Exit()
    {
        UIManager.ui.CloseCurrentMenu();
    }
    public void PlayAd()
    {
        UIManager.ui.ShowInterstitialAd();
    }
}
