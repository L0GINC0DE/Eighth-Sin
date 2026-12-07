using UnityEngine;

/// <summary>
/// 스테이지 데이터. 종류별로 상속해서 CreateStage 에서 맞는 런타임 Stage 를 만든다.
/// </summary>
public abstract class StageSO : ScriptableObject
{
    [SerializeField] private string id = string.Empty;
    [SerializeField] private string displayName = string.Empty;
    [SerializeField] private Sprite icon = null;

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;

    public abstract Stage CreateStage();
}
