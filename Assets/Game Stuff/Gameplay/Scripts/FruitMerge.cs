using System.Collections;
using UnityEngine;
using Voodoo.Utils;

public class FruitMerge : MonoBehaviour
{
    public int index = 0;
    public int mergeScore = 0;
    private bool merged = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        FruitMerge other = collision.gameObject.GetComponent<FruitMerge>();

        if (other == null || other.index != index) return;
        if (merged || other.merged || index >= GameManager.gm.fruitPrefabs.Length - 1) return;

        merged = true;
        other.merged = true;
        StartCoroutine(Merge(other));
    }

    private IEnumerator Merge(FruitMerge other)
    {
        yield return new WaitForSeconds(0.05f);

        if (other == null) yield break;

        Vector3 middle = (transform.position + other.transform.position) / 2f;
        FruitSpawner.spawner.SpawnMerged(index + 1, middle);
        AudioManager.am.Merge();
        HapticsManager.Play(HapticTypes.HeavyImpact);
        GameManager.gm.UpdateScore(mergeScore);
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}