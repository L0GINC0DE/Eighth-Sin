using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public enum MapNodeState { Locked, Selectable, Current }

/// <summary>
/// 맵 노드 버튼 하나. 표시와 클릭 전달만 한다.
/// </summary>
public class MapNodeUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [Tooltip("노드 그림(원). 상태 색을 여기에 입힌다")]
    [SerializeField, FormerlySerializedAs("icon")] private Image nodeImage;
    [Tooltip("스테이지 아이콘. 스테이지에도 프리팹에도 그림이 없으면 숨긴다")]
    [SerializeField] private Image stageIcon;
    [Tooltip("플레이어가 있는 노드에서 스테이지 아이콘 대신 보여줄 그림. 비우면 스테이지 아이콘 그대로")]
    [SerializeField] private Sprite playerIcon;
    [Tooltip("비워도 됨")]
    [SerializeField] private TMP_Text label;

    [Header("상태 색")]
    [Tooltip("현재 노드를 뺀 모든 노드의 색. 갈 수 있는지는 투명도로 구분")]
    [SerializeField, FormerlySerializedAs("selectableColor")] private Color nodeColor = Color.white;
    [SerializeField] private Color currentColor = new(0.8f, 0.2f, 0.2f, 1f);

    [Header("투명도")]
    [Tooltip("지금 갈 수 있는 노드와 현재 노드")]
    [SerializeField, Range(0f, 1f)] private float activeAlpha = 1f;
    [Tooltip("그 외 아직 못 가거나 지나친 노드")]
    [SerializeField, Range(0f, 1f)] private float lockedAlpha = 0.5f;

    public event Action<MapNode> Clicked;

    public MapNode Node { get; private set; }

    private CanvasGroup canvasGroup;
    private Sprite defaultIcon;

    /// <summary>노드 전체의 투명도를 한 번에 조절. 프리팹에 없으면 붙인다.</summary>
    private CanvasGroup Group
    {
        get
        {
            if (canvasGroup == null && !TryGetComponent(out canvasGroup))
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            return canvasGroup;
        }
    }

    private void Awake()
    {
        if (button == null) return;

        // Button 의 Color Tint 가 노드 색에 곱해져서 지정한 색과 투명도가 어긋난다. 색은 여기서만 정한다
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(HandleClick);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(HandleClick);
    }

    public void Set(MapNode node)
    {
        Node = node;
        StageSO stage = node.Stage;

        // 시작 노드는 스테이지가 없으니 아이콘도 없다
        if (stage == null) defaultIcon = null;
        else if (stage.Icon != null) defaultIcon = stage.Icon;
        else defaultIcon = stageIcon != null ? stageIcon.sprite : null;
        ShowIcon(defaultIcon);

        if (label != null) label.text = GetLabel(stage);
    }

    public void SetState(MapNodeState state)
    {
        bool isCurrent = state == MapNodeState.Current;

        Group.alpha = state == MapNodeState.Locked ? lockedAlpha : activeAlpha;
        if (button != null) button.interactable = state == MapNodeState.Selectable;
        if (nodeImage != null)
            nodeImage.color = isCurrent ? currentColor : nodeColor;
        ShowIcon(isCurrent && playerIcon != null ? playerIcon : defaultIcon);
    }

    private void ShowIcon(Sprite sprite)
    {
        if (stageIcon == null) return;

        stageIcon.sprite = sprite;
        stageIcon.enabled = sprite != null;
    }

    private static string GetLabel(StageSO stage)
    {
        if (stage == null) return "?";
        return string.IsNullOrEmpty(stage.DisplayName) ? stage.name : stage.DisplayName;
    }

    private void HandleClick() => Clicked?.Invoke(Node);
}
