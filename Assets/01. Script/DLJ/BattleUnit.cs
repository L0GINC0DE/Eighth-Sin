using UnityEngine;

    public enum UnitType { Player, Enemy, Boss }

    public class BattleUnit : MonoBehaviour
    {
        public UnitType type;
        /// <summary>적 필드에서의 위치. 플레이어는 쓰지 않는다.</summary>
        public BattlePosition Position { get; set; }
        public Attacker AttackCompo { get; private set; }
        public HealthModule HealthCompo { get; private set; }
        public bool IsAlive => isActiveAndEnabled && HealthCompo != null && !HealthCompo.IsDead;

        private void Awake()
        {
            AttackCompo = GetComponent<Attacker>();
            HealthCompo = GetComponent<HealthModule>();
        }
    }
