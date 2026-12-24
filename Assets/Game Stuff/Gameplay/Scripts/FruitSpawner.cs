using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    #region Fields

    [Header("Fruit Spawn Configuration")]
    [SerializeField] private GameObject[] fruitPrefabs = null;
    [SerializeField] private Transform fruitSpawnPoint = null;
    [SerializeField] private Transform spawnedFruitsParent = null;


    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        SpawnRandomFruit();
    }

    #endregion

    #region Spawning

    public GameObject SpawnRandomFruit()
    {
        if (fruitPrefabs == null || fruitPrefabs.Length == 0 || fruitSpawnPoint == null)
        {
            return null;
        }

        int randomFruitIndex = Random.Range(0, fruitPrefabs.Length);
        GameObject spawnedFruit = Instantiate(fruitPrefabs[randomFruitIndex], fruitSpawnPoint.position, fruitSpawnPoint.rotation, spawnedFruitsParent);
        Rigidbody2D rb = spawnedFruit.GetComponent<Rigidbody2D>();
        spawnedFruit.SetActive(true);


        return spawnedFruit;
    }

    #endregion
}
