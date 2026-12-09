using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 아이템 칸 프레임 스프라이트 애니메이션.
/// frames 에 시트 전체를 순서대로 넣으면 framesPerAnimation 개씩 끊어서 애니메이션 하나로 본다.
/// (LightSpace-Sheet: 9장 = 3프레임 x 3종) 칸마다 그중 하나를 랜덤으로 골라 반복 재생한다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public sealed class ItemFrameAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames = System.Array.Empty<Sprite>();
    [SerializeField, Min(1)] private int framesPerAnimation = 3;
    [SerializeField, Min(0.01f)] private float framesPerSecond = 8f;

    private Image image;
    private int startIndex;
    private float timeOffset;

    private int AnimationCount => frames.Length / framesPerAnimation;

    private void Awake()
    {
        image = GetComponent<Image>();
        PickRandomAnimation();
    }

    public void PickRandomAnimation()
    {
        if (AnimationCount == 0) return;

        startIndex = Random.Range(0, AnimationCount) * framesPerAnimation;
        timeOffset = Random.value * framesPerAnimation / framesPerSecond; // 칸끼리 박자가 겹치지 않게
        image.sprite = frames[startIndex];
    }

    private void Update()
    {
        if (AnimationCount == 0) return;

        int frame = (int)((Time.unscaledTime + timeOffset) * framesPerSecond) % framesPerAnimation;
        Sprite next = frames[startIndex + frame];
        if (image.sprite != next) image.sprite = next;
    }
}
