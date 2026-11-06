# Skill aim and release — 2026-11-04

Implemented for equipped skills and spells: right-button hold previews the authored area or recipient; release confirms one cast. Cursor movement changes the origin, while shape, dimensions and angle stay fixed. Ordinary left-button attacks, charge and guard retain their existing controls. ESC, UI/outside release and invalid targets cancel without payment.

SpellData owns the editable targeting mode, fixed shape/direction, dimensions and eligible actor factions. The indicator and hit resolver share area geometry. Full-arena paths derive their endpoints from the combat rectangle. Runtime behavior does not branch on a skill name or ID; existing assets were migrated once and retain subsequent designer edits.

Coordinate offense resolves enemies only; coordinate support resolves allies only. Actor targeting uses configured self/companion/enemy flags. Actor selection follows imported sprite contours and the existing constant painting-framing transform; no character-specific hotspots are authored. Enchantments attach to the chosen recipient and use its outgoing-hit event, including an enchanted enemy attacking the player. The existing ten-second enchant duration and cooldown remain unchanged.

## Verification

Runtime.txt revision 10 records **50 passed checks, COMPLETE failures=0** in the existing Unity Editor. Tests use practice clones and production input Begin/Move/End across live frames, along with the actual combat/effect/HUD paths. Coverage includes hold/move/release, cancellation and resource rejection, authored repeated hits, paused/resumed falling-area hits, persistent pulses, circle spell echo, self/companion/enemy enchant and cleanse, strict area teams, support width boundaries, normal attack/charge/guard and three sustained overlapping-contact lift/repress cycles. No extra Unity instance or broad DPS/balance suite was run.

TextAudit.json passed for all 20 skill descriptions and Korean key/table/CSV bindings. SceneAudit.json confirms one enabled saved aim indicator with bound input/combat references and raycast blocking disabled. EditorStatus.txt confirms revision 10, Play mode stopped, MainGameScene open.

Screenshots 01–06 were opened at their actual 1920×1080 capture size. Vertical, circular and column boundaries, actor outlines and the resulting HUD were reviewed. The column preview now draws only its outer caps, avoiding misleading internal rings. Actual DD references 07-OldRoad.png and 06-CourtyardEntry.png were also opened for the palette/contrast comparison. This review covers functional overlays; it does not certify the entire installed artwork as DD-aligned. No character or background paintings were generated or edited in this task.

Earlier failures and corrections remain in Runtime-Initial.txt and the other archived Runtime-* logs. They include actual painted-body selection fixes, support width/chain and companion timer corrections, plus verification-fixture fixes for UI cancellation, uniquely named temporary buffs and moving target points. The latest complete matrix supersedes those runs.

## Limits

The resumed session's native desktop-control connection was unavailable. Physical mouse operation and subjective feel remain unverified. Real-device touch is also pending; overlapping-contact tests exercised the production handlers by injection, not a touchscreen. No new balance or cross-class DPS conclusion is claimed.
