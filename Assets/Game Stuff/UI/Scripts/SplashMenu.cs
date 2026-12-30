using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SplashMenu : MonoBehaviour
{
    [SerializeField] private float loadTime = 2f;
    [SerializeField] private Image fillImage = null;

    private const float MaxFrameStep = 0.05f;

    private IEnumerator Start()
    {
        // Random checkpoints, sorted so the bar only ever moves forward
        float[] times = new float[6];
        float[] values = new float[6];
        times[5] = 1f;
        values[5] = 1f;

        for (int i = 1; i <= 4; i++)
        {
            times[i] = Random.Range(0.1f, 0.9f);
            values[i] = Random.Range(0.1f, 0.9f);
        }

        System.Array.Sort(times, 1, 4);
        System.Array.Sort(values, 1, 4);

        float wallStart = Time.realtimeSinceStartup;
        float elapsed = 0f;
        int frames = 0;

        SetProgress(0f);
        yield return null;

        while (elapsed < loadTime)
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, MaxFrameStep);
            frames++;

            float x = Mathf.Clamp01(elapsed / (loadTime * 0.9f));
            SetProgress(Evaluate(x, times, values));
            yield return null;
        }

        Debug.Log("[Splash] wall time " + (Time.realtimeSinceStartup - wallStart) + "s, frames " + frames);

        SetProgress(1f);
        yield return null;
        UIManager.ui.TitleScreen();
    }

    private float Evaluate(float x, float[] times, float[] values)
    {
        for (int i = 1; i < times.Length; i++)
        {
            if (x <= times[i])
            {
                float span = Mathf.Max(times[i] - times[i - 1], 0.0001f);
                return Mathf.Lerp(values[i - 1], values[i], (x - times[i - 1]) / span);
            }
        }

        return 1f;
    }

    private void SetProgress(float value)
    {
        fillImage.fillAmount = value;
    }
}