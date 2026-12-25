using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 글로우 이미지의 알파를 천천히 왕복시켜 은은하게 빛나는 느낌을 낸다.
/// 빛낼 이미지 뒤에 깔린 글로우 Image 에 붙인다. 색은 Image 의 Color 를 그대로 쓴다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public sealed class UIGlowPulse : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.35f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 0.65f;
    [Tooltip("어두워졌다가 다시 어두워질 때까지 걸리는 시간(초)")]
    [SerializeField, Min(0.1f)] private float cycleDuration = 2f;

    private Image image;
    private Tween pulse;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        Color color = image.color;
        color.a = minAlpha;
        image.color = color;

        pulse = image.DOFade(maxAlpha, cycleDuration * 0.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        pulse?.Kill();
        pulse = null;
    }
}
