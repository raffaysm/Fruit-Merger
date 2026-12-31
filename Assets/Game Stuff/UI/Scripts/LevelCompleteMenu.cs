using UnityEngine;
using TMPro;

public class LevelCompleteMenu : MonoBehaviour
{
    public TMP_Text currentLevel = null;   
    public TMP_Text nextLevel = null;   
    void Start()
    {
        currentLevel.text = GameManager.gm.currentLevel.ToString();
        nextLevel.text = GameManager.gm.nextLevel.ToString();
    }
    public void Close()
    {
        UIManager.ui.CloseCurrentMenu();
        HudController.hud.UpdateLevel(GameManager.gm.currentLevel, GameManager.gm.nextLevel);
    }

}
