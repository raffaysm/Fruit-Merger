using UnityEngine;

public class ShopMenu : MonoBehaviour
{
    [SerializeField] public GameObject skinsTab = null;
    [SerializeField] public GameObject powerupsTab = null;
    [SerializeField] public GameObject coinsTab = null;
    void Start()
    {
        skinsTab.SetActive(true);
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
}
