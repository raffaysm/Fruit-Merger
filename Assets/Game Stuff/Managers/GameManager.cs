using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gm;
    public GameObject[] fruitPrefabs = null;
    public int currentLevel = 1;
    public int nextLevel = 2;
    public int totalScore = 0;
    public int scoreToNextLevel = 500;

    private void Awake()
    {
        gm = this;
    }
    private void Start()
    {
        HudController.hud.UpdateScore(0);
    }
    public void UpdateScore(int mergeScore)
    {
        totalScore += mergeScore;
        if (totalScore >= scoreToNextLevel)
        { 
            UpdateLevel();
        }
        HudController.hud.UpdateScore(totalScore);
    }
    public void UpdateLevel()
    {
        UIManager.ui.Open(Menu.LevelComplete);
        currentLevel++;
        nextLevel = currentLevel + 1;
        scoreToNextLevel = (scoreToNextLevel * 2) + 150;
    }

    public void RestartGame()
    {
        currentLevel = 1;
        nextLevel = currentLevel + 1;
        scoreToNextLevel = 500;
        HudController.hud.UpdateLevel(currentLevel, nextLevel);
        HudController.hud.UpdateScore(0);
    }

}