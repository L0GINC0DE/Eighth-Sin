using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class ItemBoxWheelScroll : MonoBehaviour, IScrollHandler, IInitializePotentialDragHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private const float WheelDampingTime = 0.04f;

    private ScrollRect scrollRect;
    private PointerEventData wheelEvent;
    private Vector2 pendingDelta;
    private bool isDragging;

    public static void Attach(ScrollRect scrollRect)
    {
        // The transparent surface receives wheel input in empty areas and from all content children.
        var input = new GameObject("Wheel Input", typeof(RectTransform), typeof(Image), typeof(ItemBoxWheelScroll));
        input.layer = scrollRect.gameObject.layer;
        var surface = (RectTransform)input.transform;
        surface.SetParent(scrollRect.viewport, false);
        surface.anchorMin = Vector2.zero;
        surface.anchorMax = Vector2.one;
        surface.offsetMin = surface.offsetMax = Vector2.zero;
        input.GetComponent<Image>().color = Color.clear;
        input.GetComponent<ItemBoxWheelScroll>().scrollRect = scrollRect;
        scrollRect.content.SetParent(surface, false);
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (!scrollRect.isActiveAndEnabled || isDragging)
            return;

        wheelEvent ??= new PointerEventData(EventSystem.current);
        scrollRect.StopMovement();
        pendingDelta += eventData.scrollDelta;
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            pendingDelta = Vector2.zero;

        scrollRect.OnInitializePotentialDrag(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !scrollRect.isActiveAndEnabled)
            return;

        isDragging = true;
        scrollRect.OnBeginDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        scrollRect.OnDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            isDragging = false;

        scrollRect.OnEndDrag(eventData);
    }

    private void OnDisable()
    {
        pendingDelta = Vector2.zero;
        isDragging = false;
    }

    private void Update()
    {
        Advance(Time.unscaledDeltaTime);
    }

    private void Advance(float deltaTime)
    {
        if (!scrollRect.isActiveAndEnabled)
            pendingDelta = Vector2.zero;

        if (pendingDelta == Vector2.zero || deltaTime <= 0f)
            return;

        float fraction = pendingDelta.sqrMagnitude < 0.0001f ? 1f : 1f - Mathf.Exp(-deltaTime / WheelDampingTime);
        wheelEvent.scrollDelta = pendingDelta * fraction;
        pendingDelta -= wheelEvent.scrollDelta;

        Vector2 previousPosition = scrollRect.content.anchoredPosition;
        scrollRect.OnScroll(wheelEvent);
        if (scrollRect.content.anchoredPosition == previousPosition)
            pendingDelta = Vector2.zero;
    }
}
