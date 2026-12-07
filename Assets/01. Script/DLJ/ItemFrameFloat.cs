using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class ItemFrameFloat : MonoBehaviour
{
    private const float BobDistance = 5f;
    private const float TiltDegrees = 3f;

    private RectTransform visual;
    private Transform slot;
    private Canvas canvas;
    private Vector2 restPosition;
    private Quaternion restRotation;

    private void Awake()
    {
        visual = (RectTransform)transform;
        slot = visual.parent;
        canvas = GetComponentInParent<Canvas>()?.rootCanvas;
        restPosition = visual.anchoredPosition;
        restRotation = visual.localRotation;
    }

    private void LateUpdate()
    {
        ApplyMotion(Time.unscaledTime);
    }

    private void ApplyMotion(float time)
    {
        float phase = time * 2.4f + slot.GetSiblingIndex() * 0.8f;
        float height = Mathf.Sin(phase) * BobDistance;
        float tilt = Mathf.Sin(phase * 0.8f + 0.65f) * TiltDegrees;

        Vector3 up = canvas != null ? canvas.transform.up : Vector3.up;
        Vector2 localUp = slot.InverseTransformDirection(up);
        visual.anchoredPosition = restPosition + localUp * height;
        visual.localRotation = restRotation * Quaternion.Euler(0f, 0f, tilt);
    }
}
