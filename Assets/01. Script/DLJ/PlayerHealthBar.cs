using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class PlayerHealthBar : MonoBehaviour
{
    private const float RightEdgeFill = 0.25f;
    private const float LeftEdgeFill = 0.75f;

    [SerializeField] private HealthModule playerHealth;
    [SerializeField, Range(0f, 0.49f)] private float hiddenFillPerSide;
    [SerializeField] private RectTransform marker;

    private Image fillImage;
    private Vector2 markerStartOffset;
    private Quaternion markerStartRotation;
    private float markerAngle;

    private void Awake()
    {
        fillImage = GetComponent<Image>();

        if (marker == null)
            return;

        markerStartOffset = marker.anchoredPosition;
        markerStartRotation = marker.localRotation;
    }

    private void LateUpdate()
    {
        if (playerHealth == null)
            return;

        int maxHealth = Mathf.Max(1, playerHealth.MaxHealth);
        int currentHealth = Mathf.Clamp(playerHealth.CurrentHealth, 0, maxHealth);
        float healthRatio = currentHealth / (float)maxHealth;
        fillImage.fillAmount = healthRatio > 0f && healthRatio < 1f
            ? Mathf.Lerp(hiddenFillPerSide, 1f - hiddenFillPerSide, healthRatio)
            : healthRatio;

        if (marker != null)
            UpdateMarker();
    }

    private void UpdateMarker()
    {
        // The bottom-origin, counterclockwise gauge crosses its upper half between 25% and 75% fill.
        float visibleFill = Mathf.Clamp(fillImage.fillAmount, RightEdgeFill, LeftEdgeFill);
        float angle = (visibleFill - LeftEdgeFill) * 360f;
        if (markerAngle == angle)
            return;

        markerAngle = angle;
        Quaternion rotation = Quaternion.AngleAxis(markerAngle, Vector3.forward);
        marker.anchoredPosition = rotation * markerStartOffset;
        marker.localRotation = rotation * markerStartRotation;
    }
}
