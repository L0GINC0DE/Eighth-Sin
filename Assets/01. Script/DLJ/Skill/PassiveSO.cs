using System;
using UnityEngine;

/// <summary>
/// 패시브 베이스. 발동 시점은 적마다 다르니까 베이스에서 정하지 않는다.
/// 상속한 쪽이 Activate 에서 필요한 이벤트(피격, 사망, 턴 변경 등)를 직접 구독하고,
/// 구독 해제 방법을 IDisposable 로 돌려준다. SO 는 여러 적이 공유하니까 적별 상태는 여기 말고 Activate 안에서 만든다.
/// </summary>
public abstract class PassiveSO : ScriptableObject, IItem
{
    [SerializeField] private string id = string.Empty;
    [SerializeField] private string displayName = string.Empty;
    [SerializeField, TextArea] private string description = string.Empty;
    [SerializeField] private Sprite icon = null;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Icon => icon;

    /// <summary>owner 에 패시브를 건다. 돌려준 걸 Dispose 하면 해제된다.</summary>
    public abstract IDisposable Activate(BattleUnit owner);

    /// <summary>구독 해제용 헬퍼. Activate 에서 new PassiveHandle(() => 이벤트 -= 핸들러) 로 쓰면 된다.</summary>
    protected sealed class PassiveHandle : IDisposable
    {
        private Action release;

        public PassiveHandle(Action release) => this.release = release;

        public void Dispose()
        {
            release?.Invoke();
            release = null;
        }
    }
}
