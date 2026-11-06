# Warrior neck cloth / shield correction — 2026-11-02

- [x] Re-read actual user DD Crusader 04 and actual vanilla Man-at-Arms image, current production poses, PlayerView and CombatSpriteAnimator.
- [x] Snapshot all 12 installed production PNG/meta pairs before edits.
- [ ] Restore coherent wrapped ochre neck cowl and short weighted upper-back drape across all six poses, portrait/HUD/button/selection and prefab previews.
- [ ] Rear shield: inward wooden surface, secured left forearm and grip, no exterior boss on inner side.
- [ ] Guard: shield faces enemy forward, bent elbow near torso, protects face/upper chest, not overhead side display.
- [ ] Preserve helmet, slim proportions, sword design/length, authored distinct poses, metadata and runtime data.
- [ ] Compare all art with actual DD, inspect shield plane/rim/straps and arm occlusion at installed scale.
- [ ] Install all poses/UI and run scoped existing Unity actors + outgame-start checks serially.

## Reference study and geometry

Queries: `darkestDungeon crusader bulwark faith guard man at arms defender shield`, `darkestDungeon 2 crusader scarf mantle back`, `darkestDungeon man at arms defender sprite shield`, `darkestDungeon "man at arms" "defend"`.

User actual Crusader image: Assets/Art/References/DarkestDungeonVisual/WarriorKnight/04-User-Knight.webp. Substantial warm ochre cloth wraps beneath helmet, layered broad chest folds and a continuous rear wrap. This is the authority for restored character distinction; prior NO scarf/cloak prompt was too broad and is superseded.

Actual vanilla DD Man-at-Arms painting: https://www.nicepng.com/ourpic/u2w7q8r5e6a9a9w7_darkest-dungeon-man-at-arms/ ; image https://www.nicepng.com/png/detail/182-1823440_darkest-dungeon-man-at-arms.png saved as References/DD1-ManAtArms-Vanilla.png. His braced shield, angled top rim and continuous outer shape establish weight and one rigid surface. Do not copy his larger shield design or mace. Earlier fetched DD1-ManAtArms.png is an alternate closed-helmet SKIN, not vanilla; excluded from generation/style authority. Fandom Crusader download hit Cloudflare, so use actual supplied 04 instead, not a guessed image.

Projection inference for this game (not a claim that DD uses the same rear camera): PlayerView displays a rear player facing the enemy ahead at screen center; CombatSpriteAnimator never flips paintings. Thus a shield braced toward that enemy presents its INNER face to the rear camera. Showing its external central boss to the camera across all six rear poses makes its facing reverse. Rims and inner panel must occupy the same projected plane. The left arm must thread real enarmes and close on an inner grip. At front portrait/selection camera, exterior boss remains legitimate. Right-to-left and left-to-right refer to sword swing, not a mirrored character or exchanged hands.

Guard failure in before PNG: left forearm extends vertically above shoulder and exposes torso while exterior boss faces rear viewer. Correct by keeping left elbow bent near ribs, forearm upward/forward, shield top near crown and lower point near upper ribs, angled across the left side in front of face/chest. Rear skull remains readable at right edge. Right sword keeps existing direction/design. This is a painted pose change, not a procedural rotation or timing change.
