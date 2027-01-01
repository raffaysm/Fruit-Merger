using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float topSpace = 0.15f;    // fraction of screen for top HUD
    [SerializeField] private float bottomSpace = 0.12f; // for power-ups
    [SerializeField] private float sidePadding = 0.3f;

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        SpriteRenderer[] parts = container.GetComponentsInChildren<SpriteRenderer>();

        Bounds b = parts[0].bounds;
        foreach (SpriteRenderer part in parts) b.Encapsulate(part.bounds);
        b.Encapsulate(spawnPoint.position + Vector3.up * 0.5f);

        float size = Mathf.Max(b.size.y / (2f * (1f - topSpace - bottomSpace)),
                       (b.size.x + 2f * sidePadding) / (2f * cam.aspect));

        cam.orthographicSize = size;
        float camY = b.min.y + size * (1f - 2f * bottomSpace);
        cam.transform.position = new Vector3(b.center.x, camY, -10f);
    }
}