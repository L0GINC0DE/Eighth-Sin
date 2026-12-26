using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 적을 줄별 기준점에 세운다. 기준점이 카메라에서 멀수록 작게 보이므로 크기는 원근에 맡긴다.
/// 더 키우거나 줄이고 싶으면 기준점의 Scale 을 바꾸면 된다.
/// </summary>
[DisallowMultipleComponent]
public class EnemyFormation : MonoBehaviour
{
    [Header("Row Anchor")]
    [SerializeField] private Transform front;
    [SerializeField] private Transform middle;
    [SerializeField] private Transform back;

    [Header("Offset")]
    [Tooltip("공중에 있는 적을 기준점에서 띄우는 거리")]
    [SerializeField] private Vector3 airborneOffset = new(-0.8f, 1.4f, 0.3f);
    [Tooltip("같은 자리에 적이 여럿일 때 서로 벌리는 거리")]
    [SerializeField] private Vector3 spacing = new(1.6f, 0f, 0.1f);

    public List<BattleUnit> Spawn(IReadOnlyList<EnemyPlacement> placements)
    {
        var units = new List<BattleUnit>();
        foreach (EnemyPlacement placement in placements)
        {
            if (placement.prefab == null) continue;

            BattleUnit unit = Instantiate(placement.prefab, GetAnchor(placement.position.row));
            unit.Position = placement.position;
            units.Add(unit);
        }

        Arrange(units);
        return units;
    }

    private void Arrange(List<BattleUnit> units)
    {
        foreach (BattleUnit unit in units)
        {
            List<BattleUnit> group = units.FindAll(other => other.Position.Equals(unit.Position));
            float offsetFromCenter = group.IndexOf(unit) - (group.Count - 1) * 0.5f;

            Vector3 position = spacing * offsetFromCenter;
            if (unit.Position.airborne) position += airborneOffset;
            unit.transform.localPosition = position;
        }
    }

    private Transform GetAnchor(BattleRow row)
    {
        Transform anchor = row switch
        {
            BattleRow.Middle => middle,
            BattleRow.Back => back,
            _ => front
        };
        return anchor != null ? anchor : transform;
    }
}
