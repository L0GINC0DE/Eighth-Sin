using System;
using System.Collections.Generic;
using UnityEngine;

public enum MapArea { Village, Castle, Battlefield } // 마을, 성, 격전지

[Serializable]
public class MapNode
{
    [SerializeField] private string id = string.Empty;
    [SerializeField] private MapArea area = MapArea.Village;
    [SerializeField] private StageSO stage = null;
    [SerializeField] private List<string> nextNodeIds = new();

    public string Id => id;
    public MapArea Area => area;
    public StageSO Stage => stage;
    public IReadOnlyList<string> NextNodeIds => nextNodeIds;
    public bool IsLast => nextNodeIds.Count == 0;
}
