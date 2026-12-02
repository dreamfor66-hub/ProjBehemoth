# HitFx 강조 연출 런타임 검증

기존 Unity Editor의 실제 전투 경로와 런타임 복제 데이터를 사용했습니다. 캡처 이미지는 별도 시각 검토가 필요합니다.

| 결과 | 검증 | 확대 | 회전 | 전투 속도 |
|---|---|---:|---:|---:|
| PASS | tank and configurable FX are runtime clones | 1.000 | 0.00 | 1.00 |
| PASS | painted camera layers configured without HUD root | 1.000 | 0.00 | 1.00 |
| PASS | player ordinary and charged attacks select authored Weak/Strong HitFx | 1.000 | 0.00 | 1.00 |
| PASS | ordinary real player hit damages without emphasis | 1.000 | 0.00 | 1.00 |
| PASS | charged real player hit zooms, rolls and slows | 1.160 | -0.85 | 0.08 |
| PASS | HUD remains fixed during camera emphasis | 1.160 | -0.85 | 0.08 |
| PASS | authored player Attack painting holds through hit slow | 1.160 | -1.41 | 0.08 |
| PASS | recovery and pose clocks advance with combat slow | 1.160 | -1.41 | 0.08 |
| PASS | global Time.timeScale stays unchanged | 1.160 | -1.41 | 0.08 |
| PASS | emphasis and slow automatically return to baseline | 1.000 | 0.00 | 1.00 |
| PASS | real normal monster attack selects MonsterStrike emphasis | 1.120 | 1.18 | 0.10 |
| PASS | authored monster Attack painting holds through hit slow | 1.115 | 1.92 | 1.00 |
| PASS | real monster charged attack selects MonsterHeavy emphasis | 1.200 | 1.11 | 0.06 |
| PASS | per HitFx enabled=false suppresses the entire emphasis | 1.000 | 0.00 | 1.00 |
| PASS | slow works independently with zoom and roll disabled | 1.000 | 0.00 | 0.08 |
| PASS | zoom works independently with roll and slow disabled | 1.160 | 0.00 | 1.00 |
| PASS | roll works independently with zoom and slow disabled | 1.000 | -0.83 | 1.00 |
| PASS | camera inverse and real screen coordinate round trip: (0.00, 0.00) | 1.160 | -0.87 | 0.08 |
| PASS | camera inverse and real screen coordinate round trip: (0.00, -47.17) | 1.160 | -0.87 | 0.08 |
| PASS | camera inverse and real screen coordinate round trip: (0.00, -370.00) | 1.160 | -0.87 | 0.08 |
| PASS | player painting bounds and selection remain reachable through the transformed camera | 1.160 | -0.87 | 0.08 |
| PASS | fixed companion-style painting uses canonical selection without camera motion | 1.160 | -0.87 | 0.08 |
| PASS | camera rebasing preserves multiframe swipe distance and timing history | 1.160 | -0.87 | 0.08 |
| PASS | gameplay pause holds emphasis and simulation without consuming the beat | 1.160 | -0.87 | 0.08 |
| PASS | unpause completes and restores the beat | 1.000 | 0.00 | 1.00 |
| PASS | fixed physical screen contact during zoom creates no synthetic swipe or guard | 1.200 | 1.45 | 0.06 |
| PASS | downward guard press enters guard before overlapping contacts | 1.000 | 0.00 | 1.00 |
| PASS | overlap cycle 0: second contact preserves held guard | 1.176 | 0.92 | 0.06 |
| PASS | overlap cycle 0: guard lift releases while second finger remains | 1.200 | 1.05 | 0.06 |
| PASS | overlap cycle 0: guard repress works without clearing other finger | 1.200 | 1.06 | 0.06 |
| PASS | overlap cycle 0: other finger lift preserves guard | 1.200 | 1.11 | 0.06 |
| PASS | overlap cycle 1: second contact preserves held guard | 1.200 | 1.17 | 0.06 |
| PASS | overlap cycle 1: guard lift releases while second finger remains | 1.200 | 1.26 | 0.06 |
| PASS | overlap cycle 1: guard repress works without clearing other finger | 1.200 | 1.35 | 0.06 |
| PASS | overlap cycle 1: other finger lift preserves guard | 1.200 | 1.48 | 0.06 |
| PASS | overlap cycle 2: second contact preserves held guard | 1.200 | 1.61 | 0.06 |
| PASS | overlap cycle 2: guard lift releases while second finger remains | 1.200 | 1.77 | 0.06 |
| PASS | overlap cycle 2: guard repress works without clearing other finger | 1.200 | 1.93 | 0.06 |
| PASS | overlap cycle 2: other finger lift preserves guard | 1.200 | 2.08 | 0.06 |
| PASS | last guard contact release leaves no stuck guard | 1.200 | 2.23 | 0.06 |
| PASS | overlapping hits choose strongest beat without cumulative zoom or multiplied slow | 1.200 | 1.15 | 0.06 |
| PASS | explicit reset restores camera and simulation immediately | 1.000 | 0.00 | 1.00 |
| PASS | outgoing charge absorbed by monster guard still uses its authored HitFx emphasis | 1.160 | -0.83 | 0.08 |
| PASS | weak-point-only charge impact still uses its authored HitFx emphasis | 1.160 | -0.91 | 0.08 |
| PASS | controller disable cancels emphasis | 1.000 | 0.00 | 1.00 |
| PASS | final real charged hit enters victory while retaining impact | 1.000 | 0.00 | 0.08 |
| PASS | final-kill presentation completes and restores camera/slow | 1.000 | 0.00 | 1.00 |
| PASS | encounter reset leaves normal camera and simulation | 1.000 | 0.00 | 1.00 |
| PASS | all cases preserve global time scale | 1.000 | 0.00 | 1.00 |
| PASS | production asset unchanged: HitFxTable | 1.000 | 0.00 | 1.00 |
| PASS | production asset unchanged: Data_Character_워리어 | 1.000 | 0.00 | 1.00 |
