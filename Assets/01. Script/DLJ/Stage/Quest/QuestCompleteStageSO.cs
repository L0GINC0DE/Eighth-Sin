using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Stage/Quest Complete", fileName = "QuestCompleteStage")]
public class QuestCompleteStageSO : StageSO
{
    [SerializeField] private QuestSO quest;

    public QuestSO Quest => quest;

    public override Stage CreateStage() => new QuestCompleteStage(this);
}
