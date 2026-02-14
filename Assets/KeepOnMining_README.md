# Keep on Mining 스타일 - 유니티 채굴 게임

Keep on Mining! 게임을 참고하여 만든 인크리멘탈 채굴 게임 프로토타입입니다.

## 빠른 시작

1. **데이터 에셋 생성**  
   메뉴: `KeepOnMining > Create Default Pickaxe & Skill Data`  
   → `Assets/Data` 폴더에 곡괭이/스킬/탤런트 ScriptableObject 생성

2. **바위 프리팹 생성**  
   메뉴: `KeepOnMining > Create Rock Prefab`  
   → `Assets/Prefabs/Rock.prefab` 생성

3. **데모 씬 생성**  
   메뉴: `KeepOnMining > Create Demo Scene`  
   → 게임 매니저, 리소스, 플레이어 채굴, 캔버스(리소스 패널) 자동 배치

4. **만들어진 데이터 연결** → 아래 [데이터 연결 위치](#데이터-연결-위치) 참고.

5. **플레이**  
   마우스를 바위 위에 올리면 자동 채굴됩니다. 자세한 조작은 아래 [게임 방법](#게임-방법) 참고.

## 게임 방법

1. **채굴하기**  
   **마우스 커서를 바위 위에 올려두기만 하면** 자동으로 채굴됩니다. 클릭할 필요 없이 호버만 하면 됩니다.

2. **광석 → 주괴**  
   바위가 깨지면 광석이 쌓입니다. 화면 왼쪽 위 **리소스 패널**에 광석/주괴 개수가 보입니다.  
   광석 5개당 주괴 1개로 제작할 수 있으므로, 리소스 패널에 "Craft" 버튼이 있다면 눌러서 주괴를 만드세요.

3. **곡괭이**  
   주괴가 모이면 **더 좋은 곡괭이**를 제작할 수 있습니다. 곡괭이 패널에서 제작·장착하면 채굴 데미지/속도가 올라갑니다.

4. **스킬 트리**  
   주괴를 소비해 **스킬 노드**를 해금하면 데미지·공격 속도·광석 드롭량이 영구적으로 증가합니다.

5. **레벨업 & 탤런트**  
   바위를 부수면 경험치가 쌓여 **레벨업**합니다. 레벨업 시 **탤런트 포인트**를 받고, 탤런트 버튼을 누르면 3장의 카드 중 1장을 골라 보너스를 영구 적용할 수 있습니다.

**요약**: 돌에 마우스 올리기 → 광석 모으기 → 주괴 제작 → 곡괭이/스킬/탤런트로 강해지기.

## 데이터 연결 위치

씬에서 **어느 오브젝트의 어느 필드**에 에셋을 넣으면 되는지 정리한 표입니다.

| 씬에서 찾을 오브젝트 | 컴포넌트 | Inspector 필드 이름 | 넣을 에셋 |
|---------------------|----------|--------------------|-----------|
| **GameSystems** | CraftingManager | **All Pickaxes** | `Assets/Data/Pickaxe_Copper`, `Pickaxe_Iron` 등 (배열에 드래그) |
| **GameSystems** | SkillTreeManager | **All Nodes** | `Assets/Data/Skill_Damage` 등 (배열에 드래그) |
| **GameSystems** | TalentCardManager | **Card Pool** | `Assets/Data/Talent_StrongArm`, `Talent_QuickSwing` 등 (배열에 드래그) |
| **PlayerMiner** | PickaxeController | **Default Pickaxe** | `Assets/Data/Pickaxe_Copper` (처음 장착할 곡괭이 1개) |
| **(빈 오브젝트 생성)** | RockSpawner | **Rock Prefabs** | `Assets/Prefabs/Rock` 프리팹 (배열 Size 1 이상, 요소에 할당) |

- **Create Demo Scene**으로 씬을 만들었다면 **GameSystems**, **PlayerMiner** 오브젝트가 이미 있습니다.
- **RockSpawner**는 데모 씬에 없으므로, 빈 GameObject를 만들고 `RockSpawner` 컴포넌트를 추가한 뒤 **Rock Prefabs**에 Rock 프리팹을 넣어야 바위가 스폰됩니다.
- **Rock 프리팹** 자체: 프리팹을 선택한 뒤 Inspector에서 **Rock (Script)** 의 **Ore Type**을 Copper, Iron 등 원하는 값으로 바꿀 수 있습니다.
- **MiningArea**, **CraftingManager**의 `pickaxeController` 등은 코드에서 `FindFirstObjectByType`으로 찾으므로 비워 두어도 됩니다. (필요하면 PlayerMiner 오브젝트를 끌어다 넣어도 됨)

## 구조

- **Game**: `GameManager`, `ResourceManager`, `Rock`, `PlayerMiner`, `PickaxeController`, `MiningArea`, `SkillTreeManager`, `CraftingManager`, `TalentCardManager`, `IdleMine`, `RockSpawner`
- **UI**: `ResourcePanelUI`, `SkillTreePanelUI`, `PickaxePanelUI`, `TalentCardPanelUI`, `LevelXPUI`
- **Data**: `PickaxeData`, `SkillNodeData`, `TalentCardData` (ScriptableObject)

## 게임플레이 요약

- **채굴**: 바위에 마우스 호버 시 현재 곡괭이 데미지로 자동 타격.
- **광석/주괴**: 바위 파괴 시 광석 드롭 → 리소스 UI에서 주괴 제작 (기본 5광석당 주괴 1개).
- **스킬 트리**: 주괴를 소비해 노드 해금 → 데미지/공속/광석 드롭 영구 증가.
- **곡괭이**: 주괴로 새 곡괭이 제작 후 장착.
- **탤런트**: 레벨업 시 탤런트 포인트 → 3장 카드 중 1장 선택 (보너스 적용, 바위 HP도 소폭 증가).
- **MiningArea**: 영역 내 바위에 자동 데미지 (아이들 채굴).
- **RockSpawner**: 영역 내에 바위 계속 스폰.

씬에 `RockSpawner`와 바위 프리팹을 넣고, Data/매니저 참조만 연결하면 바로 플레이 가능합니다.
