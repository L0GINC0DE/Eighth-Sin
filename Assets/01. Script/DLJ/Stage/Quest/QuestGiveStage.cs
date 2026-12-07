/// <summary>
/// 퀘스트를 받는 스테이지. 수락/거절 선택은 UI 에서 Accept() 또는 Leave() 로.
/// </summary>
public class QuestGiveStage : InteractStage
{
    protected readonly QuestGiveStageSO data;

    public QuestSO Quest => data.Quest;

    public QuestGiveStage(QuestGiveStageSO data)
    {
        this.data = data;
    }

    protected override void OnEnter() { }

    public bool Accept()
    {
        if (!IsRunning) return false;
        return Context.QuestLog.Accept(data.Quest);
    }
}
