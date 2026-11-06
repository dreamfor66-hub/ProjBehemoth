# Monk — applied color correction, 2026-11-01

Installed all eight production PNGs in `Installed.json`: Idle, Ready, Attack, Guard, WorldPortrait, Card, Selection and HUD. The other characters, native Sprite assets, `.meta` files, gameplay/presentation data, code and Unity sessions were not modified by this agent.

## Original authority and current consumers

`Inventory.json` records the current originals, backup paths, canvas sizes, alpha bounds and PNG/meta hashes. The current GlobalPlayerOutgameAssets consumer listing was checked against the real CharacterData, Hero-Monk animation data, HeroFaces and OutGameScene references. Every target has a live serialized consumer recorded in `CurrentConsumerBindings.json`; the Card is referenced by `OutGameScene.unity` at line 5017. All PNG/meta originals are preserved under `Before/`.

The original eight images were actually inspected before production. Material/exposure inputs include a labeled comparison of the root-verified new B1/B2/B3 GameViews and the actual user DD screenshots 01/03, attached to every independent imagegen call. The original EV Ganin examples 01/03/07 were also opened for broad shape/ink comparison. Generated versions did not become a replacement identity/style authority.

## Color and retained drawing

The previous large pale peach skin, white-beige wraps and light olive cloth stood out strongly against the new room values. The corrections lower those existing colors to subdued warm tan, grey-beige wraps, deep olive, dull ochre blindfold, dark oxblood sash and dark wood beads. The figure remains readable in the three room palettes and retains warm human skin rather than grey/black skin.

All four distinct rear martial poses preserve their original hand direction, wrist/forearm overlap, shoulder/torso turn, blindfold tails, bead bracelet and costume. Idle retains two open palms; Ready retains the left open palm and right pulled-back fist; Attack retains the extended right punch and pulled-in wrapped left fist; Guard retains both fists before the head. No staff, weapon, new finger, extra silhouette tooth, new facet/ink stroke, cloth wrinkle, grain or distress was introduced to create darkness.

Portrait/Card preserve the original blindfold, bald head shape, jaw/nose/mouth expression and hand gesture. The Selection remains the original seated wrap-adjusting scene in an intact wooden room, with the same bench, window grid, projected bands of sunset light, fingers and loose wrap strip. Its existing local window light stays warm while unlit skin, cloth and wood are darker. It was not moved into a dungeon or redesigned.

## Mechanical preparation and review

Built-in imagegen edited seven independent paintings; no CLI/API fallback was used. `Generation-01.json` preserves the exact prompts and references. `Selected.json` and per-role selection records identify each generated source. Python performed uniform fit/padding, comparisons, hash checks and the author-specified HUD crop only; it did not recolor, paint, blur or manufacture transparency.

The five front/selection/HUD comparisons and all rear comparisons in `Review/Monk-*-Compare.jpg` were directly opened. `Monk-B1/B2/B3-Pose-Contact.jpg` compares all four original/corrected poses against the new room backgrounds. These are labeled SOURCE COMPOSITION, NOT GameView; they check palette relationships but do not substitute for runtime. No extra jaggedness, little texture or clutter was accepted. Existing broad material-plane shapes and outline density remain the basis.

The original 2896x1304 rear canvases, 640x640 Portrait, 600x600 Card, 1672x941 Selection and 370x370 HUD canvases remain unchanged. All eight original `.meta` hashes are unchanged. Four rear alpha-bound alignment drifts are at most 0.00242 of the canvas dimensions. Geometry diagnostics supplement the direct hand/occlusion review and are not an anatomy proof.

HUD is the exact RGBA crop `(95,10)-(465,380)` from the corrected WorldPortrait; equality was verified. It was never independently regenerated. `Installation-Verification.json` confirms all eight actual production PNG hashes differ from their originals and equal the selected prepared versions. Broad nonblack median linear-sRGB Y decreased (e.g. Idle 0.1382→0.0516, Portrait 0.2479→0.0789); these diagnostics describe the applied change, not universal DD thresholds.

## Runtime scope

Unity import, actual pose framing/transitions, HUD/selection display and scene verification are root's serialized runtime scope and remain pending for these new eight PNGs. No Editor, import hook, computer-use session or gameplay test was launched by this agent. The overall art task must not be reported complete from this scoped installation alone.
