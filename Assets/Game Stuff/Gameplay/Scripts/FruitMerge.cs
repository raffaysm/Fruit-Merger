using UnityEngine;

public class FruitMerge : MonoBehaviour
{
    public int index; // 1 to 11

    private bool merged;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        FruitMerge other = collision.gameObject.GetComponent<FruitMerge>();

        if (other == null || other.index != index) return;
        if (merged || other.merged || index >= 11) return;

        merged = true;
        other.merged = true;

        Vector3 middle = (transform.position + other.transform.position) / 2f;
        FindFirstObjectByType<FruitSpawner>().SpawnMerged(index + 1, middle);

        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}