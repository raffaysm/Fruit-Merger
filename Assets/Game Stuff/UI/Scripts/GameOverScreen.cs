using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    public void Close()
    {
        UIManager.ui.CloseAllMenus();
        UIManager.ui.Open(Menu.Title);
        GameManager.gm.RestartGame();
    }
}
