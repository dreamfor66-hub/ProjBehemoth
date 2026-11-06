# Full Warrior rollout — latest user scope

- [x] Keep installed v7 Idle as character/equipment authority.
- [x] Create distinct authored Ready, Attack, Guard, ReadyLeftToRight and AttackLeftToRight paintings.
- [x] Preserve right-hand sword/left shield, opponent-facing rear helmet, slim torso and new purple/beige tabard; remove old olive mantle/scarf across every player-facing state.
- [x] Preserve right-to-left Attack hand/grip occlusion and separate left-to-right attack follow-through.
- [x] Update front portrait, independently editable HUD portrait, character button and composed camp selection illustration.
- [x] Update serialized prefab idle and outgame thumbnail previews to prevent old costume in editor/initial bindings.
- [x] Preserve GUIDs, original canvas sizes, pivots/PPU and all tuning/input timing.
- [x] Save pre-install snapshots and source/prompts/transforms/hashes.
- [x] Live Unity review of all six combat states; authored animator pose switching and directional sprite selection.
- [x] Live HUD, selection button and full selection illustration review; actual StartRun enters MainGameScene.
- [x] Final integrity check: all 12 PNG hashes, metadata hashes and original canvas sizes pass after Unity import.

Seven separate built-in image_gen calls created five authored combat poses, a front portrait and an opaque selection scene. Generation.json contains exact prompts and source paths. HUD/card images are independent crops of the new portrait; uniform scale/padding only was used for combat installation, not procedural pose animation or warped raster editing. Original pose images were composition references; actual supplied/web DD images were drawing/feeling/palette references on every generation.
