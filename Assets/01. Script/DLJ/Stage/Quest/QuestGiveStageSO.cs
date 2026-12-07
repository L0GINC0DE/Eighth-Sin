using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Stage/Quest Give", fileName = "QuestGiveStage")]
public class QuestGiveStageSO : StageSO
{
    [SerializeField] private QuestSO quest;

    public QuestSO Quest => quest;

    public override Stage CreateStage() => new QuestGiveStage(this);
}
