using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 적 클릭 → TurnManager 에 대상 지정, 지정된 적의 색 표시.
/// 적은 RenderTexture 를 거쳐 RawImage 에 그려지므로 클릭 위치를 카메라 좌표로 바꿔서 판정한다.
/// </summary>
[DisallowMultipleComponent]
public class EnemyTargetSelector : MonoBehaviour
{
    [SerializeField] private TurnManager turnManager;
    [Tooltip("적을 그리는 카메라")]
    [SerializeField] private Camera enemyCamera;
    [Tooltip("enemyCamera 의 화면을 보여주는 RawImage")]
    [SerializeField] private RawImage display;
    [SerializeField] private Color selectedColor = new(1f, 0.75f, 0.35f, 1f);

    private readonly List<RaycastResult> uiHits = new();
    private readonly Dictionary<SpriteRenderer, Color> originalColors = new();

    private void OnEnable()
    {
        if (turnManager == null) return;
        turnManager.TargetChanged += Highlight;
        Highlight(turnManager.SelectedTarget);
    }

    private void OnDisable()
    {
        if (turnManager != null) turnManager.TargetChanged -= Highlight;
        Highlight(null);
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
        if (turnManager == null || enemyCamera == null || display == null) return;

        Vector2 screenPoint = mouse.position.ReadValue();
        if (IsBlockedByUI(screenPoint)) return;

        BattleUnit clicked = FindEnemyAt(screenPoint);
        if (clicked == null) return;

        // 이미 고른 적을 다시 누르면 해제
        turnManager.SelectTarget(clicked == turnManager.SelectedTarget ? null : clicked);
    }

    // 화면 출력용 캔버스가 아닌 UI(HUD, 맵 등) 위를 눌렀으면 적을 고르지 않는다
    private bool IsBlockedByUI(Vector2 screenPoint)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return false;

        eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = screenPoint }, uiHits);
        foreach (RaycastResult hit in uiHits)
        {
            if (hit.module is GraphicRaycaster && !hit.gameObject.transform.IsChildOf(display.canvas.transform))
                return true;
        }
        return false;
    }

    private BattleUnit FindEnemyAt(Vector2 screenPoint)
    {
        RectTransform rectTransform = display.rectTransform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, null, out Vector2 local))
            return null;

        Ray ray = enemyCamera.ViewportPointToRay(Rect.PointToNormalized(rectTransform.rect, local));
        BattleUnit nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (BattleUnit enemy in turnManager.Enemies)
        {
            if (enemy == null || !enemy.IsAlive) continue;

            foreach (SpriteRenderer sprite in enemy.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!SpriteHitArea.Raycast(sprite, ray, out float distance) || distance >= nearestDistance) continue;
                nearest = enemy;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    private void Highlight(BattleUnit target)
    {
        foreach (var entry in originalColors)
        {
            if (entry.Key != null) entry.Key.color = entry.Value;
        }
        originalColors.Clear();
        if (target == null) return;

        foreach (SpriteRenderer sprite in target.GetComponentsInChildren<SpriteRenderer>())
        {
            originalColors.Add(sprite, sprite.color);
            sprite.color *= selectedColor;
        }
    }
}
