using UnityEngine;

[RequireComponent(typeof(HealthModule))]
public class TestPlayer : MonoBehaviour
{
    public void TakeDamage(int damage)
    {
        GetComponent<HealthModule>().TakeDamage(damage);
    }
}
