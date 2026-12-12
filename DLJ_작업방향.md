# DLJ 작업 방향성 정리

> 기준: `DLJ` 브랜치, 2026-12-13 작업 트리 (커밋 안 된 변경 포함)
> 범위: `Assets/01. Script/DLJ` 아래 스크립트 약 3,000줄

---

## 0. 한 줄 요약

**데이터·로직 뼈대는 거의 다 깔려 있음. 근데 서로 연결이 안 돼 있고, UI가 없어서 아직 "한 판"이 안 돌아감.**
다음 목표는 새 기능 추가가 아니라 **맵 → 전투 → 보상 → 다음 노드**가 처음부터 끝까지 한 바퀴 도는 것.

---

## 1. 지금 어디까지 와 있나

| 영역 | 상태 | 핵심 파일 |
|---|---|---|
| 턴 전투 | ✅ 동작 (플레이어 ↔ 적 순서, 승패 판정) | `TurnManager.cs`, `AttackCommand.cs`, `BattleUnit.cs` |
| 주사위 → 스킬 스택 | ✅ 동작 (클릭/드래그로 스택 +1, 스택 1개로 스킬 1회) | `DiceStack.cs`, `DiceClick.cs`, `Skill/SkillStack.cs` |
| 스킬 | ✅ 공격/방어 2종 | `Skill/SkillSO.cs`, `AttackSkillSO.cs`, `DefenseSkillSO.cs`, `GuardModule.cs` |
| 체력 / 침식도 | ✅ 침식도 = 체력 뒤집어 보기 | `HealthModule.cs`, `ErosionModule.cs`, `PlayerHealthBar.cs` |
| 스테이지 구조 | 🟡 로직만 있음 | `Stage/Stage.cs`, `StageManager.cs`, `StageContext.cs` |
| 맵 랜덤 생성 | 🟡 생성기 있음, 화면 없음 | `Map/MapGeneratorSO.cs`, `MapSO.cs`, `MapNode.cs`, `ShuffleBag.cs` |
| 상점 / 퀘스트 | 🟡 로직만 있음, 호출하는 곳 없음 | `Interact/ShopStage.cs`, `Quest/*` |
| 인벤토리 / 아이템 | 🟡 데이터 + 뷰 일부 | `Items/*`, `ItemBoxUI.cs`, `ItemBoxWheelScroll.cs` |
| 적 데이터 | 🔴 `EnemySO` 만들어놓고 아무도 안 씀 | `Enemy/EnemySO.cs` |
| 패시브 | 🔴 베이스만, 구현체·발동 처리 없음 | `Skill/PassiveSO.cs` |
| 카탈로그 | 🟡 만들어짐, 쓰는 곳 없음 | `Catalog/*` |

**호출처가 0인 API**: `StageManager.StartMap / SelectNode`, `ShopStage.TryPurchase`, `InteractStage.Leave`, `PassiveSO.Activate`, `ErosionModule.ReduceErosion`, `QuestLog.QuestCompleted` 구독자, `EnemySO.Drops`
→ 만들어둔 건 많은데 아직 아무도 안 부름. 그게 지금 상태.

---

## 2. 먼저 고칠 것 (버그 / 위험)

새 거 얹기 전에 정리해두는 게 나음. 나중에 디버깅하는 게 더 귀찮으니까.

### 2-1. `TurnManager.EnemyRoutine` — 죽은 적 차례에 엉뚱한 유닛이 공격
```csharp
EnemyTurn(enemy);                         // 죽은 적이면 CurrentUnit 갱신 안 하고 return
...
if (!CheckBattleEnd() || IsAlive(enemy))  // 전투가 안 끝났으면 죽은 적이어도 통과
    new AttackCommand(CurrentUnit, player).Execute();  // CurrentUnit = 이전 적 → 한 번 더 때림
```
- 적 2마리 중 앞의 적이 죽으면, **뒤의 적이 두 번 공격**함.
- 방향: 공격을 `EnemyTurn` 안으로 넣고, 죽은 적은 통째로 건너뛰기. 나중에 적 AI(스킬 사용) 들어갈 자리이기도 함.

### 2-2. `HealthModule.SetMaxHealth` — 계산이 깨져 있음
- `maxHealth`를 먼저 덮어쓴 뒤 비율을 구하고, `* (1f / 100f)` 로 최대 체력을 1/100로 만듦.
- 지금 호출처는 없지만, `EnemySO.MaxHealth` 를 적용하려면 반드시 쓰게 됨. 연결 전에 고칠 것.

### 2-3. 적 클래스가 두 갈래
- `Enemy` / `Enemy1` (Attacker·HealthModule 직접 참조) vs `BattleUnit` (실제로 전투에 쓰이는 쪽)
- `TestEnemy` 는 `Start()` 에서 `AddTurn`·`StartTurn` 을 직접 부름 → `BattleStage` 로 스폰하면 **전투를 두 번 시작하려 함**.
- 방향: `BattleUnit` 하나로 통일. `Enemy`/`Enemy1` 은 정리 대상, `TestEnemy` 는 테스트 씬 전용으로 격리.

### 2-4. 자잘한 것
- `HealthModule.TakeDamage` 의 안 쓰는 `previous` 변수.
- `MapNode.cs` 의 `MapArea`(마을/성/격전지)는 생성기에서 어떻게 쓰이는지 확인 필요.

---

## 3. 작업 순서 제안

의존성 순서대로. 앞 단계가 안 되면 뒤 단계는 테스트도 못 함.

### 1단계 — 적 데이터 연결 (`EnemySO` → 실제 적)
- `BattleStageSO` 가 `BattleUnit` 프리팹 대신 **`EnemySO` 목록**(+ 공용 적 프리팹 1개)을 들게 바꿀지 결정.
- 스폰 시 `EnemySO` 의 `MaxHealth`, `Attack` 을 `HealthModule` / `Attacker` 에 주입. (2-2 수정 선행)
- 스프라이트·이름 표시용 필드가 `EnemySO` 에 없음 → 추가 필요.
- **결정 필요**: 적마다 프리팹을 따로 둘지, 프리팹 1개 + 데이터만 갈아끼울지.

### 2단계 — 적 행동 (AI)
- 지금 적은 기본 공격만 함. `EnemySO.Skills` 를 쓰는 차례 로직 필요.
- 적은 스택이 없으니 `SkillCommand` 를 그대로 못 씀 → 스택 없는 실행 경로를 따로 두거나, 적용 `SkillStack` 을 무한으로.
- 다음 턴 행동 예고(인텐트) UI 할 거면 여기서 같이 설계.

### 3단계 — 패시브 발동
- 스폰 시 `EnemySO.Passives` 각각 `Activate(unit)` 호출, 받은 `IDisposable` 을 보관했다가 디스폰 때 `Dispose`.
- 보관 위치는 `BattleStage` 가 자연스러움 (스폰/디스폰을 이미 거기서 함).
- 첫 구현체 1~2개 만들어서 구조 검증 (예: 피격 시 반격, 사망 시 폭발).
- `HealthModule` 에 `OnHit(int damage)` 처럼 **피해량을 넘기는 이벤트**가 필요해질 가능성 높음.

### 4단계 — 맵 화면 + 한 판 루프
- 맵 UI: `StageManager.GetSelectableNodes()` 로 선택지 표시 → `SelectNode()`.
- `NodeEntered` 에서 `CurrentStage` 타입 보고 전투/상점/퀘스트 화면 전환.
- `NodeFinished` 에서 맵으로 복귀, `MapCleared` 에서 클리어 처리.
- **실패(`StageResult.Fail`) 처리가 아직 아무 데도 없음** → 게임오버 흐름 필요.
- 씬 구성이 크게 바뀌는 단계라 `Ingame.unity` 손댈 범위를 먼저 정할 것.

### 5단계 — 보상 루프
- 전투 클리어 → `EnemySO.Drops` 확률 굴려서 `Inventory.Add`.
- 침식도 감소 획득처(`ReduceErosion`) 결정: 적 처치? 퀘스트 보상? 휴식 노드?
- 퀘스트 보상: `QuestLog.QuestCompleted` 구독자 만들기. `QuestSO` 에 보상 필드 추가.
- 스킬 획득 경로: 지금 `SkillLoadout` 은 인스펙터에서만 넣음 → 상점/보상으로 스킬을 얻는 경로 필요.

### 6단계 — 상점·퀘스트 UI
- `ShopStage.RemainingStock`, `CanPurchase`(결제 버튼 활성화), `TryPurchase`, `Leave` 연결.
- `QuestGiveStage.Accept` / `QuestCompleteStage.TryComplete` 연결.
- 이미 작업 중인 `ItemBoxUI` / `InventoryView` 와 이어붙이기.

### 7단계 — 정리
- `SOCatalog` 는 세이브/로드 들어갈 때 진짜 쓰임 (id → SO 복원). 그 전까진 급하지 않음.
- 런 간 저장(메타 진행)은 한 판 루프가 완성된 뒤에 생각.

---

## 4. 기획 쪽에 물어봐야 할 것

코드 짜기 전에 답이 있어야 하는 것들. 모르는 채로 짜면 두 번 짜게 됨.

1. 적 1마리 = 프리팹 1개? 아니면 공용 프리팹 + 데이터?
2. 적도 스킬을 스택 소모로 쓰나, 아니면 패턴(턴마다 정해진 행동)인가?
3. 적 다음 행동을 미리 보여주나?
4. 침식도는 어디서 줄어드나? (전투 보상 / 퀘스트 / 휴식 / 아이템)
5. 패배하면 판 전체가 끝나나, 마지막 노드로 돌아가나?
6. 보스 전투는 일반 전투와 뭐가 다른가? (`BossStage` 는 지금 일반 전투와 동일)
7. 퀘스트 완료 조건 종류 (지금은 받기만 하면 완료 가능)
8. 아이템은 패시브 효과를 가지나? (`ItemSO` 는 지금 표시 정보만 있음)

---

## 5. 지금 커밋 안 된 것

정리 들어가기 전에 한 번 끊어두는 게 좋음.

- 수정: `DiceStack.cs`, `HealthModule.cs`, `ItemBoxUI.cs`, `PlayerHealthBar.cs`, `MapNode.cs`, `MapSO.cs`, `StageManager.cs`, `TurnManager.cs`, `Ingame.unity`
- 새 파일: `Catalog/`, `Enemy/`, `Skill/`, `DiceClick.cs`, `SpriteHitArea.cs`, `MapGeneratorSO.cs`, `ShuffleBag.cs`, SO 에셋 3개
- 남의 파일: `Assets/03. Image/KSW/.../AngelRing-Sheet.png.meta` 도 바뀌어 있음 → 의도한 건지 확인. 아니면 되돌리기.
