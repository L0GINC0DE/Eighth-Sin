using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public enum StageKind { Battle, Shop, Quest }

/// <summary>퀘스트 받기/완료 스테이지 한 쌍. 같은 QuestSO 를 가리켜야 한다.</summary>
[Serializable]
public class QuestStagePair
{
    [SerializeField] private QuestGiveStageSO give;
    [SerializeField] private QuestCompleteStageSO complete;

    public QuestGiveStageSO Give => give;
    public QuestCompleteStageSO Complete => complete;
    public bool IsValid => give != null && complete != null;
}

/// <summary>
/// 층(layer) 단위 갈림길 맵 생성기.
/// 첫 층은 시작 노드 1개(플레이어가 서 있는 자리라 스테이지 없음), 마지막에 보스 노드 1개.
/// 일반 노드 종류는 셔플백(전투:상점:퀘스트 비율)에서 순서대로 꺼낸다.
/// 연결을 먼저 정한 뒤 스테이지를 배치해서, 퀘스트 완료는 받기 노드에서 갈 수 있는 노드에만 놓는다.
/// </summary>
[CreateAssetMenu(menuName = "DLJ/Stage/Map Generator", fileName = "MapGenerator")]
public class MapGeneratorSO : ScriptableObject
{
    [Header("구조")]
    [Tooltip("보스 층을 뺀 층 수. 첫 층은 항상 노드 1개")]
    [SerializeField, Min(1)] private int layerCount = 8;
    [SerializeField, Min(1)] private int minNodesPerLayer = 2;
    [SerializeField, Min(1)] private int maxNodesPerLayer = 3;
    [SerializeField] private MapArea area = MapArea.Village;

    [Header("비율 (셔플백 한 묶음)")]
    [SerializeField, Min(0)] private int battleWeight = 4;
    [SerializeField, Min(0)] private int shopWeight = 2;
    [SerializeField, Min(0)] private int questWeight = 2;

    [Header("스테이지 풀")]
    [SerializeField] private List<BattleStageSO> battleStages = new();
    [SerializeField] private List<ShopStageSO> shopStages = new();
    [SerializeField] private List<QuestStagePair> questStages = new();
    [SerializeField] private List<BossStageSO> bossStages = new();

    /// <summary>한 번 생성하는 동안만 쓰는 상태. SO 에 런타임 상태를 남기지 않으려고 분리.</summary>
    private class GenerationState
    {
        public Random Rng;
        public ShuffleBag<StageKind> Bag;
        public List<QuestStagePair> UnusedQuests;
        /// <summary>노드(전역 인덱스)별로 거기서 갈 수 있는 모든 노드</summary>
        public HashSet<int>[] Reach;
        /// <summary>받기만 배치되고 완료는 아직 안 놓인 퀘스트. 받기 노드의 전역 인덱스와 같이 보관</summary>
        public List<(QuestStagePair pair, int giveNode)> PendingQuests = new();
    }

    /// <param name="seed">같은 시드면 같은 맵. null 이면 매번 다름</param>
    public MapSO Generate(int? seed = null)
    {
        var rng = seed.HasValue ? new Random(seed.Value) : new Random();

        // 1. 구조: 층별 노드 수와 연결을 먼저 정한다
        var sizes = new List<int>();
        for (int layer = 0; layer < layerCount; layer++)
            sizes.Add(layer == 0 ? 1 : rng.Next(minNodesPerLayer, maxNodesPerLayer + 1));

        var boss = PickRandom(bossStages, rng);
        if (boss != null) sizes.Add(1);
        else Debug.LogWarning($"[{name}] 보스 스테이지 풀이 비어 있어서 보스 층 없이 생성", this);

        var offsets = new int[sizes.Count];
        int total = 0;
        for (int layer = 0; layer < sizes.Count; layer++)
        {
            offsets[layer] = total;
            total += sizes[layer];
        }

        // next[g] = g 에서 갈 수 있는 다음 층 노드들 (전역 인덱스)
        var next = new List<int>[total];
        for (int g = 0; g < total; g++) next[g] = new List<int>();
        for (int layer = 0; layer < sizes.Count - 1; layer++)
            Connect(sizes[layer], sizes[layer + 1], offsets[layer], offsets[layer + 1], next, rng);

        // 2. 스테이지 배치: 연결을 아니까 퀘스트 완료를 받기에서 갈 수 있는 곳에만 놓을 수 있다
        var state = new GenerationState
        {
            Rng = rng,
            Bag = CreateBag(rng),
            UnusedQuests = questStages.FindAll(pair => pair != null && pair.IsValid),
            Reach = BuildReachability(next),
        };

        var stages = new StageSO[total];
        // 0층은 시작 위치라 비워둔다. 퀘스트 받기가 놓이면 받지도 못한 퀘스트의 완료가 뒤에 생긴다
        for (int layer = 1; layer < layerCount; layer++)
        {
            bool isLastLayer = layer == layerCount - 1;
            for (int i = 0; i < sizes[layer]; i++)
            {
                int g = offsets[layer] + i;
                stages[g] = PickStage(state, g, isLastLayer);
            }
        }
        if (boss != null) stages[total - 1] = boss;

        // 3. MapNode 로 변환
        var nodes = new List<MapNode>(total);
        for (int layer = 0; layer < sizes.Count; layer++)
        {
            for (int i = 0; i < sizes[layer]; i++)
            {
                int g = offsets[layer] + i;
                bool isBoss = boss != null && g == total - 1;
                nodes.Add(new MapNode(isBoss ? $"L{layer}_Boss" : $"L{layer}_{i}", area, stages[g]));
            }
        }
        for (int g = 0; g < total; g++)
            foreach (int to in next[g])
                nodes[g].AddNext(nodes[to].Id);

        var map = CreateInstance<MapSO>();
        map.name = $"{name}_Generated";
        map.hideFlags = HideFlags.DontSave;
        map.Initialize(nodes[0].Id, nodes);
        return map;
    }

    private ShuffleBag<StageKind> CreateBag(Random rng)
    {
        var bag = new ShuffleBag<StageKind>(rng);
        bag.Add(StageKind.Battle, battleWeight);
        bag.Add(StageKind.Shop, shopWeight);
        bag.Add(StageKind.Quest, questWeight);
        if (bag.IsEmpty) bag.Add(StageKind.Battle, 1);
        return bag;
    }

    private StageSO PickStage(GenerationState state, int node, bool isLastLayer)
    {
        StageSO stage = state.Bag.Draw() switch
        {
            StageKind.Shop => PickRandom(shopStages, state.Rng),
            StageKind.Quest => PickQuest(state, node, isLastLayer),
            _ => null,
        };

        // 뽑은 종류의 풀이 비었거나 퀘스트를 못 놓으면 전투로 대체
        if (stage == null) stage = PickRandom(battleStages, state.Rng);
        if (stage == null) Debug.LogWarning($"[{name}] 전투 스테이지 풀이 비어 있음", this);
        return stage;
    }

    /// <summary>
    /// 이 노드가 받기 노드에서 갈 수 있는 곳이면, 가장 먼저 받은 퀘스트의 완료 스테이지.
    /// 아니면 새 퀘스트 받기 스테이지. 마지막 층에서는 완료할 곳이 없으니 받기를 놓지 않는다.
    /// </summary>
    private StageSO PickQuest(GenerationState state, int node, bool isLastLayer)
    {
        for (int k = 0; k < state.PendingQuests.Count; k++)
        {
            var (pair, giveNode) = state.PendingQuests[k];
            if (!state.Reach[giveNode].Contains(node)) continue;

            state.PendingQuests.RemoveAt(k);
            return pair.Complete;
        }

        if (isLastLayer || state.UnusedQuests.Count == 0) return null;

        int index = state.Rng.Next(state.UnusedQuests.Count);
        var newPair = state.UnusedQuests[index];
        state.UnusedQuests.RemoveAt(index);
        state.PendingQuests.Add((newPair, node));
        return newPair.Give;
    }

    /// <summary>
    /// 두 층을 교차 없이 잇는다. (0,0) 에서 (끝,끝) 까지 계단식으로 걸으며 지나는 칸마다 연결.
    /// 모든 노드가 최소 하나의 들어오는/나가는 길을 가진다.
    /// </summary>
    private static void Connect(int fromCount, int toCount, int fromOffset, int toOffset, List<int>[] next, Random rng)
    {
        int i = 0, j = 0;
        next[fromOffset].Add(toOffset);

        while (i < fromCount - 1 || j < toCount - 1)
        {
            if (i == fromCount - 1) j++;
            else if (j == toCount - 1) i++;
            else
            {
                switch (rng.Next(3))
                {
                    case 0: i++; break;
                    case 1: j++; break;
                    default: i++; j++; break;
                }
            }

            int from = fromOffset + i, to = toOffset + j;
            if (!next[from].Contains(to)) next[from].Add(to);
        }
    }

    /// <summary>노드마다 거기서 도달 가능한 모든 노드. 층 순서대로 인덱스가 매겨져 있으니 뒤에서부터 채운다.</summary>
    private static HashSet<int>[] BuildReachability(List<int>[] next)
    {
        var reach = new HashSet<int>[next.Length];
        for (int g = next.Length - 1; g >= 0; g--)
        {
            reach[g] = new HashSet<int>();
            foreach (int to in next[g])
            {
                reach[g].Add(to);
                reach[g].UnionWith(reach[to]);
            }
        }
        return reach;
    }

    private static T PickRandom<T>(List<T> list, Random rng) where T : class
    {
        if (list == null || list.Count == 0) return null;
        return list[rng.Next(list.Count)];
    }

    private void OnValidate()
    {
        if (maxNodesPerLayer < minNodesPerLayer) maxNodesPerLayer = minNodesPerLayer;
    }
}
