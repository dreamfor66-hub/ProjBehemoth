# Spell indicator data refactor

- [x] Circle/Line indicator list with StartPos, EndPos, Radius, Offset and HitId.
- [x] List order executes one hit per indicator; shared interval, frozen release origin, one resource payment.
- [x] Multiple different lines preview together and hit each line separately in order.
- [x] Indicator geometry is the only offensive area definition; preview and collision use the same resolved value.
- [x] HitId references unique HitData entries; invalid references/duplicates are visible and cannot spend resources.
- [x] Damage resides only in HitData; each hit selects a reusable HitFx type.
- [x] Shared editable None/Weak/Strong/Heavy HitFx table, no per-spell shake/flash fields.
- [x] HitApplyBuff applies only to struck/selected recipients; slow/burn/cleanse/enchant compose BuffData.
- [x] Remove chain targeting and old shape/pulse/damage/status/feedback fields and runtime branches.
- [x] Preserve existing asset GUIDs, costs, cooldowns, damage/count/interval, restrictions and actor targeting, except explicitly removed chain behavior.
- [x] Inspector validation and editable preview, saved five-line example, authoring notes.
- [x] Scoped existing-Editor live tests and actual screenshots. Physical mouse/touch feel explicitly distinguished.

Evidence: Runtime.txt revision 11, 71 passed checks, COMPLETE failures=0. MigrationAudit.json, TextAudit.json, SceneAudit.json and AssetValidation.txt passed.

Pending feel checks (not claimed by injected-contact coverage): physical mouse, real-device touch and physical Inspector editing. See Review.md.
