using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BattleUnit))]
public class TestEnemy : MonoBehaviour
{
    private BattleUnit unit;
    private TurnManager turnManager;
    //Test

    // 턴 등록과 시작은 BattleStage 가 한다
    private void Awake()
    {
        unit = GetComponent<BattleUnit>();
        // TurnManager.Instance 는 씬에 있는 것을 찾지 않고 새로 만들려고 해서 쓰면 안 된다
        turnManager = FindFirstObjectByType<TurnManager>();
    }

    private void Update()
    {
        if (turnManager == null) return;

        if (Keyboard.current?.spaceKey.wasPressedThisFrame == true)
            turnManager.PlayerAttack(unit);
    }
}
