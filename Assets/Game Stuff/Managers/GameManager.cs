using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gm;
    public GameObject[] fruitPrefabs = null;
    public GameObject[] smallFruitPrefabs = null;
    public int currentLevel = 1;
    public int nextLevel = 2;
    public int totalScore = 0;
    public int scoreToNextLevel = 500;

    private void Awake()
    {
        gm = this;
    }

    public void UpdateScore(int mergeScore)
    {
        totalScore += mergeScore;

        if (totalScore >= scoreToNextLevel)
            UpdateLevel();

        if (HudController.hud != null)
            HudController.hud.UpdateScore(totalScore);
    }
    public void Profile() => UIManager.ui.Open(Menu.Profile);
    public void UpdateLevel()
    {
        currentLevel++;
        nextLevel = currentLevel + 1;
        scoreToNextLevel = (scoreToNextLevel * 2) + 150;
        totalScore = 0;

        if (HudController.hud != null)
            HudController.hud.UpdateLevel(currentLevel, nextLevel);

        UIManager.ui.Open(Menu.LevelComplete);
    }

    public void RestartGame()
    {
        currentLevel = 1;
        nextLevel = 2;
        totalScore = 0;
        scoreToNextLevel = 500;

        if (HudController.hud != null)
        {
            HudController.hud.UpdateLevel(currentLevel, nextLevel);
            HudController.hud.UpdateScore(totalScore);
        }
    }
}