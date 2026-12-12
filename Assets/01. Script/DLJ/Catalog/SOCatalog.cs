using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 같은 종류 SO 를 한곳에 모아두고 id 로 찾는 카탈로그 베이스.
/// Unity 는 제네릭 SO 를 에셋으로 못 만드니까 타입마다 얇은 하위 클래스를 둔다.
/// </summary>
public abstract class SOCatalog<T> : ScriptableObject where T : ScriptableObject
{
    [SerializeField] private List<T> entries = new();

    private Dictionary<string, T> lookup;

    public IReadOnlyList<T> Entries => entries;

    protected abstract string GetId(T entry);

    public bool TryGet(string id, out T entry)
    {
        if (lookup == null) BuildLookup();
        return lookup.TryGetValue(id ?? string.Empty, out entry);
    }

    public T Get(string id)
    {
        if (TryGet(id, out T entry)) return entry;
        Debug.LogWarning($"[{name}] id '{id}' 없음", this);
        return null;
    }

    private void BuildLookup()
    {
        lookup = new Dictionary<string, T>();
        foreach (T entry in entries)
        {
            if (entry == null) continue;
            string id = GetId(entry);
            if (string.IsNullOrEmpty(id))
            {
                Debug.LogWarning($"[{name}] id 비어있음: {entry.name}", entry);
                continue;
            }
            if (!lookup.TryAdd(id, entry))
                Debug.LogWarning($"[{name}] id 중복 '{id}': {entry.name}", entry);
        }
    }

    protected virtual void OnEnable() => lookup = null;

#if UNITY_EDITOR
    protected virtual void OnValidate()
    {
        lookup = null;
        BuildLookup();
    }

    /// <summary>프로젝트에 있는 T 에셋을 전부 긁어와서 채운다.</summary>
    [ContextMenu("Collect All")]
    private void CollectAll()
    {
        entries.Clear();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets($"t:{typeof(T).Name}"))
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            T asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) entries.Add(asset);
        }
        lookup = null;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
