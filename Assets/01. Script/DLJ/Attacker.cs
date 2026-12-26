using UnityEngine;

[DisallowMultipleComponent]
public class Attacker : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 10;

    [Tooltip("기본 공격 사거리. 플레이어가 적을 때릴 때만 검사한다")]
    [SerializeField, Min(1)] private int range = 1;

    public int Range => range;

    public void SetDamage(int value) => damage = Mathf.Max(0, value);

    public bool Attack(BattleUnit target)
    {
        if (!isActiveAndEnabled || damage <= 0)
            return false;
        if (target == null || !target.IsAlive)
            return false;

        target.HealthCompo.TakeDamage(damage);
        return true;
    }
}
