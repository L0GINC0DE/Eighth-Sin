using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 모든 적의 공통 스크립트. EnemySO 의 체력/공격력/패시브를 실제 컴포넌트에 적용한다.
/// 전용 기능이 없는 적은 이것만 붙이고, 있는 적은 상속해서 쓴다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(BattleUnit), typeof(Attacker), typeof(HealthModule))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemySO data;

    private readonly List<IDisposable> activePassives = new();

    public EnemySO Data => data;
    protected BattleUnit Unit { get; private set; }
    protected Attacker AttackCompo { get; private set; }
    protected HealthModule HealthCompo { get; private set; }

    protected virtual void Awake()
    {
        Unit = GetComponent<BattleUnit>();
        AttackCompo = GetComponent<Attacker>();
        HealthCompo = GetComponent<HealthModule>();

        if (data == null)
        {
            Debug.LogWarning("EnemySO 가 비어 있음", this);
            return;
        }

        // SetMaxHealth 만 부르면 현재 체력이 맞지 않아서 바로 가득 채운다
        HealthCompo.SetMaxHealth(data.MaxHealth);
        HealthCompo.ResetHealth();
        AttackCompo.SetDamage(data.Attack);
    }

    // BattleUnit 의 Awake 가 끝난 뒤에 걸어야 한다
    protected virtual void Start()
    {
        if (data == null) return;

        foreach (PassiveSO passive in data.Passives)
        {
            if (passive != null) activePassives.Add(passive.Activate(Unit));
        }
    }

    protected virtual void OnDestroy()
    {
        foreach (IDisposable passive in activePassives) passive?.Dispose();
        activePassives.Clear();
    }
}
