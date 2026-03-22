# 3D 근접 액션 MVP 개발 계획

## 1. 목표
- 목표: 4주 안에 3D 근접 액션 전투의 재미를 검증할 수 있는 프로토타입을 만든다.
- 기준: BREKEKEKEX 계열의 근접 액션 감각을 참고하되, 완성 게임이 아닌 전투 프로토타입에 집중한다.

## 2. 4주 후 도달 목표
- 플레이어가 이동, 회피, 공격, 가드 가능
- 적 2~3종과 전투 가능
- 테스트용 아레나 1개 이상 확보
- 카메라 충돌/시야 문제의 큰 결함 제거
- HP/UI/게임오버가 동작
- 기본 타격감 요소(SFX, VFX, 히트스톱) 확인 가능
- 가능하면 미니보스 1종 테스트 가능

## 3. MVP 범위
### 포함
- 플레이어 1캐릭터
- 무기 1종
- 기본 이동
- 3인칭 카메라
- 약공격 3타 내외
- 강공격 1종
- 회피 1종
- 가드 1종
- 피격/사망
- 적 2종 이상
- 테스트용 아레나 1개 이상
- HP UI, 게임오버, 재시작

### 제외
- 인벤토리
- 퀘스트
- 상점
- 장비 강화
- 스킬트리
- 복잡한 저장 시스템
- 다수 플레이어블 캐릭터
- 대화/연출 중심 콘텐츠

## 4. 4주 일정
### 1주차
- Input System 세팅
- 폴더 구조 정리
- 이동 구현
- 3인칭 카메라 구현
- 기본 공격 1종 구현
- 적 1종 임시 추적/피격 구현
- 디버그 Gizmo 추가

### 2주차
- 약공격 콤보 2~3타
- 강공격 1종
- 회피 롤
- 가드
- 피격 리액션
- 적 AI 확장
- 히트스톱/카메라 흔들림/피격 이펙트

### 3주차
- 적 2~3종 확장
- 아레나/좁은 공간/벽 충돌 테스트 공간 제작
- 플레이어 HP UI, 적 HP UI, 게임오버 UI
- 기본 사운드 연동

### 4주차
- 미니보스 또는 엘리트 적 1종
- 밸런스 1차 조정
- 공격/적 데이터 분리
- 상태 전이 정리
- 테스트 체크리스트 기반 검증

## 5. 추천 씬 구조
- `Bootstrap`
  - 공통 매니저 초기화
  - 첫 테스트 씬 진입
- `TestArena`
  - 플레이어 조작, 카메라, 타격감, 적 1~2종 검증
- `CombatPrototype`
  - 적 배치, 웨이브, 미니보스, UI 포함한 실제 테스트 루프

## 6. 폴더 구조
```text
Assets
├─ _Project
│  ├─ Art
│  ├─ Audio
│  ├─ Materials
│  ├─ Prefabs
│  │  ├─ Player
│  │  ├─ Enemies
│  │  ├─ Environment
│  │  └─ UI
│  ├─ Scenes
│  ├─ Scripts
│  │  ├─ Core
│  │  ├─ Player
│  │  ├─ Enemy
│  │  ├─ Combat
│  │  ├─ Camera
│  │  ├─ UI
│  │  ├─ Managers
│  │  └─ Data
│  ├─ ScriptableObjects
│  ├─ Animations
│  └─ Resources
```

## 7. 우선 제작 시스템
### 1차 필수
- `PlayerInputHandler`
- `PlayerController`
- `ThirdPersonCameraController`
- `PlayerStateMachine`
- `PlayerCombatController`
- `EnemyController`
- `EnemyHealth`
- `WeaponHitbox`

### 2차 필수
- `PlayerAnimator`
- `EnemyAnimator`
- `CameraCollisionHandler`
- `UIManager`
- `AudioManager`
- `HitStopController`

### 이후 확장
- `PoolManager`
- `CombatManager`
- `AttackData`
- `EnemyData`
- `MiniBossPatternController`

## 8. 스크립트 구조 요약
### Core
- `GameManager`: 게임 시작, 재시작, 게임오버 흐름 제어
- `SceneLoader`: 씬 전환 전담
- `TimeManager`: 히트스톱, 슬로우모션

### Player
- `PlayerInputHandler`: 입력 수집
- `PlayerController`: 이동/회전
- `PlayerStateMachine`: 플레이어 상태 전이
- `PlayerCombatController`: 공격/콤보/회피/가드
- `PlayerAnimator`: Animator 파라미터 제어
- `PlayerHealth`: 체력/사망
- `PlayerStats`: 기본 수치 관리

### Enemy
- `EnemyController`: 적 이동/추적/행동 총괄
- `EnemyStateMachine`: 적 상태 전이
- `EnemyCombatController`: 적 공격 실행
- `EnemyTargetSensor`: 플레이어 감지
- `EnemyHealth`: 적 체력
- `EnemyAnimator`: 적 Animator 제어
- `EnemyData`: 적 데이터

### Combat
- `WeaponHitbox`: 공격 판정
- `Hurtbox`: 피격 판정
- `DamageReceiver`: 데미지 적용
- `AttackData`: 공격 수치 데이터
- `HitEffectSpawner`: 타격 이펙트
- `HitStopController`: 히트스톱

### Camera
- `ThirdPersonCameraController`: 추적, 회전, 거리 제어
- `CameraCollisionHandler`: 카메라 벽 충돌 보정
- `CameraShakeController`: 카메라 흔들림

### UI
- `UIManager`: UI 총괄
- `PlayerHUD`: 플레이어 HP 등 표시
- `EnemyHUD`: 적 HP 표시
- `DebugPanel`: 상태/수치 디버그

### Managers
- `AudioManager`: BGM/SFX 재생
- `PoolManager`: 반복 생성 오브젝트 풀링
- `CombatManager`: 전투 씬 이벤트/웨이브 흐름 보조

## 9. 상태 구조
### Player State
- `Idle`
- `Move`
- `Attack`
- `Dodge`
- `Guard`
- `Hit`
- `Dead`

### Enemy State
- `Idle`
- `Chase`
- `Attack`
- `Stagger`
- `Dead`

## 10. 개발 순서
1. 입력
2. 이동
3. 카메라
4. 공격
5. 적 AI
6. 회피/가드
7. 타격감
8. UI
9. 미니보스 테스트

## 11. 검증 체크리스트
- 공격 판정이 납득되는가
- 회피가 신뢰 가능한가
- 가드가 의미 있는가
- 적 2마리 이상일 때도 전투가 성립하는가
- 카메라가 벽 근처에서 불편하지 않은가
- 좁은 공간에서도 플레이어와 적이 보이는가
- 피격음과 히트스톱이 과하지 않은가

