using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class HudController : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [SerializeField] private Button click = null;
    public TMP_Text scoreText = null;
    public TMP_Text currentLevelText = null;
    public TMP_Text nextLevelText = null;
    [SerializeField] private Image scoreFill = null;
    public static HudController hud = null;
    private FruitSpawner spawner = null;
    private bool upgradeMode = false;
    private bool removeMode = false;

    [Header("Player Profile")]
    [SerializeField] private ProfileMenu profileData = null;
    [SerializeField] private Image profileImage = null;
    [SerializeField] private TMP_Text profileName = null;

    [Header("Shake")]
    [SerializeField] private float shakeStrength = 4f;
    private bool isShaking = false;
    void Awake()
    {
        hud = this;
        spawner = FindFirstObjectByType<FruitSpawner>();
        click.onClick.AddListener(Tap);
        UpdateScore(GameManager.gm.totalScore);
        UpdateLevel(GameManager.gm.currentLevel, GameManager.gm.nextLevel);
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
    !upgradeMode && !removeMode &&
    e.pointerPressRaycast.gameObject.transform.IsChildOf(click.transform);

    public void UpdateScore(int totalScore)
    {
        int required = GameManager.gm.scoreToNextLevel;

        scoreText.text = totalScore + " / " + required;
        scoreFill.fillAmount = (float)totalScore / required;
    }

    public void UpdateLevel(int currentLevel, int nextLevel)
    {
        currentLevelText.text = currentLevel.ToString();
        nextLevelText.text = nextLevel.ToString();
    }
    public void ShakeFruits()
    {
        if (!isShaking) StartCoroutine(Shake());
    }
    private IEnumerator Shake()
    {
        isShaking = true;
        float direction = 1f;

        for (int i = 0; i < 6; i++)
        {
            foreach (Transform fruit in spawner.SpawnedFruitsParent)
            {
                if (fruit.gameObject == spawner.CurrentFruit) continue;
                if (!fruit.TryGetComponent(out Rigidbody2D rb)) continue;

                Vector2 push = new Vector2(direction, Random.Range(0.2f, 0.8f)) * shakeStrength;
                rb.AddForce(push * rb.mass, ForceMode2D.Impulse);
            }

            direction = -direction; // left, right, left...
            yield return new WaitForSeconds(0.15f);
        }

        isShaking = false;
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
    public void RemoveSmallFruits()
    {
        foreach (Transform fruit in spawner.SpawnedFruitsParent)
        {
            if (fruit.gameObject == spawner.CurrentFruit) continue;

            int index = fruit.GetComponent<FruitMerge>().index;

            foreach (GameObject small in GameManager.gm.smallFruitPrefabs)
            {
                if (small.GetComponent<FruitMerge>().index == index)
                {
                    fruit.gameObject.SetActive(false);
                    Destroy(fruit.gameObject);
                    break;
                }
            }
        }
    }
    public void UpdateAvatar()
    {
        ProfileMenu.Avatar avatar = profileData.Selected;
        profileImage.sprite = avatar.sprite;
        if (profileName != null) profileName.text = avatar.name;
    }
    public void UpgradeFruit()
    {
        upgradeMode = true;
        removeMode = false;
    }

    public void RemoveSelectedFruit()
    {
        removeMode = true;
        upgradeMode = false;
    }

    private void Tap()
    {
        if (upgradeMode || removeMode)
        {
            UseTool();
            return;
        }

        spawner.MoveTo(Input.mousePosition.x);
        spawner.DropFruit();
    }

    private void UseTool()
    {
        Collider2D hit = Physics2D.OverlapPoint(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        if (hit == null || !hit.TryGetComponent(out FruitMerge fruit)) return;

        if (upgradeMode)
        {
            if (fruit.index >= GameManager.gm.fruitPrefabs.Length - 1) return; // already biggest
            spawner.SpawnMerged(fruit.index + 1, fruit.transform.position);
        }

        fruit.gameObject.SetActive(false);
        Destroy(fruit.gameObject);

        upgradeMode = false;
        removeMode = false;
    }
    #endregion
}