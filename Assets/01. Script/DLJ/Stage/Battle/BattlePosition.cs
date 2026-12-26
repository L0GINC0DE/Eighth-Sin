using System;
using System.Collections.Generic;

/// <summary>적 필드의 줄. 숫자가 클수록 플레이어에게서 멀다.</summary>
public enum BattleRow { Front, Middle, Back }

/// <summary>
/// 적 하나의 위치(줄 + 공중 여부)와 공격 필요 사거리 규칙.
/// </summary>
[Serializable]
public struct BattlePosition
{
    public BattleRow row;
    public bool airborne;

    public BattlePosition(BattleRow row, bool airborne)
    {
        this.row = row;
        this.airborne = airborne;
    }

    /// <summary>
    /// target 을 공격하는 데 필요한 사거리. living 은 살아 있는 모든 적의 위치.
    /// 앞쪽 줄이 비어 있으면 그만큼 당겨진다. 중간에 낀 빈 줄은 당겨지지 않는다.
    /// 공중은 +1. 단, 땅에 있는 적이 하나도 없으면 붙지 않는다.
    /// </summary>
    public static int GetRequiredRange(BattlePosition target, IEnumerable<BattlePosition> living)
    {
        BattleRow frontmost = target.row;
        bool hasGrounded = !target.airborne;

        foreach (BattlePosition position in living)
        {
            if (position.row < frontmost) frontmost = position.row;
            if (!position.airborne) hasGrounded = true;
        }

        int range = target.row - frontmost + 1;
        return target.airborne && hasGrounded ? range + 1 : range;
    }
}
