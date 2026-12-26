using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 화면에 안 그려지는 클릭 판정 전용 Graphic.
/// 대상 Image 스프라이트의 Tight 메시(실제로 그려진 부분) 안쪽만 클릭되고, 투명한 여백은 뒤로 통과시킨다.
/// 텍스처 Read/Write 없이 동작한다. 대상 Image는 Simple 타입, Preserve Aspect 꺼짐 기준.
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SpriteHitArea : Graphic
{
    private Image source;
    private Sprite cachedSprite;
    private Rect cachedRect;
    private Vector2[] vertices = System.Array.Empty<Vector2>();
    private ushort[] triangles = System.Array.Empty<ushort>();

    /// <summary>source 위에 판정 영역을 만들고 source 자체의 클릭 판정은 끈다.</summary>
    public static SpriteHitArea Create(Image source, bool behindSiblings)
    {
        var go = new GameObject(source.name + " Hit Area", typeof(RectTransform), typeof(CanvasRenderer), typeof(SpriteHitArea));
        go.layer = source.gameObject.layer;

        var rect = (RectTransform)go.transform;
        rect.SetParent(source.rectTransform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        if (behindSiblings)
            rect.SetAsFirstSibling();

        var area = go.GetComponent<SpriteHitArea>();
        area.source = source;
        source.raycastTarget = false;
        return area;
    }

    /// <summary>스프라이트 메시 꼭짓점을 rect 기준 로컬 좌표로 바꾼다. 메시가 없으면 null.</summary>
    public static Vector2[] ToLocalVertices(Sprite sprite, Rect rect)
    {
        if (sprite == null || sprite.vertices.Length == 0)
            return null;

        Vector2 spriteMin = -sprite.pivot / sprite.pixelsPerUnit;
        Vector2 spriteSize = sprite.rect.size / sprite.pixelsPerUnit;
        Vector2[] spriteVertices = sprite.vertices;
        var local = new Vector2[spriteVertices.Length];
        for (int i = 0; i < spriteVertices.Length; i++)
            local[i] = rect.min + Vector2.Scale(rect.size, (spriteVertices[i] - spriteMin) / spriteSize);
        return local;
    }

    /// <summary>월드의 SpriteRenderer 에서 실제로 그려진 부분을 ray 가 지나는지 판정한다.</summary>
    public static bool Raycast(SpriteRenderer renderer, Ray ray, out float distance)
    {
        distance = 0f;
        if (renderer == null || !renderer.enabled || renderer.sprite == null) return false;

        Transform transform = renderer.transform;
        if (!new Plane(transform.forward, transform.position).Raycast(ray, out distance)) return false;

        Vector2 point = transform.InverseTransformPoint(ray.GetPoint(distance));
        if (renderer.flipX) point.x = -point.x;
        if (renderer.flipY) point.y = -point.y;

        Vector2[] vertices = renderer.sprite.vertices;
        ushort[] triangles = renderer.sprite.triangles;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            if (IsInTriangle(point, vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]]))
                return true;
        }
        return false;
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
    }

    public override bool Raycast(Vector2 screenPoint, Camera eventCamera)
    {
        if (!base.Raycast(screenPoint, eventCamera))
            return false;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out Vector2 point))
            return false;

        RefreshMesh();
        if (triangles.Length == 0)
            return true; // 메시가 없으면 rect 전체를 판정으로 쓴다.

        for (int i = 0; i < triangles.Length; i += 3)
        {
            if (IsInTriangle(point, vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]]))
                return true;
        }
        return false;
    }

    private void RefreshMesh()
    {
        Sprite sprite = source != null ? source.sprite : null;
        Rect rect = rectTransform.rect;
        if (sprite == cachedSprite && rect == cachedRect)
            return;

        cachedSprite = sprite;
        cachedRect = rect;
        Vector2[] local = ToLocalVertices(sprite, rect);
        vertices = local ?? System.Array.Empty<Vector2>();
        triangles = local != null ? sprite.triangles : System.Array.Empty<ushort>();
    }

    private static bool IsInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Cross(p, a, b);
        float d2 = Cross(p, b, c);
        float d3 = Cross(p, c, a);
        bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
        bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;
        return !(hasNegative && hasPositive);
    }

    private static float Cross(Vector2 p, Vector2 a, Vector2 b)
    {
        return (a.x - p.x) * (b.y - p.y) - (a.y - p.y) * (b.x - p.x);
    }
}
