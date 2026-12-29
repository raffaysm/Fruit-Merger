using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject[] fruitPrefabs;

    private void Awake()
    {
        Instance = this;
    }
}