using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 스프라이트 시트 반복 재생 공통 부분.
/// frames 에 시트 전체를 순서대로 넣으면 framesPerAnimation 개씩 끊어서 애니메이션 하나로 본다.
/// 어떤 애니메이션을 재생할지는 자식 클래스가 Play 로 고른다.
/// 같은 오브젝트의 Image(UI) 또는 SpriteRenderer(월드)에 그린다.
/// </summary>
public abstract class SpriteSheetAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames = System.Array.Empty<Sprite>();
    [SerializeField, Min(1)] private int framesPerAnimation = 3;
    [SerializeField, Min(0.01f)] private float framesPerSecond = 8f;

    private Image image;
    private SpriteRenderer spriteRenderer;
    private int startIndex;
    private float timeOffset;

    protected int AnimationCount => frames.Length / framesPerAnimation;
    protected float AnimationDuration => framesPerAnimation / framesPerSecond;

    protected virtual void Awake()
    {
        image = GetComponent<Image>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void Update()
    {
        ShowCurrentFrame();
    }

    protected void Play(int animationIndex, float startTimeOffset = 0f)
    {
        if (AnimationCount == 0) return;

        startIndex = Mathf.Clamp(animationIndex, 0, AnimationCount - 1) * framesPerAnimation;
        timeOffset = startTimeOffset;
    }

    protected void SetSheet(Sprite[] sheetFrames, int framesPerRow)
    {
        frames = sheetFrames;
        framesPerAnimation = Mathf.Max(1, framesPerRow);
    }

    private void ShowCurrentFrame()
    {
        if (AnimationCount == 0) return;

        int frame = (int)((Time.unscaledTime + timeOffset) * framesPerSecond) % framesPerAnimation;
        Sprite next = frames[startIndex + frame];
        if (image != null && image.sprite != next) image.sprite = next;
        if (spriteRenderer != null && spriteRenderer.sprite != next) spriteRenderer.sprite = next;
    }
}
