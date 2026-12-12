using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 주사위 클릭 → DiceStack 에 내밀기 요청. 드래그 방식(DiceDrag)을 대체한다.
/// 연출, 스택, 턴 처리는 전부 DiceStack / TurnManager 쪽에서 한다.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class DiceClick : MonoBehaviour, IPointerClickHandler
{
    private RectTransform diceRect;
    private DiceStack diceStack;

    private void Awake()
    {
        diceRect = GetComponent<RectTransform>();
        diceStack = GetComponentInParent<DiceStack>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || diceStack == null)
            return;

        diceStack.TryPresentDie(diceRect);
    }
}
