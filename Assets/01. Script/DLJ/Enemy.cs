using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    protected Attacker AttackCompo { get; private set; }
    protected HealthModule HealthCompo { get; private set; }

    protected virtual void Awake()
    {
        AttackCompo = GetComponent<Attacker>();
        HealthCompo = GetComponent<HealthModule>();
    }
}
