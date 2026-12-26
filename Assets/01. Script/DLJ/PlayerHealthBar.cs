using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class PlayerHealthBar : MonoBehaviour
{
    private const float EmptyFillAmount = 0.153f;
    private const float FullFillAmount = 0.837f;
    private const float MarkerEdgePadding = 2f;

    [SerializeField] private HealthModule playerHealth;
    [SerializeField] private RectTransform marker;

    private Image fillImage;
    private RectTransform markerCanvas;
    private readonly Vector3[] markerCorners = new Vector3[4];
    private Vector2 markerStartOffset;
    private Quaternion markerStartRotation;
    private float markerStartAngle;

    public float FillAmount { get; private set; } = FullFillAmount;

    private void Awake()
    {
        fillImage = GetComponent<Image>();

        if (marker == null)
            return;

        markerStartOffset = marker.anchoredPosition;
        markerStartRotation = marker.localRotation;
        markerStartAngle = Mathf.Atan2(markerStartOffset.y, markerStartOffset.x) * Mathf.Rad2Deg;

        Canvas canvas = marker.GetComponentInParent<Canvas>();
        if (canvas != null)
            markerCanvas = (RectTransform)canvas.rootCanvas.transform;
    }

    private void LateUpdate()
    {
        if (playerHealth == null)
            return;

        int maxHealth = Mathf.Max(1, playerHealth.MaxHealth);
        int currentHealth = Mathf.Clamp(playerHealth.CurrentHealth, 0, maxHealth);
        float healthRatio = currentHealth / (float)maxHealth;
        FillAmount = Mathf.Lerp(EmptyFillAmount, FullFillAmount, healthRatio);
        fillImage.fillAmount = FillAmount;

        if (marker != null)
            UpdateMarker(currentHealth, maxHealth);
    }

    private void UpdateMarker(int currentHealth, int maxHealth)
    {
        float originAngle = (fillImage.fillOrigin - (int)Image.Origin360.Right) * 90f;
        float sweep = fillImage.fillClockwise ? -360f : 360f;
        float edgeAngle = originAngle + fillImage.fillAmount * sweep;
        float positionAngle = Mathf.DeltaAngle(markerStartAngle, edgeAngle);
        bool isFullHealth = currentHealth == maxHealth;
        Quaternion rotation = isFullHealth ? Quaternion.identity : Quaternion.AngleAxis(positionAngle, Vector3.forward);
        if (currentHealth == 0)
            marker.localRotation = Quaternion.identity;
        else
            marker.localRotation = rotation * markerStartRotation;

        Vector2 targetPosition = rotation * markerStartOffset;
        marker.anchoredPosition = markerCanvas != null ? KeepMarkerInsideCanvas(targetPosition) : targetPosition;
    }

    private Vector2 KeepMarkerInsideCanvas(Vector2 targetPosition)
    {
        Transform parent = marker.parent;
        Vector2 currentPosition = markerCanvas.InverseTransformPoint(marker.position);
        Vector2 currentOffset = markerCanvas.InverseTransformVector(parent.TransformVector(marker.anchoredPosition));
        Vector2 orbitCenter = currentPosition - currentOffset;
        Vector2 targetOffset = markerCanvas.InverseTransformVector(parent.TransformVector(targetPosition));
        marker.GetWorldCorners(markerCorners);

        Vector2 cornerMin = Vector2.positiveInfinity;
        Vector2 cornerMax = Vector2.negativeInfinity;
        foreach (Vector3 corner in markerCorners)
        {
            Vector2 offset = (Vector2)markerCanvas.InverseTransformPoint(corner) - currentPosition;
            cornerMin = Vector2.Min(cornerMin, offset);
            cornerMax = Vector2.Max(cornerMax, offset);
        }

        Rect bounds = markerCanvas.rect;
        Vector2 padding = Vector2.one * MarkerEdgePadding;
        Vector2 min = bounds.min + padding - orbitCenter - cornerMin;
        Vector2 max = bounds.max - padding - orbitCenter - cornerMax;
        Vector2 visibleOffset = FindVisibleOrbitOffset(targetOffset, min, max);
        return parent.InverseTransformVector(markerCanvas.TransformVector(visibleOffset));
    }

    private static Vector2 FindVisibleOrbitOffset(Vector2 target, Vector2 min, Vector2 max)
    {
        var best = new Vector2(ClampToBounds(target.x, min.x, max.x), ClampToBounds(target.y, min.y, max.y));
        if (best == target)
            return target;

        float radiusSquared = target.sqrMagnitude;
        float bestDistance = float.PositiveInfinity;
        CheckEdge(min.x, vertical: true);
        CheckEdge(max.x, vertical: true);
        CheckEdge(min.y, vertical: false);
        CheckEdge(max.y, vertical: false);
        return best;

        void CheckEdge(float coordinate, bool vertical)
        {
            float remaining = radiusSquared - coordinate * coordinate;
            if (remaining < 0f)
                return;

            float opposite = Mathf.Sqrt(remaining);
            CheckPoint(vertical ? new Vector2(coordinate, opposite) : new Vector2(opposite, coordinate));
            CheckPoint(vertical ? new Vector2(coordinate, -opposite) : new Vector2(-opposite, coordinate));
        }

        void CheckPoint(Vector2 point)
        {
            if (point.x < min.x || point.x > max.x || point.y < min.y || point.y > max.y)
                return;

            float distance = (target - point).sqrMagnitude;
            if (distance >= bestDistance)
                return;

            best = point;
            bestDistance = distance;
        }
    }

    private static float ClampToBounds(float value, float min, float max)
    {
        return min <= max ? Mathf.Clamp(value, min, max) : (min + max) * 0.5f;
    }
}
