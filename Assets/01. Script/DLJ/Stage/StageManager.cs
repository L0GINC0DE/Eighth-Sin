using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 맵 진행 흐름만 담당. 노드 선택 → 스테이지 진입 → 결과 이벤트.
/// 보상, 침식도 감소, UI 등은 이벤트를 구독해서 각자 처리.
/// </summary>
public class StageManager : MonoBehaviour
{
    [SerializeField] private MapSO map;
    [Tooltip("넣어두면 StartMap 때마다 새 맵을 생성. 비우면 map 을 그대로 사용")]
    [SerializeField] private MapGeneratorSO mapGenerator;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private BattleUnit player;
    [SerializeField] private EnemyFormation enemyFormation;

    /// <summary>맵이 준비됨. 플레이어는 시작 노드에 서 있고, 다음 노드의 SelectNode 를 기다린다.</summary>
    public event Action MapStarted;
    public event Action<MapNode> NodeEntered;
    public event Action<MapNode, StageResult> NodeFinished;
    public event Action MapCleared;

    public MapSO Map => map;
    public MapNode CurrentNode { get; private set; }
    public Stage CurrentStage { get; private set; }
    public bool IsInStage => CurrentStage != null;
    public QuestLog QuestLog { get; } = new();
    public Inventory Inventory { get; } = new();

    private StageContext context;

    private void Awake()
    {
        context = new StageContext(turnManager, player, enemyFormation, QuestLog, Inventory);
    }

    public void StartMap()
    {
        if (IsInStage) return;
        if (mapGenerator != null) RegenerateMap();
        if (map == null) return;

        CurrentNode = map.StartNode;
        QuestLog.Clear();
        Inventory.Clear();
        MapStarted?.Invoke();
    }

    private MapSO generatedMap;

    private void RegenerateMap()
    {
        if (generatedMap != null) Destroy(generatedMap);
        map = generatedMap = mapGenerator.Generate();
    }

    private void OnDestroy()
    {
        if (generatedMap != null) Destroy(generatedMap);
    }

    public List<MapNode> GetSelectableNodes()
    {
        if (map == null) return new List<MapNode>();
        return CurrentNode == null
            ? new List<MapNode> { map.StartNode }
            : map.GetNextNodes(CurrentNode);
    }

    public bool SelectNode(MapNode node)
    {
        if (IsInStage || node == null) return false;
        if (!GetSelectableNodes().Contains(node)) return false;

        EnterNode(node);
        return true;
    }

    private void EnterNode(MapNode node)
    {
        if (node == null || node.Stage == null)
        {
            Debug.LogWarning("진입할 노드 또는 스테이지 데이터가 없음", this);
            return;
        }

        CurrentNode = node;
        CurrentStage = node.Stage.CreateStage();
        CurrentStage.Finished += HandleStageFinished;

        NodeEntered?.Invoke(node);
        CurrentStage.Enter(context);
    }

    private void HandleStageFinished(Stage stage, StageResult result)
    {
        stage.Finished -= HandleStageFinished;
        stage.Exit();
        CurrentStage = null;

        NodeFinished?.Invoke(CurrentNode, result);

        if (result == StageResult.Clear && CurrentNode.IsLast)
            MapCleared?.Invoke();
    }
}
