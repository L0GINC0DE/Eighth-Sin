using UnityEngine;

/// <summary>
/// 플레이어 전용 침식도. HealthModule을 뒤집어서 본다.
/// 침식도 = MaxHealth - CurrentHealth, 100%(= CurrentHealth 0)가 되면 사망.
/// 피격(TakeDamage)은 그대로 침식도 증가로 동작하니까 Attacker 등 기존 코드는 손댈 필요 없음.
/// </summary>
public class ErosionModule : HealthModule
{
    public int MaxErosion => MaxHealth;
    public int Erosion => MaxHealth - CurrentHealth;
    public float ErosionRatio => Erosion / (float)Mathf.Max(1, MaxErosion);
    public int ErosionPercent => Mathf.RoundToInt(ErosionRatio * 100f);

    // 상점: 침식도를 대가로 받는 경우. 100%에 닿는 결제는 막는다.
    public bool CanAddErosion(int amount)
        => amount >= 0 && !IsDead && Erosion + amount < MaxErosion;

    public bool TryAddErosion(int amount)
    {
        if (!CanAddErosion(amount)) return false;
        ChangeErosion(amount);
        return true;
    }

    // 상점: 쌓인 침식도를 재화처럼 소모하는 경우.
    public bool CanSpendErosion(int amount)
        => amount >= 0 && !IsDead && Erosion >= amount;

    public bool TrySpendErosion(int amount)
    {
        if (!CanSpendErosion(amount)) return false;
        ChangeErosion(-amount);
        return true;
    }

    // 획득처(적 처치, 퀘스트 보상 등)는 미정. 일단 열어만 둠.
    public void ReduceErosion(int amount)
    {
        if (amount <= 0 || IsDead) return;
        ChangeErosion(-Mathf.Min(amount, Erosion));
    }

    private void ChangeErosion(int delta)
    {
        if (delta == 0) return;
        SetHealth(CurrentHealth - delta);
    }
}
