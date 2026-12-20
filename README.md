# 빵집전쟁 (Bakery War)

손님이 주문한 화살표 커맨드를 제한 시간 안에 입력해 빵을 팔고, 폭탄빵을 던져 경쟁 빵집과 겨루는 2D 아케이드 게임입니다.

🏆 **2025 대전 inD 게임잼 완성도 부문 우수상** · [관련 기사](https://www.gcn.kr/news/articleView.html?idxno=42474)

| 항목 | 내용 |
| --- | --- |
| 개발 기간 | 2025.07.11 ~ 07.13 (게임잼, 약 44시간) |
| 엔진 / 언어 | Unity 2022.3 (2D) / C# |
| 장르 | 2D 아케이드 · 커맨드 입력 대전 (PC) |
| 개발 인원 | 5인 (기획 1, 개발 3, 아트 1) |

## 🎮 게임 방법

- 손님이 나타나면 주문한 화살표 커맨드가 화면에 표시됩니다. 제한 시간(5초) 안에 순서대로 입력하면 빵이 팔리고, 콤보만큼 체력이 오릅니다.
- 틀리면 커맨드를 처음부터 다시 입력해야 하고, 시간 안에 못 끝내면 손님이 떠나고 콤보가 끊깁니다.
- 10초마다 폭탄빵이 준비되어, 다음 주문을 성공하면 경쟁 빵집에 던져 피해를 줍니다. 경쟁 빵집이 던지는 폭탄은 패링해야 피해를 피할 수 있습니다.
- 2분 안에 경쟁 빵집 체력을 0으로 만들거나, 시간이 끝났을 때 경쟁 빵집보다 체력이 많으면 스테이지를 클리어합니다.
- 스테이지가 오를수록 커맨드 규칙이 바뀝니다.

| 스테이지 | 규칙 |
| --- | --- |
| 1 | 방향키 6개, 정방향 |
| 2 | 7개, 스페이스 키 추가 |
| 3 | 8개, 30% 확률로 역방향 모드(5개): 표시된 방향의 반대를 입력하고, 배경색이 바뀌어 알려 줌 |

## 🏗️ 게임 구조

씬은 `TitleScene`(타이틀·스토리) → `MainStage`(스테이지 1~3 진행) 두 개로 나뉩니다. `MainStage` 안에서 매니저들이 싱글턴으로 서로를 참조하며 한 판을 진행합니다.

```mermaid
flowchart LR
  Input[PlayerInputManager<br/>Input System] -->|방향키·스페이스| Arrow[ArrowSystem<br/>주문 커맨드·폭탄빵]
  Input -->|좌·우 패링 키| Enemy[EnemyAttackController<br/>경쟁 빵집 공격·패링]
  Arrow -->|체력 회복·콤보| GM[GameManager<br/>체력·제한 시간·승패]
  Arrow -->|폭탄 피해| Stage[Stage<br/>경쟁 빵집 체력·자동 회복]
  Enemy -->|폭탄 피해| GM
  DB[(StageDatabase<br/>ScriptableObject)] --> Stage
  GM --> UI[UIManager<br/>체력바·타이머·콤보]
  GM --> Dialog[DialogManager<br/>컷씬 대화]
  GM --> Sound[SoundManager]
```

| 구성 요소 | 역할 |
| --- | --- |
| `GameManager` | 스테이지 시작·종료, 플레이어 체력과 콤보, 2분 제한 시간, 일시정지·재시작, 승패 판정과 엔딩 |
| `ArrowSystem` | 손님 주문 커맨드 생성과 입력 판정, 5초 입력 타이머, 폭탄빵 대기시간과 투척 |
| `EnemyAttackController` | 경쟁 빵집의 무작위 좌·우 폭탄 공격, 경고 표시, 패링 판정 |
| `Stage` + `StageDatabase` | 스테이지별 데이터(경쟁 빵집 체력, 자동 회복량·주기, 폭탄 피해, 클리어 보너스)를 ScriptableObject로 관리 |
| `PlayerInputManager` | Input System 액션을 커맨드 입력과 패링으로 나눠 전달 |
| `UIManager`, `DialogManager`, `TextManager` | 인게임 UI, 스테이지 사이 대화, 스토리 텍스트 연출 |
| `SoundManager` | 배경음과 효과음 재생 |

**한 판의 흐름**: 스테이지 데이터 로드 → 3초 준비 → 주문 커맨드 입력과 경쟁 빵집 공격이 동시에 진행 → 경쟁 빵집 체력 0 또는 2분 경과 시 체력 비교로 클리어·게임오버 → 대화 후 다음 스테이지, 3스테이지 클리어 시 엔딩

## 👤 조상열 담당 부분

> 포트폴리오: [chosangyeol.github.io](https://chosangyeol.github.io/indgamegem.html)

핵심 게임 로직과 팀원 브랜치 통합을 맡아, 직접 작성한 게임 코드의 약 62%(약 1,390줄)를 작성했고 커밋 122개 중 82개를 올렸습니다.

| 영역 | 담당 내용 | 주요 파일 |
| --- | --- | --- |
| 커맨드 입력 | 화살표 시퀀스 생성과 입력 판정, 스페이스·역방향 모드, 입력 연출 | `ArrowSystem`, `PlayerInputManager`, `ArrowTimer` |
| 게임 흐름 | 체력, 콤보, 제한 시간, 일시정지·재시작, 엔딩 | `GameManager` |
| 스테이지 | 스테이지별 커맨드 규칙과 데이터 | `Stage`, `StageData` |
| 연출 | 컷씬 대화, 튜토리얼 팝업, 사운드 관리 | `DialogManager`, `Dialog`, `TutorialPop`, `SoundManager` |
| 통합 | 저장소·폴더 구조 세팅, 팀원 작업 병합과 UI·애니메이션 연결 | |

## 📁 구조

```
Assets/02. Scripts/
├─ MainSystem/   커맨드 입력, 스테이지
├─ Dialog/       컷씬 대화
├─ Sound/        사운드
├─ UI/           타이틀, 타이머, UI
└─ GameManager.cs 등 게임 흐름
```
