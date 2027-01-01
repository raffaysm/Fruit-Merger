#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class ResetGame
{
    [MenuItem("Tools/Reset Game")]
    private static void DevReset()
    {
        if (Application.isPlaying)
        {
            FruitSpawner.spawner.RestartGame();
        }
        else
        {
            PlayerPrefs.DeleteKey(FruitSpawner.SaveKey);
            PlayerPrefs.Save();
            Debug.Log("Save cleared");
        }
    }
}
#endif