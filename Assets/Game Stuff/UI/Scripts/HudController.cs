using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HudController : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [SerializeField] private Button click;

    private FruitSpawner spawner;

    void Awake()
    {
        spawner = FindFirstObjectByType<FruitSpawner>();
        click.onClick.AddListener(Tap);
    }

    // tap: move there and drop
    private void Tap()
    {
        spawner.MoveTo(Input.mousePosition.x);
        spawner.DropFruit();
    }

    // drag: follow the finger
    public void OnDrag(PointerEventData e)
    {
        if (StartedOnDropButton(e)) spawner.MoveTo(e.position.x);
    }

    // release after dragging: drop
    public void OnEndDrag(PointerEventData e)
    {
        if (StartedOnDropButton(e)) spawner.DropFruit();
    }

    private bool StartedOnDropButton(PointerEventData e) =>
        e.pointerPressRaycast.gameObject.transform.IsChildOf(click.transform);
    public void Settings()
    {
        UIManager.ui.Open(Menu.Settings);
    }
}