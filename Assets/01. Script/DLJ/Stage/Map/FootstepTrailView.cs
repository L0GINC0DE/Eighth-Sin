using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 맵에서 플레이어 위치부터 갈 수 있는 노드들까지, 걸어가듯 발자국을 하나씩 찍는다.
/// 왼발 그림 한 장만 쓰고 오른발은 좌우로 뒤집어서 그린다.
/// </summary>
[DisallowMultipleComponent]
public sealed class FootstepTrailView : MonoBehaviour
{
    [Tooltip("위를 향한 왼발 그림")]
    [SerializeField] private Sprite leftFootSprite;
    [SerializeField] private Color color = new(1f, 1f, 1f, 0.8f);

    [Header("배치")]
    [Tooltip("발자국 그림의 한 변 길이")]
    [SerializeField, Min(1f)] private float footSize = 64f;
    [Tooltip("한 걸음의 길이. 거리에 딱 맞게 조금 늘어날 수 있다")]
    [SerializeField, Min(1f)] private float stride = 45f;
    [Tooltip("걷는 선에서 발이 좌우로 벌어지는 거리")]
    [SerializeField, Min(0f)] private float sideOffset = 16f;
    [Tooltip("플레이어 중심에서 첫 발자국까지의 거리")]
    [SerializeField, Min(0f)] private float startMargin = 230f;
    [Tooltip("마지막 발자국에서 노드 중심까지의 거리")]
    [SerializeField, Min(0f)] private float endMargin = 120f;

    [Header("시간 (초)")]
    [Tooltip("다음 발자국이 찍힐 때까지")]
    [SerializeField, Min(0.01f)] private float stepInterval = 0.25f;
    [Tooltip("발자국 하나가 찍힌 뒤 흐려지기 시작할 때까지")]
    [SerializeField, Min(0f)] private float holdDuration = 1f;
    [Tooltip("흐려져서 사라지는 데 걸리는 시간")]
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.5f;
    [Tooltip("모두 사라진 뒤 다시 걷기 시작할 때까지")]
    [SerializeField, Min(0f)] private float restDuration = 0.3f;

    private readonly struct Footprint
    {
        public readonly Image Image;
        public readonly int Order; // 자기 길에서 몇 번째 걸음인지

        public Footprint(Image image, int order)
        {
            Image = image;
            Order = order;
        }
    }

    private readonly List<Image> pool = new();
    private readonly List<Footprint> footprints = new();

    private RectTransform root;
    private float startTime;
    private int longestStepCount;

    private void Update()
    {
        if (footprints.Count == 0 || root == null || !root.gameObject.activeInHierarchy) return;

        // 길마다 걸음 수가 달라도 다 같이 출발하도록 가장 긴 길에 맞춘다
        float cycle = (longestStepCount - 1) * stepInterval + holdDuration + fadeDuration + restDuration;
        float time = Mathf.Repeat(Time.unscaledTime - startTime, cycle);
        foreach (Footprint footprint in footprints)
            SetAlpha(footprint.Image, GetVisibility(time - footprint.Order * stepInterval));
    }

    /// <summary>이전 발자국을 지우고 새로 걷기 시작한다. 좌표는 content 의 아래쪽 가운데가 원점</summary>
    public void Show(RectTransform content, Vector2 from, IEnumerable<Vector2> destinations)
    {
        Clear();
        if (leftFootSprite == null || content == null) return;

        SetUpRoot(content);
        foreach (Vector2 destination in destinations)
            AddTrail(from, destination);
        startTime = Time.unscaledTime;
    }

    private void Clear()
    {
        foreach (Footprint footprint in footprints)
            footprint.Image.gameObject.SetActive(false);

        footprints.Clear();
        longestStepCount = 0;
    }

    private void SetUpRoot(RectTransform content)
    {
        if (root == null)
            root = (RectTransform)new GameObject("Footsteps", typeof(RectTransform)).transform;

        root.SetParent(content, false);
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 0f);
        root.sizeDelta = Vector2.zero;
        root.anchoredPosition = Vector2.zero;
        // 노드와 플레이어 아이콘 뒤에 깔린다
        root.SetAsFirstSibling();
    }

    private void AddTrail(Vector2 from, Vector2 to)
    {
        float length = Vector2.Distance(from, to) - startMargin - endMargin;
        if (length < 0f) return;

        Vector2 direction = (to - from).normalized;
        var leftSide = new Vector2(-direction.y, direction.x);
        Quaternion rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, direction));

        int stepCount = Mathf.FloorToInt(length / stride) + 1;
        float step = stepCount > 1 ? length / (stepCount - 1) : 0f;
        longestStepCount = Mathf.Max(longestStepCount, stepCount);

        for (int i = 0; i < stepCount; i++)
        {
            float side = i % 2 == 0 ? 1f : -1f; // 왼발이 +, 오른발이 -
            Image image = GetImage(footprints.Count);
            RectTransform rect = image.rectTransform;
            rect.anchoredPosition = from + direction * (startMargin + i * step) + leftSide * (side * sideOffset);
            rect.localRotation = rotation;
            rect.localScale = new Vector3(side, 1f, 1f);
            SetAlpha(image, 0f);
            footprints.Add(new Footprint(image, i));
        }
    }

    private Image GetImage(int index)
    {
        if (index == pool.Count)
        {
            var created = new GameObject("Footstep", typeof(RectTransform)).AddComponent<Image>();
            created.transform.SetParent(root, false);
            created.raycastTarget = false;
            pool.Add(created);
        }

        Image image = pool[index];
        image.sprite = leftFootSprite;
        image.rectTransform.sizeDelta = Vector2.one * footSize;
        image.gameObject.SetActive(true);
        return image;
    }

    /// <param name="age">찍힌 뒤 지난 시간. 아직 안 찍혔으면 음수</param>
    private float GetVisibility(float age) =>
        age < 0f ? 0f : 1f - Mathf.Clamp01((age - holdDuration) / fadeDuration);

    private void SetAlpha(Image image, float visibility)
    {
        Color next = color;
        next.a *= visibility;
        image.color = next;
    }
}
