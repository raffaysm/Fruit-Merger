using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class HudController : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [SerializeField] private Button click = null;
    public TMP_Text scoreText = null;
    public TMP_Text currentLevelText = null;
    public TMP_Text nextLevelText = null;
    public static HudController hud = null;
    private FruitSpawner spawner = null;

    void Awake()
    {
        hud = this;
        spawner = FindFirstObjectByType<FruitSpawner>();
        click.onClick.AddListener(Tap);
        UpdateScore(0);
    }
    private void Tap()
    {
        spawner.MoveTo(Input.mousePosition.x);
        spawner.DropFruit();
    }
    public void OnDrag(PointerEventData e)
    {
        if (StartedOnDropButton(e)) spawner.MoveTo(e.position.x);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (StartedOnDropButton(e)) spawner.DropFruit();
    }

    private bool StartedOnDropButton(PointerEventData e) =>
        e.pointerPressRaycast.gameObject.transform.IsChildOf(click.transform);
    
    public void UpdateScore(int totalScore)
    {
        scoreText.text = totalScore.ToString();
    }

    public void UpdateLevel(int currentLevel, int nextLevel)
    {
        currentLevelText.text = currentLevel.ToString();
        nextLevelText.text = nextLevel.ToString();
    }

    #region Opening Menus
    public void Settings()
    {
        UIManager.ui.Open(Menu.Settings);
    }
    public void Tutorial()
    {
        UIManager.ui.Open(Menu.Tutorial);
    }
    public void RemoveAds()
    {
        UIManager.ui.Open(Menu.RemoveAds);
    }
    public void Pause()
    {
        UIManager.ui.Open(Menu.Pause);
        Time.timeScale = 0f;
    }

    #endregion
}