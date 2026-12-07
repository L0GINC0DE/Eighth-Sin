using System;

public enum StageResult { Clear, Fail }

/// <summary>
/// 런타임 스테이지 하나. 데이터(StageSO)와 분리된 실행 상태를 가진다.
/// 종류별 동작은 상속해서 OnEnter / OnExit 에 구현.
/// </summary>
public abstract class Stage
{
    public event Action<Stage, StageResult> Finished;

    protected StageContext Context { get; private set; }
    public bool IsRunning { get; private set; }
    private bool isFinished;

    public void Enter(StageContext context)
    {
        if (IsRunning) return;

        Context = context;
        IsRunning = true;
        isFinished = false;
        OnEnter();
    }

    public void Exit()
    {
        if (!IsRunning) return;

        IsRunning = false;
        OnExit();
    }

    protected void Finish(StageResult result)
    {
        if (!IsRunning || isFinished) return;

        isFinished = true;
        Finished?.Invoke(this, result);
    }

    protected abstract void OnEnter();
    protected virtual void OnExit() { }
}
