# Existing background / doorway mood correction

41 active PNGs were directly inspected and repainted with the built-in image tool: 30 full rooms, 9 door overlays, 2 wall marks. All41 production canvases, meta files and GUIDs match their before snapshots; original41PNG+41meta backups are exact. No gameplay data, native Sprite wrappers, Unity refresh or Play action was performed by this agent.

## Source-stage visual decision

The new canonical B1 is Ready/B1-Base-v2.png. V1 was rejected for indiscriminate grunge. B2 follows cold slate/cyan light; B3 follows muted charcoal/oxblood and local amber. Internal pillar undersides, vaults and foreground recesses now use connected black masses. Stone is deliberately worn on a few broad planes rather than evenly illuminated factory blocks. Whole-room light grouping was repainted, not filtered. Actual DD reference originals01–07 were opened; every generation job includes target and relevant actual DD references, except the final geometry-preserving B1Forward-v5 edit inherits the already referencedv2 target.

## Geometry and composed checks

Review/Source-B{1,2,3}-{Base,Oath}-Doors.jpg are six source-only approximate composites, not Unity captures. They apply actual current authored canvas transforms and color multipliers to the installed PNGs. All six were directly opened. Broad material values and ink density align better than before; B1Forwardv2 silver-face was superseded byv5; oversizedv1/v3/v4 were rejected. The other rejected door results include B2Forwardv1 incorrect1602x981 canvas and B2Leftv1 enlarged threshold. No nonuniform transform was used to rescue them.

DoorGeometryReview.json records before/after alpha extents and stable-row black-aperture runs. DoorTransforms-BeforeRefresh.json records the values present at the last source-composition read; note Editor automatic preparation may already have refreshed them. Alpha extents are NOT a universal proof of aperture geometry because deliberate non-door backing removal changes them. Minor hand-drawn edge differences remain (typically a few source pixels); full runtime sockets/interaction contours remain to be verified.

**Required pending correction:** B2Left and B3Left originals had a copied column strip reaching sourcey0. The new true doorway starts aroundy94/y108; its actual original black jamb and threshold remain near their old source positions. ExplorationArtPreparation currently refits all alpha bounds to openingPlacement. It has already automatically changed B2Left scaleY0.85826117→0.98050225 on import, raising the actual door in the source composite. This is a derived-placement issue, not permission to stretch the new source. Root has been notified to preserve actual mounting geometry across removal of non-door backing. Until that is resolved and actual composed screens are checked, those runtime views are pending.

Original baseline transforms supplied to root: B2Left scale(.7557061,.85826117), offset(.04299438,.14173885); B3Left scale(.43790472,.73648083), offset(.11930953,.26351917). No production code/data was edited here.

## Palette evidence / limitations

Review/SourceSamples.json contains30 coordinate/RGB/linear-sRGBY samples across base/oath in3acts. These are approximate source composition values; source scalar tint is only a diagnostic and does not reproduce Unity color management exactly. Door faces and torch-facing pillars differ in light orientation; no universal RGB pass threshold is claimed. Full display with player/placed props and runtime recalculated exposure is still pending root, as required by the art guide. Isolated PNG review is source-stage approval only.

## Mechanical framing

Exact source canvas was used wherever available. A few generated outputs were one pixel narrower: append a single rightmost black column for opaque fullrooms, transparent column for transparent overlays, keeping every generated artwork pixel unchanged. B2Forward had one surplus fully transparent bottomrow cropped to original1672x940. No source was rescaled, palette-filtered, sharpened, blurred or painted programmatically. Per-job details and hashes are in Installed.json and GenerationJobs01–14.

## Per-asset disposition

| Production PNG | Selected edit | Decision |
|---|---|---|
| Assets/Art/World/Angular/Backdrops/B2-Forward.png | B2-Forward-v2 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B2-Left.png | B2-Left-v2 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B2-Right.png | B2-Right-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B2-Walls.png | B2-Base-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B3-Forward.png | B3-Forward-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B3-Left.png | B3-Left-v2 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B3-Right.png | B3-Right-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Backdrops/B3-Walls.png | B3-Base-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Restoration01/B1-Forward.png | B1-Forward-v5 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Restoration01/B1-Left.png | B1-Left-v2 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Restoration01/B1-Right.png | B1-Right-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/Restoration01/B1-Walls.png | B1-Base-v2 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B1_물자보관칸.png | B1-Supply-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B1_옛경비실.png | B1-Watch-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B1_폐성급료고.png | B1-Payroll-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B1_혈근번식실.png | B1-Root-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B2_물자보관칸.png | B2-Supply-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B2_서약실.png | B2-Oath-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B2_옛경비실.png | B2-Watch-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B2_폐성급료고.png | B2-Payroll-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B2_혈근번식실.png | B2-Root-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B3_물자보관칸.png | B3-Supply-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B3_서약실.png | B3-Oath-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B3_옛경비실.png | B3-Watch-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B3_폐성급료고.png | B3-Payroll-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_B3_혈근번식실.png | B3-Root-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_공용_서약실.png | B1-Oath-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_장식_경비천.png | Guard-Banner-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Angular/RoomThemes/T_UI_Room_장식_돌문장.png | Stone-Mark-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B1_Camp.png | B1-Camp-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B1기록더미내부.png | B1-Archive-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B1보스내부.png | B1-Boss-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B1운반틀내부.png | B1-Training-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B2_Camp.png | B2-Camp-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B2기록더미내부.png | B2-Archive-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B2보스내부.png | B2-Boss-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B2운반틀내부.png | B2-Training-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B3_Camp.png | B3-Camp-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B3기록더미내부.png | B3-Archive-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B3보스내부.png | B3-Boss-v1 | Corrected/installed; runtime composition pending. |
| Assets/Art/World/Exploration/T_UI_Room_B3운반틀내부.png | B3-Training-v1 | Corrected/installed; runtime composition pending. |
