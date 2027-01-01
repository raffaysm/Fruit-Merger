using System.Collections.Generic;
using UnityEngine;

public class GameOverTrigger : MonoBehaviour
{
    [SerializeField] private float timeLimit = 10f;

    private readonly Dictionary<Collider2D, float> enterTimes = new Dictionary<Collider2D, float>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fruit")) enterTimes[other] = Time.time;
    }

    private void OnTriggerExit2D(Collider2D other) => enterTimes.Remove(other);

    private void Update()
    {
        foreach (var fruit in enterTimes)
        {
            // skip fruits that have been merged or removed
            if (fruit.Key == null || !fruit.Key.gameObject.activeInHierarchy) continue;

            if (Time.time - fruit.Value >= timeLimit)
            {
                GameOver();
                break;
            }
        }
    }

    private void GameOver()
    {
        enterTimes.Clear(); // so it only fires once
        Time.timeScale = 0f;
        AudioManager.am.GameOver();
        UIManager.ui.Open(Menu.GameOver);
    }
}