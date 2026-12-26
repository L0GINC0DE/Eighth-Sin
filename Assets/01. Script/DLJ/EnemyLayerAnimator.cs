using UnityEngine;

/// <summary>
/// 적 스프라이트의 레이어 하나를 반복 재생한다. (TankResistanceIdling-Sheet: 75장 = 25프레임 x 3레이어)
/// 레이어마다 하나씩 붙인다. 모두 같은 시간을 쓰므로 재생 속도가 같으면 서로 박자가 맞는다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class EnemyLayerAnimator : SpriteSheetAnimator
{
    [Tooltip("시트에서 몇 번째 줄을 재생할지 (맨 윗줄이 0)")]
    [SerializeField, Min(0)] private int layerIndex;

    protected override void Awake()
    {
        base.Awake();
        Play(layerIndex);
    }

#if UNITY_EDITOR
    // 컴포넌트를 붙일 때, 지금 SpriteRenderer 에 들어 있는 스프라이트로 시트와 레이어를 알아서 채운다
    private void Reset()
    {
        FillFromCurrentSprite();
    }

    [ContextMenu("Fill From Current Sprite")]
    private void FillFromCurrentSprite()
    {
        Sprite current = GetComponent<SpriteRenderer>().sprite;
        if (current == null) return;

        string path = UnityEditor.AssetDatabase.GetAssetPath(current);
        var sprites = new System.Collections.Generic.List<Sprite>();
        foreach (Object asset in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite) sprites.Add(sprite);
        }

        // 윗줄부터, 같은 줄은 왼쪽부터
        sprites.Sort((a, b) => a.rect.y != b.rect.y
            ? b.rect.y.CompareTo(a.rect.y)
            : a.rect.x.CompareTo(b.rect.x));

        int framesPerRow = sprites.FindAll(sprite => sprite.rect.y == current.rect.y).Count;
        if (framesPerRow == 0) return;

        UnityEditor.Undo.RecordObject(this, "Fill From Current Sprite");
        SetSheet(sprites.ToArray(), framesPerRow);
        layerIndex = sprites.IndexOf(current) / framesPerRow;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
