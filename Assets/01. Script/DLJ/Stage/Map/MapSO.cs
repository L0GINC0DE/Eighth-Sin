using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 갈림길이 있는 노드형 맵. 지금은 손으로 짠 고정 그래프.
/// 랜덤 생성이 필요해지면 생성기에서 이 데이터를 만들어 StageManager 에 넘기면 된다.
/// </summary>
[CreateAssetMenu(menuName = "DLJ/Stage/Map", fileName = "Map")]
public class MapSO : ScriptableObject
{
    [SerializeField] private string startNodeId = string.Empty;
    [SerializeField] private List<MapNode> nodes = new();

    public IReadOnlyList<MapNode> Nodes => nodes;
    public MapNode StartNode => GetNode(startNodeId);

    /// <summary>생성기에서 만든 맵 데이터를 채울 때 사용</summary>
    public void Initialize(string startNodeId, List<MapNode> nodes)
    {
        this.startNodeId = startNodeId;
        this.nodes = nodes ?? new List<MapNode>();
    }

    public MapNode GetNode(string id) => nodes.Find(node => node.Id == id);

    public List<MapNode> GetNextNodes(MapNode from)
    {
        var result = new List<MapNode>();
        if (from == null) return result;

        foreach (var id in from.NextNodeIds)
        {
            var node = GetNode(id);
            if (node != null) result.Add(node);
            else Debug.LogWarning($"[{name}] 노드 '{from.Id}'의 다음 노드 '{id}'를 찾을 수 없음", this);
        }
        return result;
    }
}
