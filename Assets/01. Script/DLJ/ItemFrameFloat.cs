using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class ItemFrameFloat : MonoBehaviour
{
    [SerializeField] private float bobDistance = 5f;
    [SerializeField] private float tiltDegrees = 3f;
    [SerializeField] private float speed = 2.4f;
    [SerializeField] private float phaseOffset;

    // 부모에도 ItemFrameFloat가 있을 때, 처음 자리에서 이만큼 멀어지면 부모 흔들림을 완전히 상쇄하고 따로 흔들린다.
    // (예: 상자 뚜껑이 열릴수록 아래 상자와 분리돼 보이게) 0이면 항상 부모를 따라간다.
    [SerializeField, Min(0f)] private float detachDistance = 150f;

    // 완전히 분리됐을 때(열렸을 때) 자기 흔들림 크기 배율. 1이면 그대로, 작을수록 얌전해진다.
    [SerializeField, Range(0f, 1f)] private float detachedSwayScale = 0.35f;

    private RectTransform visual;
    private Transform slot;
    private Canvas canvas;
    private ItemFrameFloat parentFloat;
    private Vector2 restPosition;

    // 다른 스크립트(ItemBoxUI 등)가 위치/회전을 바꾸면 그 값을 새 기준으로 삼고, 흔들림은 그 위에 더하기만 한다.
    private Vector2 basePosition;
    private Quaternion baseRotation;
    private Vector2 appliedPosition;
    private Quaternion appliedRotation;

    // 외부(ItemBoxUI 등)에서 흔들림 크기를 줄이고 싶을 때 쓰는 배율. 1 = 원래 크기.
    public float SwayScale { get; set; } = 1f;

    private void Awake()
    {
        visual = (RectTransform)transform;
        slot = visual.parent;
        canvas = GetComponentInParent<Canvas>()?.rootCanvas;
        parentFloat = slot != null ? slot.GetComponent<ItemFrameFloat>() : null;
        restPosition = appliedPosition = basePosition = visual.anchoredPosition;
        appliedRotation = baseRotation = visual.localRotation;
    }

    private void LateUpdate()
    {
        SyncBase();
        ApplyMotion(Time.unscaledTime);
    }

    private void SyncBase()
    {
        if (visual.anchoredPosition != appliedPosition)
            basePosition = visual.anchoredPosition;
        if (visual.localRotation != appliedRotation)
            baseRotation = visual.localRotation;
    }

    private void ApplyMotion(float time)
    {
        GetSway(time, out float height, out float tilt);

        float detach = GetDetachWeight();
        float swayScale = Mathf.Lerp(1f, detachedSwayScale, detach);
        height *= swayScale;
        tilt *= swayScale;

        float parentTilt = 0f;
        Vector2 parentOffset = Vector2.zero;
        if (detach > 0f)
        {
            parentFloat.GetSway(time, out float parentHeight, out parentTilt);
            parentOffset = parentFloat.GetSwayOffsetInOwnSpace(parentHeight) * detach;
            parentTilt *= detach;
        }

        // 부모가 지금 기울어진 만큼 되돌린 좌표계에서 계산한 뒤, 다시 부모 기울기를 빼서 상쇄한다.
        Quaternion parentSway = Quaternion.Euler(0f, 0f, parentTilt);
        Quaternion cancelParent = Quaternion.Inverse(parentSway);
        Vector2 localUp = parentSway * GetLocalUp();
        Vector2 desired = basePosition + localUp * height - parentOffset;

        visual.anchoredPosition = appliedPosition = cancelParent * desired;
        visual.localRotation = appliedRotation = cancelParent * baseRotation * Quaternion.Euler(0f, 0f, tilt);
    }

    private float GetDetachWeight()
    {
        if (parentFloat == null || detachDistance <= 0f)
            return 0f;
        return Mathf.Clamp01((basePosition - restPosition).magnitude / detachDistance);
    }

    private void GetSway(float time, out float height, out float tilt)
    {
        float phase = time * speed + slot.GetSiblingIndex() * 0.8f + phaseOffset;
        height = Mathf.Sin(phase) * bobDistance * SwayScale;
        tilt = Mathf.Sin(phase * 0.8f + 0.65f) * tiltDegrees * SwayScale;
    }

    // slot 좌표계 기준 화면 위쪽 방향.
    private Vector2 GetLocalUp()
    {
        Vector3 up = canvas != null ? canvas.transform.up : Vector3.up;
        return slot.InverseTransformDirection(up);
    }

    // 이 오브젝트가 흔들려서 움직인 거리를, 흔들림 전 자기 회전 기준 좌표로 돌려준다.
    private Vector2 GetSwayOffsetInOwnSpace(float height)
    {
        return Quaternion.Inverse(baseRotation) * (GetLocalUp() * height);
    }
}
