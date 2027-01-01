using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FruitData { public int index; public float x, y, angle; }

[System.Serializable]
public class SaveData
{
    public int level, totalScore, scoreToNextLevel, heldIndex;
    public float spawnX;
    public List<FruitData> fruits = new List<FruitData>();
}

public class FruitSpawner : MonoBehaviour
{
    [Header("Fruit Spawn Configuration")]
    [SerializeField] private Transform fruitSpawnPoint = null;
    [SerializeField] private Transform spawnedFruitsParent = null;
    [SerializeField] private float minX = -2f;
    [SerializeField] private float maxX = 2f;

    private const int SpawnableCount = 5;
    public const string SaveKey = "Save";

    private GameObject currentFruit = null;
    private Rigidbody2D currentFruitRigidbody = null;
    public static FruitSpawner spawner = null;
    public Transform SpawnedFruitsParent => spawnedFruitsParent;
    public GameObject CurrentFruit => currentFruit;
    private void Awake() => spawner = this;
    private void Start() => LoadGame();

    public void MoveTo(float screenX)
    {
        Vector3 pos = fruitSpawnPoint.position;
        pos.x = Mathf.Clamp(Camera.main.ScreenToWorldPoint(new Vector3(screenX, 0f)).x, minX, maxX);
        fruitSpawnPoint.position = pos;

        if (currentFruit != null)
            currentFruit.transform.position = pos;
    }

    public void SpawnRandomFruit() => SpawnHeld(Random.Range(0, SpawnableCount) + 1);

    private void SpawnHeld(int index)
    {
        currentFruit = Instantiate(GameManager.gm.fruitPrefabs[index - 1], fruitSpawnPoint.position, fruitSpawnPoint.rotation, spawnedFruitsParent);
        currentFruitRigidbody = currentFruit.GetComponent<Rigidbody2D>();
        currentFruitRigidbody.simulated = false;
    }

    public void DropFruit()
    {
        if (currentFruitRigidbody == null) return;

        currentFruitRigidbody.simulated = true;
        currentFruitRigidbody.gravityScale = 1f;
        currentFruit = null;
        currentFruitRigidbody = null;

        StartCoroutine(SpawnNext());
    }

    private IEnumerator SpawnNext()
    {
        yield return new WaitForSeconds(2f);
        SpawnRandomFruit();
    }

    public GameObject SpawnMerged(int index, Vector3 position)
    {
        if (index < 0 || index >= GameManager.gm.fruitPrefabs.Length)
        {
            Debug.LogError($"Bad fruit index: {index}");
            return null;
        }

        GameObject fruit = Instantiate(GameManager.gm.fruitPrefabs[index], position, Quaternion.identity, spawnedFruitsParent);
        fruit.GetComponent<Rigidbody2D>().gravityScale = 1f;
        return fruit;
    }

    public void RestartGame()
    {
        StopAllCoroutines();
        Time.timeScale = 1f;

        foreach (Transform fruit in spawnedFruitsParent)
        {
            fruit.gameObject.SetActive(false);
            Destroy(fruit.gameObject);
        }

        GameManager.gm.totalScore = 0;
        GameManager.gm.RestartGame(); 

        SpawnRandomFruit();
        SaveGame();
    }

    private void SaveGame()
    {
        SaveData data = new SaveData
        {
            level = GameManager.gm.currentLevel,
            totalScore = GameManager.gm.totalScore,
            scoreToNextLevel = GameManager.gm.scoreToNextLevel,
            spawnX = fruitSpawnPoint.position.x,
            heldIndex = currentFruit != null ? currentFruit.GetComponent<FruitMerge>().index : 0
        };

        foreach (Transform t in spawnedFruitsParent)
        {
            if (!t.gameObject.activeSelf || t.gameObject == currentFruit) continue;

            data.fruits.Add(new FruitData
            {
                index = t.GetComponent<FruitMerge>().index,
                x = t.position.x,
                y = t.position.y,
                angle = t.eulerAngles.z
            });
        }

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private void LoadGame()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            SpawnRandomFruit();
            return;
        }

        SaveData data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey)); 

        GameManager.gm.currentLevel = data.level;
        GameManager.gm.nextLevel = data.level + 1;
        GameManager.gm.totalScore = data.totalScore;
        GameManager.gm.scoreToNextLevel = data.scoreToNextLevel;

        foreach (FruitData f in data.fruits)
        {
            GameObject fruit = SpawnMerged(f.index, new Vector3(f.x, f.y));
            if (fruit != null) fruit.transform.rotation = Quaternion.Euler(0, 0, f.angle);
        }

        Vector3 pos = fruitSpawnPoint.position;
        pos.x = data.spawnX;
        fruitSpawnPoint.position = pos;

        if (data.heldIndex > 0) SpawnHeld(data.heldIndex);
        else SpawnRandomFruit();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) SaveGame();
    }

    private void OnApplicationQuit() => SaveGame();
}