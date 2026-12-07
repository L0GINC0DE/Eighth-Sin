/// <summary>
/// 퀘스트를 완료(보고)하는 스테이지. 받지 않았거나 조건 미달이면 완료 불가.
/// </summary>
public class QuestCompleteStage : InteractStage
{
    protected readonly QuestCompleteStageSO data;

    public QuestSO Quest => data.Quest;

    public QuestCompleteStage(QuestCompleteStageSO data)
    {
        this.data = data;
    }

    protected override void OnEnter() { }

    public bool CanComplete()
    {
        if (!IsRunning || data.Quest == null) return false;
        return Context.QuestLog.GetState(data.Quest) == QuestState.Accepted
            && data.Quest.IsConditionMet(Context);
    }

    public bool TryComplete()
    {
        return CanComplete() && Context.QuestLog.Complete(data.Quest);
    }
}
