# AI_WORK_GUIDE.md — Wide Deep Drill Plus

> **필수 선행 문서:** 먼저 루트의 [README.md](README.md)를 읽고, 이어서 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD) 전체를 읽습니다. 공통 개발 규칙은 베이스 README가 기준이며, 이 파일에는 프로젝트 고유 정보만 기록합니다.

## 1. 프로젝트 개요

- 모드 이름: Wide Deep Drill Plus
- PackageId: `Lilly.WideDeepDrillPlus`
- 저장소: https://github.com/RimWorldLilly/Wide-Deep-Drill-Plus
- 지원 버전: RimWorld 1.7 전용
- 의존성: Harmony 3.0, Wide Deep Drill (`Natsuki.guangjue.deepdrill`)
- 원본: 時穂의 [Wide Deep Drill](https://steamcommunity.com/sharedfiles/filedetails/?id=3628875027)
- 목적: 원본 수동·자동 심층 드릴의 배치/외형/작업 속성을 옵션화하며, 원본의 심층 자원별 허용 목록은 유지합니다.

## 2. 실제 프로젝트 구조

| 경로 | 역할 | 주의사항 |
|---|---|---|
| `Source/WideDeepDrillPlus.cs` | 모드 옵션, 설정 저장, Def 변경, Harmony 패치, 원본 설정 창 확장 | 주요 기능이 단일 C# 파일에 구현되어 있습니다. 관련 패치와 UI를 함께 확인합니다. |
| `Source/WideDeepDrillPlus.csproj` | net10.0 프로젝트 및 RimWorld/Harmony/원본 모드 참조 | 프로젝트 이름은 `WideDeepDrillPlus.csproj`입니다. |
| `1.7/Assemblies/WideDeepDrillPlus.dll` | 게임이 로드하는 컴파일 결과 | 소스 변경 후 Build.bat으로 다시 빌드해야 합니다. |
| `Languages/English/Keyed/Settings.xml` | 영어 UI 번역 | 한국어 키와 동기화합니다. |
| `Languages/Korean/Keyed/Settings.xml` | 한국어 UI 번역 | 영어 키와 동기화합니다. |
| `Textures/Lilly_64.png` | 모드 옵션 목록 아이콘 | About의 modIconPath가 이 파일을 참조합니다. |
| `About/About.xml` | 의존성, 지원 버전, 모드 아이콘, 버전, 간단한 설명 | 상세 기술 설명은 언어별 README에 기록합니다. |
| `Build.bat` | 루트에서 Source의 실제 프로젝트를 빌드 | `%~dp0Source\WideDeepDrillPlus.csproj` 상대 경로를 유지합니다. |
| `LoadFolders.xml` | 1.7 폴더와 루트 폴더를 로드 | 어셈블리는 `1.7/Assemblies` 아래에 있습니다. |

루트 `README.md`는 AI/공통 지침과 언어별 문서로 이동하는 짧은 진입 페이지입니다. 상세 기능 설명은 `README.ko.md`, `README.en.md`, `README.zh-CN.md`에 동등하게 유지합니다.

## 3. 구현 동작

### Def 옵션

- 수동 드릴 Def: `GuangJueDeepDrill`
- 자동 드릴 Def: `GuangJueDeepDrill_Auto`
- `DrillDefinitionSettings`는 처음 접근할 때 각 Def의 원래 점유 크기, 그래픽 크기, 상호작용 셀, 지형 요구 조건과 자동 드릴 원본 `workPerTick`을 캐시합니다.
- 모드 옵션의 재정의를 끄면 캐시한 원본 값을 복원합니다. 기본 설정은 현재 이전 Plus 버전과 동일하게 두 드릴 모두 1×1 점유/그래픽, 수동 상호작용 셀 (0, 0, -1), Walkable 지형, 하부 구조물 제한 우회가 켜져 있습니다.
- 그래픽 표시 크기를 바꾸면 `GraphicData.CopyFrom`을 이용해 해당 GraphicData의 캐시 그래픽을 무효화합니다. 크기 변경은 설정 UI에서 값이 바뀔 때만 적용하고 매 프레임 Def를 다시 쓰지 않습니다.
- 지형 허용 정의 선택 목록은 `DefDatabase<TerrainAffordanceDef>.AllDefsListForReading`에서 만듭니다.

### Harmony 패치

- `GuangJueDeepDrillSettings.GetWorkSpeedFactor`: 작업 속도 재정의가 켜진 경우에만 Plus 배율을 반환합니다. 끄면 원본 메서드를 실행합니다.
- `PlaceWorker_InvalidOverSubstructure.AllowsPlacing`: 수동/자동 심층 드릴 Def에 대해 각각 옵션이 켜진 경우에만 배치 검사를 통과시킵니다. 다른 건설물의 같은 PlaceWorker 동작은 건드리지 않습니다.
- `GuangJueDeepDrillSettings.DoWindowContents`: 원본 자원별 허용 목록을 유지하면서 Plus 작업 옵션을 원본 창 위쪽에 함께 표시합니다.
- `CompGJDD_AutoDeepDrill.PostSpawnSetup`: 자동 드릴이 생성된 뒤 현재 자동 작업량 설정을 다시 반영합니다.
- 모드 생성 시점에는 Def 데이터베이스가 아직 로드되지 않으므로, `LongEventHandler.ExecuteWhenFinished`에서 저장된 설정을 수동·자동 드릴 Def에 적용합니다.
- Mod Settings 로드의 `PostLoadInit` 단계에서 숫자 입력 버퍼를 `null`로 초기화합니다. RimWorld 숫자 입력 위젯이 첫 렌더에서 로드된 설정값으로 버퍼를 생성하도록 맡깁니다. 빈 문자열은 위젯의 기본 초기화 조건(`buffer == null`)을 통과하지 못하므로 사용하지 않습니다.
- `Dialog_ModSettings.PreClose`: 설정 창을 닫을 때 마지막 설정 저장을 보장합니다.

## 4. 설정 UI 항목

- 수동 드릴: 점유 크기 X/Z, 그래픽 크기 X/Z, 상호작용 셀 X/Z, 하부 구조물 배치 제한 우회.
- 자동 드릴: 점유 크기 X/Z, 그래픽 크기 X/Z, 하부 구조물 배치 제한 우회.
- 공통: 지형 허용 정의 선택.
- 작업: 작업 속도 재정의 토글 및 0.2~500배 수치, 자동 드릴 `workPerTick` 재정의 토글 및 1~60,000 수치.
- 각 속성 재정의는 개별 토글로 원본 값을 복원할 수 있습니다. 전체 초기화는 이전 Plus 기본 동작에 해당하는 값으로 되돌립니다.
- 원본의 자원별 채굴 허용/비허용 목록은 원본 설정 창 안에 계속 남습니다.

## 5. 호환성 및 주의사항

- 원본 Wide Deep Drill이 로드되지 않으면 해당 설정/패치 대상 타입과 Def를 찾을 수 없으므로 필수 의존성을 유지해야 합니다.
- 배치 제한 우회는 `PlaceWorker_InvalidOverSubstructure` 하나에만 적용합니다. 다른 PlaceWorker, 지형, 맵 경계 등의 제한은 우회하지 않습니다.
- 지형 설정은 두 드릴 Def 모두에 적용되는 공통 옵션입니다.
- 설정은 Mod Settings에 저장되며 개별 세이브 데이터에 새 필드를 추가하지 않습니다.
- 게임 시작 시 Def 로드가 끝난 뒤 저장된 옵션값을 다시 적용합니다. 숫자 입력칸은 저장된 값으로 초기화되며 입력 편집 중에는 입력 버퍼를 유지합니다.
- 원본 Workshop 설명은 중국어와 영어를 제공합니다. 원본 Workshop 파일의 Languages 폴더를 GitHub에서 직접 확인할 수는 없었으므로 추가 원본 게임 번역 여부는 미확인입니다. 이 저장소의 실제 게임 번역 폴더는 English와 Korean입니다. 중국어 README는 원본 설명 언어를 계승한 문서입니다.

## 6. 검증 상태 및 작업 시 주의

- [x] RimWorld 1.7 폴더/프로젝트/빌드 스크립트와 실제 경로 확인
- [x] Harmony 3.0 및 원본 Wide Deep Drill PackageId 확인
- [x] 원본/자동 드릴 Def 이름과 기존 옵션 구현 위치 확인
- [ ] 실제 RimWorld 1.7 설치에서 빌드 및 게임 실행 검증
- [x] Mod 인스턴스 생성 시 Def가 아직 로드되지 않은 초기화 순서를 고려해 옵션 적용을 로딩 완료 시점으로 지연
- [x] 설정 PostLoadInit 후 숫자 입력 버퍼 초기화 및 창 최초 표시 시 설정값 동기화
- [ ] 게임 내 모드 옵션 메뉴에서 각 토글/수치/지형 목록 검증
- [ ] 수동·자동 드릴 각각의 건설 배치와 상호작용 셀 검증

코드를 변경하면 이 가이드와 모든 언어별 README를 실제 구현에 맞춰 함께 갱신합니다. 빌드 또는 게임 테스트를 실행하지 않았다면 완료했다고 주장하지 않습니다.
