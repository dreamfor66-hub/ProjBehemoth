# Aim and release — 2026-11-04

- [x] All equipped skills/spells: hold to aim; release once to cast. No stroke speed/distance trigger.
- [x] Skill-authored shape, size and direction stay fixed; cursor changes only the origin.
- [x] 열참 uses a vertical full-height path; its preview and hit resolver share geometry.
- [x] Meteor column and circular bolt indicators show the actual area.
- [x] Actor-targeted enchantments support self, companions and allowed enemies; valid hovered actors have an outline.
- [x] Buffs apply to the selected recipient and benefit that recipient's outgoing attacks.
- [x] Coordinate offense/support strictly affect opponents/allies respectively.
- [x] Invalid target, cooldown, insufficient MP, cancellation and UI/outside-area release do not spend resources.
- [x] Original normal attack, charge, guard priority, selected skill and independent cooldowns are preserved. Ready/Attack painting direction stays latched to the same authored pair.
- [x] Editable skill data, serialized editor-visible indicator, Korean key/CSV workflow.
- [x] Scoped live runtime matrix and functional overlay review. No broad balance suite or extra Unity instance.

Evidence: Runtime.txt revision 10, 50 passed checks, COMPLETE failures=0; TextAudit.json and SceneAudit.json passed. Review.md describes the scope and limitations.

Pending verification, separate from injected-contact runtime coverage:

- [ ] Physical mouse operation and subjective input feel. Desktop control was unavailable in the resumed session.
- [ ] Real-device touch operation and feel. Sustained overlapping contacts were tested through the production contact handlers only.
