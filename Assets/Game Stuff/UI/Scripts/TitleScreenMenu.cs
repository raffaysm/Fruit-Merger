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
}
