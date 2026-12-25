using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public enum MapNodeState { Locked, Selectable, Current }

/// <summary>
/// 맵 노드 버튼 하나. 표시와 클릭, 마우스 올림 전달만 한다.
/// </summary>
public class MapNodeUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [Tooltip("노드 그림(원). 상태 색을 여기에 입힌다")]
    [SerializeField, FormerlySerializedAs("icon")] private Image nodeImage;
    [Tooltip("스테이지 아이콘. 그림이 없거나 플레이어가 있는 노드면 숨긴다")]
    [SerializeField] private Image stageIcon;
    [Tooltip("비워도 됨")]
    [SerializeField] private TMP_Text label;

    [Header("상태 색")]
    [Tooltip("현재 노드를 뺀 모든 노드의 색. 갈 수 있는지는 투명도로 구분")]
    [SerializeField, FormerlySerializedAs("selectableColor")] private Color nodeColor = Color.white;
    [Tooltip("플레이어 아이콘이 없을 때만 보이는 현재 노드의 색")]
    [SerializeField] private Color currentColor =new(0.8f, 0.2f, 0.2f, 1f);

    [Header("투명도")]
    [Tooltip("마우스를 올린 노드와 현재 노드")]
    [SerializeField, Range(0f, 1f)] private float activeAlpha = 1f;
    [Tooltip("갈 수 있지만 마우스를 올리지 않은 노드")]
    [SerializeField, Range(0f, 1f)] private float idleAlpha = 0.75f;
    [Tooltip("그 외 아직 못 가거나 지나친 노드")]
    [SerializeField, Range(0f, 1f)] private float lockedAlpha = 0.5f;

    [Header("마우스를 올렸을 때")]
    [Tooltip("원래 크기에 곱하는 배율. 1이면 안 커진다")]
    [SerializeField, Min(1f)] private float hoverScale = 1.1f;
    [Tooltip("커지고 작아지는 데 걸리는 시간(초)")]
    [SerializeField, Min(0f)] private float hoverDuration = 0.12f;

    public event Action<MapNode> Clicked;
    /// <summary>갈 수 있는 노드에 마우스가 올라왔을 때</summary>
    public event Action<MapNodeUI> Hovered;

    public MapNode Node { get; private set; }

    private CanvasGroup canvasGroup;
    private MapNodeState state;
    private bool isPointerOver;
    private Vector3 baseScale;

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

    // 마우스가 올라간 채로 맵이 꺼지면 Exit 가 오지 않는다
    private void OnDisable()
    {
        isPointerOver = false;
        transform.DOKill();
        transform.localScale = baseScale;
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(HandleClick);
    }

    /// <summary>이때의 크기를 원래 크기로 기억한다. 크기를 먼저 정하고 부를 것</summary>
    public void Set(MapNode node)
    {
        Node = node;
        baseScale = transform.localScale;
        StageSO stage = node.Stage;

        if (stageIcon != null)
        {
            // 시작 노드는 스테이지가 없으니 아이콘도 없다
            if (stage == null) stageIcon.sprite = null;
            else if (stage.Icon != null) stageIcon.sprite = stage.Icon;
        }

        if (label != null) label.text = GetLabel(stage);
    }

    /// <param name="hasPlayerIcon">true 면 현재 노드의 원을 숨긴다. 그 자리에 플레이어 아이콘이 온다</param>
    public void SetState(MapNodeState newState, bool hasPlayerIcon)
    {
        state = newState;
        bool isCurrent = state == MapNodeState.Current;

        RefreshAlpha();
        if (button != null) button.interactable = state == MapNodeState.Selectable;
        if (nodeImage != null)
        {
            nodeImage.enabled = !(isCurrent && hasPlayerIcon);
            nodeImage.color = isCurrent ? currentColor : nodeColor;
        }
        if (stageIcon != null)
            stageIcon.enabled = !isCurrent && stageIcon.sprite != null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        RefreshAlpha();
        if (state != MapNodeState.Selectable) return;

        ScaleTo(baseScale * hoverScale);
        Hovered?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        RefreshAlpha();
        ScaleTo(baseScale);
    }

    private void ScaleTo(Vector3 scale)
    {
        transform.DOKill();
        transform.DOScale(scale, hoverDuration).SetUpdate(true);
    }

    private void RefreshAlpha()
    {
        Group.alpha = state switch
        {
            MapNodeState.Locked => lockedAlpha,
            MapNodeState.Selectable when !isPointerOver => idleAlpha,
            _ => activeAlpha
        };
    }

    private static string GetLabel(StageSO stage)
    {
        if (stage == null) return "?";
        return string.IsNullOrEmpty(stage.DisplayName) ? stage.name : stage.DisplayName;
    }

    private void HandleClick() => Clicked?.Invoke(Node);
}
