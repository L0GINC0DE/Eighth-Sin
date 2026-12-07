using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class ItemBoxUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RectTransform upperBox;
    [SerializeField] private ScrollRect itemScroll;
    [SerializeField, Min(0f)] private float maxOpenHeight = 505f;
    [SerializeField, Min(0.01f)] private float slideDuration = 0.45f;

    private RectTransform box;
    private RectTransform canvas;
    private Vector2 closedLidPosition;
    private bool isOpen;
    private float openProgress;

    private void Awake()
    {
        box = (RectTransform)transform;
        canvas = (RectTransform)GetComponentInParent<Canvas>().transform;
        closedLidPosition = upperBox.anchoredPosition;
        ItemBoxWheelScroll.Attach(itemScroll);
        itemScroll.gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        GameObject clicked = eventData.pointerCurrentRaycast.gameObject;
        if (clicked != gameObject && clicked != upperBox.gameObject)
            return;

        isOpen = !isOpen;
        itemScroll.StopMovement();
    }

    private void Update()
    {
        if (!isOpen && openProgress == 0f)
            return;

        openProgress = Mathf.MoveTowards(openProgress, isOpen ? 1f : 0f, Time.unscaledDeltaTime / slideDuration);
        float height = Mathf.SmoothStep(0f, GetOpenHeight(), openProgress);
        upperBox.anchoredPosition = closedLidPosition + Vector2.up * height;
        itemScroll.viewport.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        itemScroll.enabled = isOpen && openProgress == 1f;
        itemScroll.gameObject.SetActive(height > 0f);
        if (openProgress == 0f)
            itemScroll.content.anchoredPosition = Vector2.zero;
    }

    private float GetOpenHeight()
    {
        Vector3 lidTop = canvas.InverseTransformPoint(box.TransformPoint(closedLidPosition + upperBox.rect.max));
        Vector3 slideDirection = canvas.InverseTransformVector(box.TransformVector(Vector3.up));
        float spaceAboveLid = canvas.rect.yMax - lidTop.y - 20f;
        return Mathf.Clamp(spaceAboveLid / slideDirection.y, 0f, maxOpenHeight);
    }
}
