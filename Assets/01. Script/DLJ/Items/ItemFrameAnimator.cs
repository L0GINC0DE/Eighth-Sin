using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 아이템 칸 프레임 스프라이트 애니메이션.
/// (LightSpace-Sheet: 9장 = 3프레임 x 3종) 칸마다 그중 하나를 랜덤으로 골라 반복 재생한다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public sealed class ItemFrameAnimator : SpriteSheetAnimator
{
    protected override void Awake()
    {
        base.Awake();
        PickRandomAnimation();
    }

    public void PickRandomAnimation()
    {
        Play(Random.Range(0, AnimationCount), Random.value * AnimationDuration); // 칸끼리 박자가 겹치지 않게
    }
}
