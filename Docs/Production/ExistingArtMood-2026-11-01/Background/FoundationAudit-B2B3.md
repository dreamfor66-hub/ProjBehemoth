# Background foundation audit — 2026-11-01

Scope: independent read-only critique after the user stopped character/monster/object production. No production PNG, metadata, gameplay data or Unity state changed by this audit. Existing monster drafts remain drafts.

## Evidence actually opened

- User DD originals: `03-ColdRuinsCombat.png`, `01-DarkDungeonCombat.jpg`, `06-CourtyardEntry.png`.
- Approved project camera/palette: `ProjectContext/B1-01-Original.png`.
- Current actual base PNGs: B1 `Restoration01/B1-Walls.png`, B2/B3 `Backdrops/B2-Walls.png`, `B3-Walls.png`.
- Door composites: `Review/Source-B1-Base-Doors.jpg`, B2/B3 Base, B2/B3 Oath. These are source-layout composites, not current GameView; the later mounting-rectangle correction is not represented in these saved images.
- Selective actual themed PNGs: B2 Camp, B3 boss interior, B1 blood-root room, B2 archive, B1 training room.

## Decision

The rebuild improves mass and lighting substantially, but it does **not yet establish the requested DD atmosphere strongly enough to become the authority for repainting all actors and props**. Its strongest quality is heavy architecture; its weakest is a repeated, evenly arranged stage-like hall, with worn brush marks used too uniformly as an atmosphere substitute. Additional darkness, edge teeth or surface scratches would not solve that weakness.

### 1. Preserve the structural gains; do not restart camera design

The three bases now share a believable floor height and similar near/far scale. Large outer piers, black ceiling recesses and dark side bays make them feel heavier than the earlier clean yellow variants. B2 cold stone and B3 muted red trim retain an act identity without turning every material gold. These are useful foundations. Keep floor seams, vanishing point, wall/floor junctions and doorway mounting locations fixed. My source inspection is not a claim that all runtime doorway placements pass; the available door composites precede retargeting.

### 2. Main failure: illumination and repetition still describe a showroom

In all three base composites, paired torches make two similarly bright upright pillars, a tidy central floor lane and a clearly articulated symmetrical far wall/arch. Almost every important architectural part remains equally explainable. The black is mainly between the parts and in the foreground; it does not sufficiently interrupt their regular rhythm. This reads as an empty decorated encounter stage more than a place that the light struggles to reveal.

DD03 is quite bright, yet its recessed window voids, ruined irregular wall rhythm and broken silhouettes describe danger and abandonment. DD01 and DD06 let substantial architecture disappear, so the readable fragment feels surrounded by uncertainty. Their mood does not come from simply making the complete scene low exposure.

**Next direction:** one B2-base pilot with the same geometry and palette, but a clear uneven light reach: keep the two visible flames if required, let one wall/upper bay recede into a contiguous shadow group, and concentrate legibility around a limited reachable floor region. Keep actual exit silhouettes discoverable when composited. Do not lower the entire image or place a uniform vignette over it.

### 3. Main failure: distress is distributed too uniformly

B2 base has similar mottled mid-tone strokes over most lit column faces and floor slabs. B2/B3 Oath, B3 boss and B1 training repeat black ragged patches around many block/cap/base edges. Some are good broad shadows; together they establish a repeated brush-pattern texture. The B3 Oath foreground especially gains short black brush-like marks without a clear physical source. This is different from a few selected seams, heavy broken forms and material-specific wear.

**Next direction:** make most large lit stone faces quieter; retain one or two broad damp/soot/erosion events where their cause is visible. Use deep attachment/contact shadows for architectural weight. Preserve the drawing quality and source resolution. Do not replace this with finer grain, more cracks, downsampling or uniform black chips.

### 4. Purposeful local light succeeds better than added ornament

B2 Camp is the best inspected example: the small warm fire visibly explains the warm left floor/bedroll/near column, while the cold far room remains cold. It feels inhabited briefly and offers a readable pocket of relief. B1 training also communicates a former use through racks and a quiet hanging cloth. These changes are contextual, rather than arbitrary color changes.

B3 boss has a clear crown focal symbol, but near-symmetrical banners/throne/lighting still read as arranged decoration. B1 blood-root room provides a specific intrusion, yet repeats smooth red roots around the same clean central hall. Neither should be accepted merely because it has a themed symbol. Once the base lighting succeeds, carry its shadow hierarchy into these rooms and let the environmental cause affect one or two substantial areas; avoid increasing prop count or distributing small damage everywhere.

## Proposed next review gate

Build and review **one B2 base pilot first**, with current actual player silhouette and all three current door overlays at full gameplay scale. Compare the approved B1 source, current B2 and pilot side by side with DD03/01. Required questions: (a) does the unlit architecture feel larger than the visible region, (b) do real exits and ground contact stay readable, (c) do stone planes stay quiet, (d) is blue light local rather than a material-wide color wash? Then carry the agreed lighting/material treatment into B1/B3 while retaining their identities. No actor, object or UI repaint should establish the background standard before this gate.

This audit judges the actual current sources and saved compositions and identifies present failures. Final composed GameView evidence remains required; that limitation does not turn the present failures into a pass.
