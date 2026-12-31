using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FruitMerge : MonoBehaviour
{
    public int index = 0;
    public int mergeScore = 0;
    private bool merged = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        FruitMerge other = collision.gameObject.GetComponent<FruitMerge>();

        if (other == null || other.index != index) return;
        if (merged || other.merged || index >= 11) return;

        merged = true;
        other.merged = true;
        StartCoroutine(Merge(other));
    }
    private IEnumerator Merge(FruitMerge other)
    {
        yield return new WaitForSeconds(0.05f);

        Vector3 middle = (transform.position + other.transform.position) / 2f;
        FindFirstObjectByType<FruitSpawner>().SpawnMerged(index + 1, middle);
        AudioManager.am.Merge();
        GameManager.gm.UpdateScore(mergeScore);
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}