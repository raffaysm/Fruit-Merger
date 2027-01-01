using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FruitBlink : MonoBehaviour
{
    [SerializeField] private Sprite eyesOpen;
    [SerializeField] private Sprite eyesClosed;
    [SerializeField] private float blinkDuration = 0.15f;

    private IEnumerator Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(5f, 7f));
            sr.sprite = eyesClosed;
            yield return new WaitForSeconds(blinkDuration);
            sr.sprite = eyesOpen;
        }
    }
}