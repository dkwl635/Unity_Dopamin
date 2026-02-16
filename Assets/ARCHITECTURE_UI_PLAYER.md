# UI ↔ 플레이어/게임 시스템 관계도

Keep on Mining 스타일 게임에서 **UI**와 **플레이어·매니저**가 어떻게 연결되는지 정리한 문서입니다.

---

## 게임 사이클 (세션 기반)

1. **1분(설정 가능) 동안 채굴** → 광석은 런타임(ResourceManager)에 누적
2. **세션 종료** → 결과창 표시, 광석 3개 = 주괴 1개 변환
3. **저장 버튼** → 주괴를 인벤토리(InventoryManager)에 영구 저장
4. **다시 시작** → 새 세션, 광석 초기화

- **런타임 리소스**: ResourceManager (광석) - 세션마다 초기화
- **영구 리소스**: InventoryManager (주괴) - PlayerPrefs 저장, 곡괭이/스킬 강화에 사용

---

## 0. Mermaid 다이어그램 (지원 환경에서 렌더링)

```mermaid
flowchart TB
    subgraph Input["플레이어 입력"]
        PM[PlayerMiner]
    end

    subgraph Player["플레이어 (PlayerMiner)"]
        PC[PickaxeController]
    end

    subgraph World["게임 월드"]
        Rock[Rock]
    end

    subgraph Managers["게임 매니저"]
        RM[ResourceManager]
        GM[GameManager]
        CM[CraftingManager]
        STM[SkillTreeManager]
        TCM[TalentCardManager]
    end

    subgraph UI["UI"]
        RP[ResourcePanelUI]
        LX[LevelXPUI]
        PP[PickaxePanelUI]
        SP[SkillTreePanelUI]
        TP[TalentCardPanelUI]
    end

    PM -->|GetTotalDamage| PC
    PM -->|TakeDamage| Rock
    Rock -->|AddOre| RM
    Rock -->|OnRockMined| GM

    PC -.->|데미지/공속 배율| STM
    PC -.->|보너스| TCM
    CM -->|EquipPickaxe| PC

    RM -->|OnOreChanged, OnBarChanged| RP
    GM -->|OnLevelChanged, OnXpChanged, OnTalentPointsChanged| LX
    GM -->|OnTalentPointsChanged| TP
    CM -->|OnEquipped| PP
    STM -->|OnNodeUnlocked| SP

    TP -->|SelectCard| TCM
    PP -->|Equip, TryCraft| CM
    SP -->|TryUnlock| STM
    RP -->|CraftBarsFromOre| RM
```

---

## 1. 전체 데이터 흐름 (개략)

```
[플레이어 입력]                    [게임 월드]
     │                                  │
     ▼                                  ▼
┌─────────────┐                  ┌──────────┐
│ PlayerMiner │ ──마우스 호버──► │   Rock   │
│  (채굴)     │ ◄──데미지 적용── │  (바위)  │
└──────┬──────┘                  └────┬─────┘
       │                              │ 파괴 시
       │ PickaxeController            │ • ResourceManager.AddOre()
       │ (곡괭이 스탯)                 │ • GameManager.OnRockMined()
       │                              ▼
       │         ┌──────────────────────────────────────┐
       │         │           게임 매니저들               │
       │         │  ResourceManager │ GameManager       │
       │         │  CraftingManager │ SkillTreeManager  │
       │         │  TalentCardManager                   │
       │         └──────────────────┬───────────────────┘
       │                            │
       │                            │ 이벤트 구독 (OnXpChanged 등)
       │                            ▼
       │         ┌──────────────────────────────────────┐
       │         │              UI 컴포넌트             │
       │         │  ResourcePanelUI │ LevelXPUI         │
       │         │  PickaxePanelUI  │ SkillTreePanelUI  │
       │         │  TalentCardPanelUI                   │
       │         └──────────────────────────────────────┘
       │
       └── PickaxeController가 사용: SkillTreeManager, TalentCardManager
           → 데미지·공속·광석 드롭 배율 적용
```

---

## 2. UI ↔ 매니저 ↔ 플레이어 연결표

| UI 컴포넌트 | 구독하는 매니저/이벤트 | 표시·제어하는 데이터 | 플레이어와의 관계 |
|-------------|------------------------|----------------------|-------------------|
| **ResourcePanelUI** | ResourceManager (OnOreChanged, OnBarChanged) | 광석/주괴 수량, Craft 버튼 | 플레이어가 Rock 채굴 → ResourceManager.AddOre → UI 갱신. 제작한 주괴는 곡괭이·스킬 해금에 사용 |
| **LevelXPUI** | GameManager (OnLevelChanged, OnXpChanged) | 레벨, XP 바 | 플레이어가 Rock 파괴 → GameManager.OnRockMined → AddXp → UI 갱신 |
| **PickaxePanelUI** | CraftingManager (OnEquipped) | 곡괭이 목록, 장착 상태, 제작/장착 버튼 | CraftingManager.Equip → PickaxeController.EquipPickaxe → PlayerMiner가 적용한 데미지·공속 변경 |
| **SkillTreePanelUI** | SkillTreeManager (OnNodeUnlocked) | 스킬 노드 목록, 배율(데미지/공속/광석) | SkillTreeManager 해금 → PickaxeController.GetTotalDamage/GetTotalAttackRate/GetOreDropMultiplier에 반영 → 채굴 효율 상승 |
| **TalentCardPanelUI** | GameManager (OnTalentPointsChanged) | 탤런트 포인트, 카드 선택 패널 | 레벨업 시 포인트 → TalentCardManager.SelectCard → PickaxeController에 보너스 적용 |
| **GameplayHintUI** | 없음 (정적 텍스트) | 게임 방법 안내 | 플레이어 조작법 안내만 담당 |

---

## 3. 플레이어 → 채굴 → 매니저 흐름 (상세)

### 3.1 채굴 한 사이클

1. **PlayerMiner**  
   - 마우스가 바위 위에 있으면 `PickaxeController.GetTotalDamage()`로 데미지 계산  
   - `_hoveredRock.TakeDamage(damage)` 호출  

2. **Rock.TakeDamage**  
   - HP 감소 → 0 이하 시 `Die()` 호출  

3. **Rock.Die**  
   - `ResourceManager.Instance.AddOre(oreType, drop)` → 광석 증가  
   - `GameManager.Instance.OnRockMined()` → 경험치 증가, 레벨업 시 탤런트 포인트  

4. **UI**  
   - ResourceManager.OnOreChanged → ResourcePanelUI 갱신  
   - GameManager.OnXpChanged / OnLevelChanged / OnTalentPointsChanged → LevelXPUI, TalentCardPanelUI 갱신  

### 3.2 플레이어 데미지 계산 (PickaxeController)

```
최종 데미지 = 곡괭이 기본 데미지
           × SkillTreeManager.GetDamageMultiplier()
           × TalentCardManager.TotalDamageBonus

최종 공속 = 곡괭이 기본 공속
         × SkillTreeManager.GetAttackRateMultiplier()
         × TalentCardManager.TotalRateBonus

광석 드롭 배율 = SkillTreeManager.GetOreDropMultiplier()
               × TalentCardManager.TotalOreDropBonus
```

→ UI에서 스킬/탤런트를 사용하면 이 값들이 바뀌어 채굴 효율에 반영됩니다.

---

## 4. 이벤트 기반 연결 (구독 관계)

```
ResourceManager
  ├─ OnOreChanged  ──► ResourcePanelUI.Refresh
  └─ OnBarChanged  ──► ResourcePanelUI.Refresh

GameManager
  ├─ OnLevelChanged       ──► LevelXPUI.Refresh, TalentCardPanelUI.Refresh
  ├─ OnXpChanged          ──► LevelXPUI.Refresh
  └─ OnTalentPointsChanged ──► TalentCardPanelUI.Refresh

CraftingManager
  └─ OnEquipped  ──► PickaxePanelUI.Refresh

SkillTreeManager
  └─ OnNodeUnlocked  ──► SkillTreePanelUI.Refresh
```

UI는 매니저의 이벤트를 구독하고, `Refresh()`로 화면을 갱신합니다.

---

## 5. 컴포넌트 의존성 요약

| 컴포넌트 | 의존하는 싱글톤/매니저 |
|----------|------------------------|
| PlayerMiner | PickaxeController (같은 GameObject) |
| PickaxeController | SkillTreeManager, TalentCardManager |
| Rock | ResourceManager, GameManager |
| ResourcePanelUI | ResourceManager |
| LevelXPUI | GameManager |
| PickaxePanelUI | CraftingManager |
| SkillTreePanelUI | SkillTreeManager |
| TalentCardPanelUI | GameManager, TalentCardManager |
| CraftingManager | ResourceManager, PickaxeController |
| SkillTreeManager | ResourceManager |
| TalentCardManager | GameManager |

---

## 6. 에디터 셋업 (KeepOnMining 메뉴)

Unity 상단 메뉴 **KeepOnMining** 하위에서 데모 씬·UI·데이터를 생성·연결할 수 있습니다.

| 메뉴 경로 | 스크립트 | 역할 |
|----------|----------|------|
| **Create / Demo Scene** | KeepOnMiningSceneSetup | 새 씬 + GameSystems/Player/Canvas/전체 UI 한 번에 생성 |
| **Create / Rock Prefab** | CreateRockPrefab | Rock 프리팹 생성 |
| **Create / Default Pickaxe & Skill Data** | CreateDefaultData | Pickaxe/Skill/Talent ScriptableObject 에셋 생성 |
| **Setup / Game Session & Result Panel** | SetupUIRefrences | GameSystems에 매니저 + ResultPanel 추가 |
| **Setup / Preparation Panel** | SetupUIRefrences | PreparationPanel 생성 및 참조 연결 |
| **Setup / UI Prefabs & References** | SetupUIRefrences | 버튼 프리팹 생성 + 씬 내 UI 컴포넌트 참조 자동 연결 |
| **Setup / Fix TMP Missing Font (current scene)** | SetupUIRefrences | 씬 내 TMP_Text에 기본 폰트 할당 |
| **Setup / Set All UI Text to English (current scene)** | SetupUIRefrences | UI 텍스트 영문 기본값으로 일괄 설정 |
| **Debug / Test Breakpoint** | BreakpointTest | 개발용: 중단점 테스트 |

**권장 사용 흐름**

- **처음부터 데모 씬 만들기**: `Create / Demo Scene` 실행 후, 필요 시 `Create / Rock Prefab`, `Create / Default Pickaxe & Skill Data`로 에셋 추가.
- **기존 씬에 UI만 추가**: `Setup / Game Session & Result Panel`, `Setup / Preparation Panel` 등 개별 메뉴 실행 후 `Setup / UI Prefabs & References`로 참조 연결.
- **TMP 폰트 깨짐**: `Setup / Fix TMP Missing Font` 또는 `Setup / Set All UI Text to English` 실행.

공통 경로·폰트·UI 생성 헬퍼는 `Assets/Scripts/Editor/KeepOnMiningEditorShared.cs`에 정의되어 있습니다.

---

## 7. 한 줄 요약

- **플레이어(PlayerMiner + PickaxeController)**가 Rock을 채굴하면 **ResourceManager**, **GameManager**에 광석·경험치가 쌓이고,
- **UI**는 이 매니저들의 이벤트를 구독해 화면을 갱신하며,
- **곡괭이/스킬/탤런트** 선택 UI를 통해 플레이어의 채굴 성능이 바뀌는 구조입니다.
