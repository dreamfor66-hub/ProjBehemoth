# 기존 몬스터 DD 분위기 전수 교정

## 범위와 기준

GameContent의 실제 stages/events/support 참조, ExplorationSettings의 위장 행상 반응, MainGameScene의 철니 미믹 참조를 추적했다. **45 MonsterData, 240 역할 연결, 중복 제외235 PNG**다. `Inventory.json`에 MonsterData → animation → 모든 활성 pose/portrait PNG와 native Sprite wrapper의 경로를 기록했다. 범위에는 3종 훈련 인형과 사건 전투종도 포함하며, 별도 Trial 전용 GameContent나 폐기 그림을 현재로 오인하지 않는다. 실제 직렬 참조의 대조 안전망은 root의 `ExistingArtIndex.json`이다.

DD 기준7장(01–07), B1 승인 원본, AngularMonster 원본01/07, 실제 B1 combat GameView, 현재 교정된 B1 벽 PNG를 직접 열었다. DD 원본은 분위기/먹면/빛 위계이고 Angular 원본은 형태·선의 압축 참고다. 타 게임 자료는 바인딩하지 않는다. 실제 전체235개의 현재 역할 그림은 `Before-AllPoses-1`부터 `10.jpg`까지 모두 직접 열어 검토했다. 개별 교정 대상은 별도 실제 PNG로 다시 열고 imagegen 입력으로 붙였다.

기준은 어두운 노출이나 갈색 막이 아니다. 실루엣 안의 큰 검정, 재료별 제한된 빛, 무게와 차갑거나 지친 응시, 낡은 비대칭 면이 필요하다. 잡티·균열을 표면 전체에 뿌리는 것도 실패다. 기존에 충분한 그림은 구체적인 근거와 함께 유지하되, 수정본과 함께 실제 방의 전체 화면에서 재판정한다.

## 생산과 보존

내장 imagegen만 실제 그림 편집에 사용한다. 각 고유 자세는 자기 원본 포즈를 입력으로 별도 생성한다. `Selected.json`은 선정 생성본, `*Prompts.json`은 각 요청, `Ready/`는 기존 원본 캔버스로 균등 fit한 결과다. `stage_selected.py`는 기계적인 균등 캔버스 배치/Portrait crop만 수행하고 색·먹선·노출을 처리하지 않는다. `Installation.json`, `MonsterAssetFiles.json`과 `PreservedGeometry.json`은 설치·보존 결과다.

`Before/`에 실제235 PNG와 metadata, native wrappers, MonsterData, animation 등 총1014개 원본 파일을 보존했다. `FullBeforeManifest.json`에 해시가 있다. 각 Sprite의 GUID·native rect/pivot/PPU·mesh·physics/weakpoint 및 animation 데이터는 변경하지 않는다. 새 PNG는 기존 texture reference를 통해 전달된다. 신규 PNG 내용은 바뀌되 종별 표시 크기나 약점 좌표를 변경해서 그림을 보상하지 않는다.

현재 source-identical 재사용도 정확히 유지한다. 일각수·대붕 등의 dead=idle 동일 Sprite 연결은 바꾸지 않는다. 스핑크스는 독립 Idle/Dead PNG가 원본 RGBA까지 완전히 같았으므로, 그 동일한 기존 외형 재사용을 새 원화에도 동기화한다. 세 난도의 훈련 인형은 각 같은 역할의 원본 RGBA가 서로 완전히 같아 동기화할 수 있지만, 서로 다른 Ready/Attack/Dead를 같은 그림으로 대체하지 않는다. 후속 사망 포즈 재설계는 이번 mood 교정에 넣지 않는다.

## 반려와 진행 중 사항

- 첫 거미는 마모 잔선/균열이 너무 많아 V2에서 줄였다. 큰 관절/얼굴 검정은 유지했다.
- 첫 쌍두 문지기는 피부를 돌 균열처럼 만들어 반려했다. V2는 살아 있는 두꺼운 회올리브 피부와 넓은 그늘로 교정했다.
- 스핑크스 Portrait가 너무 멀어 보여 crop을 좁혔고, 쌍두 Portrait는 왼쪽 얼굴이 잘려 두 얼굴이 남도록 crop을 고쳤다.
- 수정 등딱지의 두 요청은 imagegen output moderation 오류로 결과가 없었다. 일반적인 게임 생물 원화 표현으로 다시 처리 중이며 실패를 설치로 기록하지 않는다.

10종은 root를 통해 다른 아트 담당에게 분담한다. `Delegate-B2B3.json`의 정확한 대상/경로/실패 사유를 기준으로 하며 본 담당이 중복 수정하지 않는다. 나머지는 이 담당이 계속 생산한다. 모든 신규 원화는 전체 화면 합성/실제 Unity 검수가 끝나기 전 **최종 미검수**다. Unity 실행·컴파일·hook는 root만 진행한다. 원화 비교판을 실제 플레이 화면 통과나 5회 플레이 경험 평가로 대신하지 않는다.
