using System;
using System.Collections.Generic;

public enum QuestState { None, Accepted, Completed }

/// <summary>
/// 이번 판에서 받은 / 완료한 퀘스트 상태. 스테이지 사이에서 유지된다.
/// 보상 지급은 QuestCompleted 를 구독해서 처리.
/// </summary>
public class QuestLog
{
    public event Action<QuestSO> QuestAccepted;
    public event Action<QuestSO> QuestCompleted;

    private readonly Dictionary<QuestSO, QuestState> states = new();

    public QuestState GetState(QuestSO quest)
    {
        return quest != null && states.TryGetValue(quest, out var state) ? state : QuestState.None;
    }

    public bool Accept(QuestSO quest)
    {
        if (quest == null || GetState(quest) != QuestState.None) return false;

        states[quest] = QuestState.Accepted;
        QuestAccepted?.Invoke(quest);
        return true;
    }

    public bool Complete(QuestSO quest)
    {
        if (GetState(quest) != QuestState.Accepted) return false;

        states[quest] = QuestState.Completed;
        QuestCompleted?.Invoke(quest);
        return true;
    }

    public void Clear() => states.Clear();
}
