using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 헤일로 애니메이션. (AngelRing-Sheet: 20장 = 4프레임 x 5종)
/// 체력바 끝이 프레임의 칸막이를 지날 때마다 다음 헤일로로 넘어가고, 회복하면 되돌아온다.
/// 칸막이가 헤일로 종류보다 많으면 마지막 헤일로를 유지한다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Image))]
public sealed class HaloAnimator : SpriteSheetAnimator
{
    [SerializeField] private PlayerHealthBar healthBar;
    [Tooltip("체력바 프레임에 그려진 칸막이 위치 (체력바 Image의 fillAmount 기준)")]
    [SerializeField] private float[] dividerFillAmounts = { 0.75f, 0.613f, 0.5f, 0.387f, 0.25f };

    protected override void Update()
    {
        if (healthBar != null)
            Play(CountPassedDividers(healthBar.FillAmount));

        base.Update();
    }

    private int CountPassedDividers(float fillAmount)
    {
        int count = 0;
        foreach (float divider in dividerFillAmounts)
        {
            if (fillAmount < divider)
                count++;
        }
        return count;
    }
}
