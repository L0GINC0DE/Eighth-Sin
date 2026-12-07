/// <summary>
/// 전투가 아닌, UI 로 상호작용하는 스테이지의 베이스.
/// 플레이어가 나가기를 누르면 UI 에서 Leave() 를 호출해 스테이지를 끝낸다.
/// UI 는 StageManager.NodeEntered 시점에 CurrentStage 타입을 보고 맞는 화면을 열면 된다.
/// </summary>
public abstract class InteractStage : Stage
{
    public void Leave()
    {
        Finish(StageResult.Clear);
    }
}
