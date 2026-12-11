# Idle RPG 과제 적용 기록

프로젝트는 Unity 6.3 LTS (6000.3.26f1)이며 빌드 씬은 `Assets/Scenes/Idle RPG.unity`다.

| 과제 | 적용 위치 | 구현 내용 |
| --- | --- | --- |
| Unity 오브젝트 풀 | `EnemyViewSpawner`, `DamagePopupText`, `AutoDestroyEffect` | 데미지 텍스트와 치명타 파티클을 각각 `ObjectPool<T>`로 관리한다. 두 풀에 생성·획득·반납·폐기 콜백을 연결했다. 텍스트는 타이머, 문구, 색, 스케일을 초기화하고 연출 종료 시 반납한다. 파티클은 이전 입자와 재생 상태를 지우고 다시 재생하며, 모든 입자가 사라진 후 프리팹의 지연 시간만큼 기다렸다가 반납한다. 일반 전투 중에는 두 오브젝트를 비활성화해 재사용한다. 풀에 보관된 오브젝트는 스포너 폐기 시 정리된다. |
| Input System | `DebugCheat`, `TestSaveReset`, `Idle RPG.unity` | 기존 Space 테스트 단축키를 각각 명명된 버튼 `InputAction`으로 처리한다. 컴포넌트 활성화와 비활성화에 맞춰 액션을 켜고 끈다. 프로젝트의 **Input System Package (New)** 설정과 씬의 `InputSystemUIInputModule`을 사용한다. |
| 옵저버 패턴 | `BattleManager.PlayerDamaged`, `PlayerDamageVignette`, `PlayerHitFeedback` | 전투가 실제 차감한 HP를 이벤트로 발행한다. 카메라 후처리와 플레이어 피격 피드백은 해당 이벤트를 구독한다. 피격 피드백의 이전 HP 비교 로직을 제거해 회복 직후에도 실제 피해량을 전달한다. |
| 게임 수학 | `DamagePopupText` | 정규화 시간 `t`에 이차 ease-out `1 - (1 - t)²`을 적용한 뒤 `Vector3.Lerp`로 위치를 보간한다. 숫자가 처음에 빠르게 떠오르고 끝으로 갈수록 느려진다. `SmoothStep`으로 초반 스케일과 후반 투명도를 보간한다. |
| 그래픽스 | `PlayerDamageVignette`, `Idle RPG.unity`의 Main Camera | 카메라에 후처리를 켜고 피격 시 URP Global Volume의 붉은 Vignette를 0.28초 동안 표시한다. Volume 가중치를 0으로 복귀시켜 평상시에는 화면 효과가 해제된다. |

## Unity Play Mode 확인 항목

- START와 CONTINUE, 탭, 장비 뽑기, 인벤토리 스크롤을 조작한다. 테스트 컴포넌트는 별도 테스트 씬에서 하나씩 활성화해 Space로 동작을 확인한다. `TestSaveReset`은 테스트용 세이브를 사용한다.
- 전투를 이어가며 Hierarchy에서 데미지 팝업과 치명타 파티클이 활성화와 비활성화를 반복하는지 확인한다. 치명타 직후 일반 데미지 팝업에 노란색, 확대 상태, 이전 글자가 남는지도 확인한다.
- 적의 공격으로 HP가 줄 때 카메라 가장자리가 붉어졌다가 정상으로 돌아오는지 확인한다. 회복 후 피격 시 피해량 기록도 확인한다.

변경 파일과 씬 연결을 정적으로 확인했다. Unity Play Mode와 빌드 결과는 이 환경에서 검증하지 못했다. 프로젝트가 참조하는 외부 에셋은 기존과 동일하게 `Assets/Imported` 경로에 필요하다.
