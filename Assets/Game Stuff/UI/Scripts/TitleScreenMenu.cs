using UnityEngine;

public class TitleScreenMenu : MonoBehaviour
{
    public void Play()
    {
        UIManager.ui.Play();
    }
    public void Settings()
    {
        UIManager.ui.Open(Menu.Settings);
    }
    public void Shop()
    {
        UIManager.ui.Open(Menu.Shop);
    }
    public void RaceMode()
    {
        UIManager.ui.Open(Menu.RaceMode);
    }
    public void Multiplayer()
    {
        UIManager.ui.Open(Menu.Multiplayer);
    }
    public void FruitMart()
    {
        UIManager.ui.Open(Menu.FruitMart);
    }
}