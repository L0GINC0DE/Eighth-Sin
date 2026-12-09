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
    [Tooltip("다 열렸을 때 상자(이 오브젝트) 흔들림 배율. 1이면 그대로.")]
    [SerializeField, Range(0f, 1f)] private float openSwayScale = 0.35f;

    private const float TopMargin = 20f;

    private RectTransform box;
    private RectTransform canvas;
    private Vector2[] lidOutline;
    private ItemFrameFloat boxFloat;
    private Vector2 closedLidPosition;
    private bool isOpen;
    private float openProgress;

    private void Awake()
    {
        box = (RectTransform)transform;
        canvas = (RectTransform)GetComponentInParent<Canvas>().transform;
        closedLidPosition = upperBox.anchoredPosition;
        lidOutline = BuildLidOutline();
        boxFloat = GetComponent<ItemFrameFloat>();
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
        if (boxFloat != null)
            boxFloat.SwayScale = Mathf.Lerp(1f, openSwayScale, openProgress);

        itemScroll.enabled = isOpen && openProgress == 1f;
        itemScroll.gameObject.SetActive(height > 0f);
        if (openProgress == 0f)
            itemScroll.content.anchoredPosition = Vector2.zero;
    }

    private float GetOpenHeight()
    {
        Vector3 slideDirection = canvas.InverseTransformVector(box.TransformVector(Vector3.up));
        float spaceAboveLid = canvas.rect.yMax - GetClosedLidTop() - TopMargin;
        return Mathf.Clamp(spaceAboveLid / slideDirection.y, 0f, maxOpenHeight);
    }

    // 닫힌 뚜껑에서 실제로 그려지는 부분 중 가장 높은 점의 캔버스 y. 기울기까지 반영된다.
    private float GetClosedLidTop()
    {
        float top = float.MinValue;
        foreach (Vector2 point in lidOutline)
        {
            Vector3 canvasPoint = canvas.InverseTransformPoint(box.TransformPoint(closedLidPosition + point));
            top = Mathf.Max(top, canvasPoint.y);
        }
        return top;
    }

    // 뚜껑 스프라이트의 Tight 메시 꼭짓점(투명 여백 제외)을 upperBox 로컬 좌표로 바꿔 둔다. 스프라이트가 없으면 rect 네 모서리.
    private Vector2[] BuildLidOutline()
    {
        Rect rect = upperBox.rect;
        Image lidImage = upperBox.GetComponent<Image>();
        Sprite sprite = lidImage != null ? lidImage.sprite : null;
        if (sprite == null || sprite.vertices.Length == 0)
            return new[] { rect.min, rect.max, new Vector2(rect.xMin, rect.yMax), new Vector2(rect.xMax, rect.yMin) };

        Vector2 spriteMin = -sprite.pivot / sprite.pixelsPerUnit;
        Vector2 spriteSize = sprite.rect.size / sprite.pixelsPerUnit;
        Vector2[] vertices = sprite.vertices;
        var outline = new Vector2[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector2 normalized = (vertices[i] - spriteMin) / spriteSize;
            outline[i] = rect.min + Vector2.Scale(rect.size, normalized);
        }
        return outline;
    }
}
