# v7 Idle installation

User requested applying the latest revised Warrior. Installed v7 to the existing production Idle PNG, preserving the original meta/GUID, 2896x1304 canvas, importer geometry and animation binding. Original current production PNG/meta backed up in this folder. Installed.json records exact before/source/installed/meta hashes and the uniform resampling/padding transform. No repainting, horizontal squeezing or weapon/body redesign occurred during installation.

Source uniformly scaled to the previous visible top/bottom range (y286–1280); rear helmet/torso center aligned to the original center, rather than centering on the sword-inclusive bounding rectangle. Gameplay data, transform values and animation timing unchanged. Five other Warrior pose hashes still match the pre-task snapshots (UnaffectedPoses.json).

## Live verification performed

Used the existing Unity 6000.0.59f2 Editor, already in Play mode in MainGameScene. Preserved the active run (HP104/104, gold126, B1 fountain room); did not restart, run a probe suite or spawn another Editor. Refreshed assets with Unity Ctrl+R. Observed the actual player rear change from original pointed helmet/olive rags to v7 rounded rear helm/violet tabard while room/HUD/run state remained in place.

Viewed actual game-size framing: head at former height, sword/shield silhouette visible, intended lower-body screen crop preserved, torso not squeezed and no white image or rectangular background. Body has same visual drawing as requested v7, with broad curved plate masses and subdued purple/iron/brown. Compared the visible result to actual supplied DD reference, without declaring a new user style approval or changing the approved trial art during installation.

Actual runtime screenshot: Unity-Actual-Idle.jpg, plus Game-Actual-Idle.png cropped directly from that capture without repainting. This is actual Unity Play mode, not an art/background composite.

Scope is the base Idle painting, used by exploration and the shared combat Idle binding. Live exploration display was verified. No separate combat encounter or attack/guard interaction test was run: those pose paintings were not changed. Ready/Attack/Guard and both directional poses still show the previous costume, and HUD/selection portraits are unchanged. This application is a visual trial of the supplied base painting, not a completed six-pose costume rollout. Existing Play mode/run left active as found.
