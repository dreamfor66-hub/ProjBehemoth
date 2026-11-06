# HitData / Inspector / provenance

- [x] Odin Inspector TableList (no custom table renderer), bounded tables for Indicators, Hits, HitFx and related repeated data; undo/reorder/add/edit support without tall per-element cards.
- [x] Audit every production attack entry point and route actual attack resolution through one HitData-required Attack API.
- [x] Direct-recipient attacks require HitData and do not require an Indicator; area attacks resolve Indicator before using the same API.
- [x] Normal/charged/additional player hits, spells, monster hits/counters, equipment/companion/potion damage, explosions and buff damage use HitData.
- [x] Preserve damage, crit/stun/guard/timing/triggers and existing asset values; no new live healing/balance effects.
- [x] Explicit buff Owner versus RootActor; preserve causal root through application, child buffs, periodic damage and root lookup.
- [x] Root-attributed damage context supports future root-scoped mechanics without installing them.
- [x] Existing-editor scoped execution and Inspector review; record any remaining physical device limits.

Evidence: Runtime.txt revision 12 — 89 PASS, COMPLETE failures=0. DataAudit.json passed for 415 existing assets. Native Odin Inspector display, mouse cell editing and Undo were verified.

Pending: real-device touch feel and opt-in full balance/DPS regression.
