using System.Collections;
using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    #region Fields

    [Header("Fruit Spawn Configuration")] 
    [SerializeField] private Transform fruitSpawnPoint = null;
    [SerializeField] private Transform spawnedFruitsParent = null;

    [SerializeField] private float minX = -2f;
    [SerializeField] private float maxX = 2f;
    [SerializeField]

    private const int SpawnableCount = 5;  
    public FruitSpawner spawn;
    private GameObject currentFruit = null;
    private Rigidbody2D currentFruitRigidbody = null;
    public bool canDrop = true;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        SpawnRandomFruit();
    }
    #endregion

    #region Spawning

    private void Update()
    {
        // holding: move the spawner
        if (Input.GetMouseButton(0))
        {
            Vector3 pos = fruitSpawnPoint.position;
            pos.x = Mathf.Clamp(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, minX, maxX);
            fruitSpawnPoint.position = pos;

            if (currentFruit != null)
                currentFruit.transform.position = pos;
        }

        // released: drop
        if (Input.GetMouseButtonUp(0))
        {
            DropFruit();
        }
    }
    public GameObject SpawnRandomFruit()
    {
        if (fruitSpawnPoint == null)
        {
            return null;
        }

        int randomFruitIndex = Random.Range(0, SpawnableCount);
        currentFruit = Instantiate(GameManager.Instance.fruitPrefabs[randomFruitIndex], fruitSpawnPoint.position, fruitSpawnPoint.rotation, spawnedFruitsParent);
        currentFruitRigidbody = currentFruit.GetComponent<Rigidbody2D>();

        return currentFruit;
    }

    public void DropFruit()
    {
        if (currentFruitRigidbody == null)
        {
            return;
        }
        canDrop = false;
        StartCoroutine(EnableDrop());
        currentFruitRigidbody.gravityScale = 1f;

        currentFruit = null;
        currentFruitRigidbody = null;
    }
    IEnumerator EnableDrop()
    {
        yield return new WaitForSeconds(2f);
        SpawnRandomFruit();
        canDrop = true;
    }
    public void SpawnMerged(int index, Vector3 position)
    {
        // arrays start at 0, so fruit 1 is element 0
        GameObject fruit = Instantiate(GameManager.Instance.fruitPrefabs[index], position, Quaternion.identity, spawnedFruitsParent);
        fruit.GetComponent<Rigidbody2D>().gravityScale = 1f;
    }

    #endregion
}
