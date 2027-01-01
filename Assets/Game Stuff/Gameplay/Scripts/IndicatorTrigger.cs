using System.Collections.Generic;
using UnityEngine;

public class IndicatorTrigger : MonoBehaviour
{
    [SerializeField] private float delay = 2.5f;

    public GameObject indicator = null;
    private readonly Dictionary<Collider2D, float> enterTimes = new Dictionary<Collider2D, float>();

    private void Awake()
    {
        indicator.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fruit")) enterTimes[other] = Time.time;
    }

    private void OnTriggerExit2D(Collider2D other) => enterTimes.Remove(other);

    private void Update()
    {
        bool show = false;

        foreach (float enterTime in enterTimes.Values)
            if (Time.time - enterTime >= delay) show = true;

        indicator.SetActive(show);
    }
}