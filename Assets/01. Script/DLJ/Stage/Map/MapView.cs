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
    [Tooltip("노드가 생성될 부모. 스크롤을 쓰면 ScrollRect 의 Content")]
    [SerializeField] private RectTransform content;
    [Tooltip("비워도 됨. 넣으면 맵을 열 때 현재 층으로 스크롤")]
    [SerializeField] private ScrollRect scrollRect;
    [Tooltip("현재 노드의 원 대신 보일 플레이어 아이콘. 씬 오브젝트를 넣으면 content 밑으로 옮겨서 쓴다. 비워도 됨")]
    [SerializeField] private RectTransform playerIcon;
    [Tooltip("마우스를 올린 노드를 가리키는 표시 (NextNode). 씬에서 위를 향하게 돌려둔 상태가 기준. 비워도 됨")]
    [SerializeField] private RectTransform nextNodeIndicator;
    [Tooltip("갈 수 있는 노드까지 찍히는 발자국. 비워도 됨")]
    [SerializeField] private FootstepTrailView footstepTrail;

    [Header("프리팹")]
    [SerializeField] private MapNodeUI nodePrefab;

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
    [Tooltip("노드를 원래 자리에서 좌우, 위아래로 랜덤하게 옮기는 최대 거리. 노드가 하나뿐인 층은 그대로 둔다")]
    [SerializeField] private Vector2 positionJitter = new(50f, 30f);
    [Tooltip("맵 위아래 여백. 현재 노드도 화면 아래에서 이만큼 위에 보인다")]
    [SerializeField, Min(0f)] private float edgePadding = 200f;
    [Tooltip("플레이어 아이콘 배율. 씬에 저장된 Scale 대신 이 값을 쓴다")]
    [SerializeField, Min(0.1f)] private float playerIconScale = 1f;
    [Tooltip("플레이어 아이콘 중심에서 표시까지의 거리")]
    [SerializeField, Min(0f)] private float indicatorDistance = 130f;
    [Tooltip("표시가 도는 속도 (초당 각도)")]
    [SerializeField, Min(1f)] private float indicatorTurnSpeed = 720f;

    private readonly List<MapNodeUI> nodeUIs = new();

    private PlayerIconView playerIconView;
    private Vector2 playerPosition;
    private Quaternion indicatorUpRotation; // 표시가 위를 가리킬 때의 회전
    private float indicatorAngle; // 위쪽이 0, 왼쪽이 +
    private float indicatorTargetAngle;

    private void Awake()
    {
        if (mapRoot != null && transform.IsChildOf(mapRoot.transform))
            Debug.LogWarning("MapView 가 mapRoot 안에 있으면 맵을 닫을 때 같이 꺼짐. 바깥 오브젝트에 붙일 것", this);

        SetUpMarker(playerIcon, playerIconScale);
        if (playerIcon != null) playerIconView = playerIcon.GetComponent<PlayerIconView>();
        SetUpMarker(nextNodeIndicator, 2f);
        if (nextNodeIndicator != null) indicatorUpRotation = nextNodeIndicator.localRotation;
    }

    private void Update()
    {
        if (nextNodeIndicator == null || Mathf.Approximately(indicatorAngle, indicatorTargetAngle)) return;

        indicatorAngle = Mathf.MoveTowards(indicatorAngle, indicatorTargetAngle, indicatorTurnSpeed * Time.unscaledDeltaTime);
        PlaceIndicator();
    }

    /// <summary>씬에 놓인 표시용 오브젝트를 노드와 같은 좌표계로 옮긴다</summary>
    private void SetUpMarker(RectTransform marker, float scale)
    {
        if (marker == null || content == null) return;

        marker.SetParent(content, false);
        // 꺼진 캔버스 밑으로 옮긴 오브젝트는 Scale 이 0으로 저장될 수 있다
        marker.localScale = Vector3.one * scale;
        // 표시가 다른 노드의 클릭을 가로채지 않게 한다
        foreach (Graphic graphic in marker.GetComponentsInChildren<Graphic>(true))
            graphic.raycastTarget = false;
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

        MapNodeUI current = nodeUIs.Find(nodeUI => nodeUI.Node == stageManager.CurrentNode);
        if (current == null) return;

        playerPosition = GetPosition(current);
        PlacePlayerIcon();
        ResetIndicator();
        ShowFootsteps();
        ScrollTo(playerPosition);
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

        foreach (var pair in positions)
            CreateNode(pair.Key, pair.Value);
    }

    private void Clear()
    {
        foreach (MapNodeUI nodeUI in nodeUIs)
        {
            nodeUI.Clicked -= HandleNodeClicked;
            nodeUI.Hovered -= HandleNodeHovered;
            Destroy(nodeUI.gameObject);
        }

        nodeUIs.Clear();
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

    /// <summary>같은 층의 좌우 순서는 생성기의 노드 순서를 따른다. 그래야 이어진 노드끼리 가까이 놓인다.</summary>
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
                var position = new Vector2(offset * step, y);
                // 시작과 보스처럼 혼자 있는 노드는 가운데를 지킨다
                if (nodes.Count > 1) position += GetRandomJitter();
                positions[nodes[i]] = position;
            }
        }
        return positions;
    }

    private Vector2 GetRandomJitter() => new(
        Random.Range(-positionJitter.x, positionJitter.x),
        Random.Range(-positionJitter.y, positionJitter.y));

    private void CreateNode(MapNode node, Vector2 position)
    {
        MapNodeUI nodeUI = Instantiate(nodePrefab, content);
        Place((RectTransform)nodeUI.transform, position);
        nodeUI.transform.localScale = Vector3.one * nodeScale;
        nodeUI.Set(node);
        nodeUI.Clicked += HandleNodeClicked;
        nodeUI.Hovered += HandleNodeHovered;
        nodeUIs.Add(nodeUI);
    }

    /// <summary>content 의 아래쪽 가운데를 원점으로 놓는다</summary>
    private static void Place(RectTransform rect, Vector2 position)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
    }

    private static Vector2 GetPosition(MapNodeUI nodeUI) => ((RectTransform)nodeUI.transform).anchoredPosition;

    private void HandleNodeClicked(MapNode node) => stageManager.SelectNode(node);

    private void HandleNodeHovered(MapNodeUI nodeUI)
    {
        indicatorTargetAngle = Vector2.SignedAngle(Vector2.up, GetPosition(nodeUI) - playerPosition);
        FacePlayerIcon(indicatorTargetAngle);
    }

    private void RefreshStates()
    {
        List<MapNode> selectable = stageManager.GetSelectableNodes();
        foreach (MapNodeUI nodeUI in nodeUIs)
        {
            MapNodeState state = MapNodeState.Locked;
            if (nodeUI.Node == stageManager.CurrentNode) state = MapNodeState.Current;
            else if (selectable.Contains(nodeUI.Node)) state = MapNodeState.Selectable;
            nodeUI.SetState(state, playerIcon != null);
        }
    }

    private void PlacePlayerIcon()
    {
        if (playerIcon == null) return;

        Place(playerIcon, playerPosition);
        FacePlayerIcon(0f);
        playerIcon.SetAsLastSibling();
    }

    /// <param name="angle">위쪽이 0, 왼쪽이 +</param>
    private void FacePlayerIcon(float angle)
    {
        if (playerIconView != null) playerIconView.Face(angle);
    }

    private void ShowFootsteps()
    {
        if (footstepTrail == null) return;

        List<MapNode> selectable = stageManager.GetSelectableNodes();
        List<MapNodeUI> destinations = nodeUIs.FindAll(nodeUI => selectable.Contains(nodeUI.Node));
        footstepTrail.Show(content, playerPosition, destinations.ConvertAll(GetPosition));
    }

    /// <summary>맵을 열 때는 위를 가리킨다</summary>
    private void ResetIndicator()
    {
        if (nextNodeIndicator == null) return;

        indicatorAngle = indicatorTargetAngle = 0f;
        PlaceIndicator();
        nextNodeIndicator.SetAsLastSibling();
    }

    /// <summary>플레이어를 중심으로 한 원 위에, 바깥을 향하게 놓는다</summary>
    private void PlaceIndicator()
    {
        Quaternion turn = Quaternion.Euler(0f, 0f, indicatorAngle);
        Place(nextNodeIndicator, playerPosition + (Vector2)(turn * Vector3.up) * indicatorDistance);
        nextNodeIndicator.localRotation = turn * indicatorUpRotation;
    }

    /// <summary>현재 노드가 화면 아래쪽에 오도록 맞춘다. 그래야 갈 수 있는 다음 층이 화면을 채운다.</summary>
    private void ScrollTo(Vector2 nodePosition)
    {
        if (scrollRect == null) return;

        // 방금 켜진 캔버스는 크기가 아직 계산되지 않았을 수 있다
        Canvas.ForceUpdateCanvases();
        RectTransform view = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
        float scrollable = content.rect.height - view.rect.height;
        float target = nodePosition.y - edgePadding;

        scrollRect.StopMovement();
        scrollRect.verticalNormalizedPosition = scrollable > 0f ? Mathf.Clamp01(target / scrollable) : 0f;
    }
}
