using UnityEngine;

/// <summary>
/// 퀘스트 데이터. 완료 조건과 보상은 기획 확정 후 상속 또는 필드 추가로 확장.
/// </summary>
[CreateAssetMenu(menuName = "DLJ/Quest", fileName = "Quest")]
public class QuestSO : ScriptableObject
{
    [SerializeField] private string id = string.Empty;
    [SerializeField] private string displayName = string.Empty;
    [SerializeField, TextArea] private string description = string.Empty;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;

    // 완료 조건. 지금은 받기만 했으면 완료 가능
    public virtual bool IsConditionMet(StageContext context) => true;
}
