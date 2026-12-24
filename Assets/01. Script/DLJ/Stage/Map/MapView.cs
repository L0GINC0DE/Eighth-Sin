using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// StageManager 의 맵을 아래에서 위로 그리고, 진행에 맞춰 맵 화면을 열고 닫는다.
/// 이벤트를 계속 받아야 하므로 mapRoot 바깥의 항상 켜진 오브젝트에 붙여야 한다.
/// </summary>
public class MapView : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [Tooltip("열고 닫을 맵 화면 전체 (StageMap Canvas)")]
    [SerializeField] private GameObject mapRoot;
    [Tooltip("노드와 선이 생성될 부모. 스크롤을 쓰면 ScrollRect 의 Content")]
    [SerializeField] private RectTransform content;
    [Tooltip("비워도 됨. 넣으면 맵을 열 때 현재 층으로 스크롤")]
    [SerializeField] private ScrollRect scrollRect;

    [Header("프리팹")]
    [SerializeField] private MapNodeUI nodePrefab;
    [Tooltip("가로로 늘려서 쓴다. 두께는 프리팹의 Height")]
    [SerializeField] private Image linePrefab;

    [Header("배치")]
    [Tooltip("노드 프리팹 크기에 곱하는 배율. 아이콘과 글자도 같이 커진다")]
    [SerializeField, Min(0.1f)] private float nodeScale = 2f;
    [Tooltip("같은 층 노드의 좌우 간격. 노드가 많아 maxWidth 를 넘으면 자동으로 좁아진다")]
    [SerializeField, Min(0f)] private float nodeSpacing = 480f;
    [Tooltip("한 층의 맨 왼쪽 노드 중심에서 맨 오른쪽 노드 중심까지의 최대 폭")]
    [SerializeField, Min(0f)] private float maxWidth = 1660f;
    [Tooltip("층 사이의 세로 간격")]
    [SerializeField, Min(0f)] private float layerSpacing = 420f;
    [Tooltip("층의 양 끝 노드가 가운데보다 내려가는 양. 0이면 일자")]
    [SerializeField, Min(0f)] private float edgeDrop = 240f;
    [Tooltip("맵 위아래 여백. 현재 노드도 화면 아래에서 이만큼 위에 보인다")]
    [SerializeField, Min(0f)] private float edgePadding = 200f;
    [Tooltip("두 노드 테두리 사이의 빈 공간 중 선이 채우는 비율. 1이면 노드에 딱 닿는다")]
    [SerializeField, Range(0f, 1f)] private float lineFill = 0.7f;

    private readonly List<MapNodeUI> nodeUIs = new();
    private readonly List<(MapNode from, Image image)> lines = new();

    private void Awake()
    {
        if (mapRoot != null && transform.IsChildOf(mapRoot.transform))
            Debug.LogWarning("MapView 가 mapRoot 안에 있으면 맵을 닫을 때 같이 꺼짐. 바깥 오브젝트에 붙일 것", this);
    }

    private void OnEnable()
    {
        if (stageManager == null) return;

        stageManager.MapStarted += HandleMapStarted;
        stageManager.NodeEntered += HandleNodeEntered;
        stageManager.NodeFinished += HandleNodeFinished;
    }

    private void OnDisable()
    {
        if (stageManager == null) return;

        stageManager.MapStarted -= HandleMapStarted;
        stageManager.NodeEntered -= HandleNodeEntered;
        stageManager.NodeFinished -= HandleNodeFinished;
    }

    private void HandleMapStarted()
    {
        Build(stageManager.Map);
        Open();
    }

    private void HandleNodeEntered(MapNode node) => Close();

    private void HandleNodeFinished(MapNode node, StageResult result)
    {
        if (result == StageResult.Clear && !node.IsLast) Open();
    }

    private void Open()
    {
        if (mapRoot != null) mapRoot.SetActive(true);
        RefreshStates();
        ScrollToCurrent();
    }

    private void Close()
    {
        if (mapRoot != null) mapRoot.SetActive(false);
    }

    private void Build(MapSO map)
    {
        Clear();
        if (map == null || content == null || nodePrefab == null)
        {
            Debug.LogWarning("맵을 그릴 참조가 비어 있음", this);
            return;
        }

        List<List<MapNode>> layers = GroupByLayer(map);
        Dictionary<MapNode, Vector2> positions = CalculatePositions(layers);
        if (scrollRect != null)
        {
            float height = edgePadding * 2f + Mathf.Max(0, layers.Count - 1) * layerSpacing;
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }

        // 선을 먼저 만들어야 노드 뒤에 그려진다
        foreach (var pair in positions)
            foreach (MapNode next in map.GetNextNodes(pair.Key))
                CreateLine(pair.Key, pair.Value, positions[next]);

        foreach (var pair in positions)
            CreateNode(pair.Key, pair.Value);
    }

    private void Clear()
    {
        foreach (MapNodeUI nodeUI in nodeUIs)
        {
            nodeUI.Clicked -= HandleNodeClicked;
            Destroy(nodeUI.gameObject);
        }
        foreach (var line in lines) Destroy(line.image.gameObject);

        nodeUIs.Clear();
        lines.Clear();
    }

    /// <summary>시작 노드에서 몇 번 이동해야 닿는지 = 층 번호</summary>
    private static Dictionary<MapNode, int> CalculateDepths(MapSO map)
    {
        var result = new Dictionary<MapNode, int>();
        MapNode start = map.StartNode;
        if (start == null) return result;

        var queue = new Queue<MapNode>();
        result[start] = 0;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            MapNode node = queue.Dequeue();
            foreach (MapNode next in map.GetNextNodes(node))
            {
                if (result.TryAdd(next, result[node] + 1)) queue.Enqueue(next);
            }
        }
        return result;
    }

    /// <summary>같은 층의 좌우 순서는 생성기의 노드 순서를 따른다. 그래야 선이 교차하지 않는다.</summary>
    private static List<List<MapNode>> GroupByLayer(MapSO map)
    {
        Dictionary<MapNode, int> depths = CalculateDepths(map);
        var layers = new List<List<MapNode>>();
        foreach (MapNode node in map.Nodes)
        {
            if (!depths.TryGetValue(node, out int depth)) continue;
            while (layers.Count <= depth) layers.Add(new List<MapNode>());
            layers[depth].Add(node);
        }
        return layers;
    }

    /// <summary>층마다 가운데가 높고 양 끝이 내려가는 아치로 놓는다</summary>
    private Dictionary<MapNode, Vector2> CalculatePositions(List<List<MapNode>> layers)
    {
        var positions = new Dictionary<MapNode, Vector2>();
        for (int layer = 0; layer < layers.Count; layer++)
        {
            List<MapNode> nodes = layers[layer];
            float half = (nodes.Count - 1) * 0.5f;
            float step = nodes.Count > 1 ? Mathf.Min(nodeSpacing, maxWidth / (nodes.Count - 1)) : 0f;

            for (int i = 0; i < nodes.Count; i++)
            {
                float offset = i - half; // 가운데에서 몇 칸 떨어졌는지
                float bend = offset / Mathf.Max(1f, half); // 노드 2개짜리 층은 덜 휘게
                float y = edgePadding + layer * layerSpacing - bend * bend * edgeDrop;
                positions[nodes[i]] = new Vector2(offset * step, y);
            }
        }
        return positions;
    }

    private void CreateNode(MapNode node, Vector2 position)
    {
        MapNodeUI nodeUI = Instantiate(nodePrefab, content);
        Place((RectTransform)nodeUI.transform, position);
        nodeUI.transform.localScale = Vector3.one * nodeScale;
        nodeUI.Set(node);
        nodeUI.Clicked += HandleNodeClicked;
        nodeUIs.Add(nodeUI);
    }

    private void CreateLine(MapNode fromNode, Vector2 from, Vector2 to)
    {
        if (linePrefab == null) return;

        Image line = Instantiate(linePrefab, content);
        line.raycastTarget = false;

        Vector2 delta = to - from;
        RectTransform rect = line.rectTransform;
        Place(rect, (from + to) * 0.5f);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GetGap(delta) * lineFill);
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        lines.Add((fromNode, line));
    }

    /// <summary>중심 간 거리에서 양쪽 노드에 가려지는 길이를 뺀, 눈에 보이는 간격</summary>
    private float GetGap(Vector2 delta)
    {
        Vector2 nodeSize = ((RectTransform)nodePrefab.transform).rect.size * nodeScale;
        float covered = Mathf.Min(
            Mathf.Approximately(delta.x, 0f) ? 1f : nodeSize.x / Mathf.Abs(delta.x),
            Mathf.Approximately(delta.y, 0f) ? 1f : nodeSize.y / Mathf.Abs(delta.y));
        return delta.magnitude * (1f - Mathf.Clamp01(covered));
    }

    /// <summary>content 의 아래쪽 가운데를 원점으로 놓는다</summary>
    private static void Place(RectTransform rect, Vector2 position)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
    }

    private void HandleNodeClicked(MapNode node) => stageManager.SelectNode(node);

    private void RefreshStates()
    {
        List<MapNode> selectable = stageManager.GetSelectableNodes();
        foreach (MapNodeUI nodeUI in nodeUIs)
        {
            MapNodeState state = MapNodeState.Locked;
            if (nodeUI.Node == stageManager.CurrentNode) state = MapNodeState.Current;
            else if (selectable.Contains(nodeUI.Node)) state = MapNodeState.Selectable;
            nodeUI.SetState(state);
        }

        // 지금 고를 수 있는 길만 보여준다
        foreach (var line in lines)
            line.image.gameObject.SetActive(line.from == stageManager.CurrentNode);
    }

    /// <summary>현재 노드가 화면 아래쪽에 오도록 맞춘다. 그래야 갈 수 있는 다음 층이 화면을 채운다.</summary>
    private void ScrollToCurrent()
    {
        MapNodeUI current = nodeUIs.Find(nodeUI => nodeUI.Node == stageManager.CurrentNode);
        if (scrollRect == null || current == null) return;

        // 방금 켜진 캔버스는 크기가 아직 계산되지 않았을 수 있다
        Canvas.ForceUpdateCanvases();
        RectTransform view = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
        float scrollable = content.rect.height - view.rect.height;
        float target = ((RectTransform)current.transform).anchoredPosition.y - edgePadding;

        scrollRect.StopMovement();
        scrollRect.verticalNormalizedPosition = scrollable > 0f ? Mathf.Clamp01(target / scrollable) : 0f;
    }
}
