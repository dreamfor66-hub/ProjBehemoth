# World core 14 — installed source review

- 14 independent builtin edits installed into ordinary production PNGs: Goddess Front/Side, Fountain Front/Side/Rear and UsedFront/UsedSide/UsedRear, Chest Front/Side/Rear and UsedFront/UsedSide/UsedRear.
- Opened every `Review/Source-*.jpg` and `Review/Context-*.jpg`: original vs corrected source and all three actually installed act backgrounds with the final v8 illumination colors. These are approximate QA compositions, not claimed as exact Unity GameViews. Parent owns actual GameView acceptance.
- Goddess: original warm beige/olive stone changed to neutral charcoal stone. Carved face, bowl, pedestal and few large fold planes retained. Original semi-transparent yellow aura and ground backdrop removed by builtin editing; mechanical framing measures original physical alpha254 statue rather than inflated aura bounds. No scripted alpha erasure.
- Fountain: muted charcoal stone and local slate-blue water; no new basin, angel, spout or camera. Original chips/cracks remain but are not multiplied or sharpened. Existing surface variation is quieter. Dry states retain their original dry-basin markings, with no water stream. All support feet and original source canvas placement are retained through uniform fitting.
- Chest: wood remains dark muted brown, separate from dull neutral gunmetal. Cream/gold piping and original warm aura removed. Closed/open states remain independently authored original perspectives, lock/hinges/strap geometry retained. No new wood grain, dents or cracks.
- Root independently opened and approved three anchor sources before the remaining directions/states were produced. No further detail was added after anchor approval.
- All canvases and original `.meta` hashes preserved. `Installed.json` records exact source, crop/fit, before/after hashes, and per-image installation. Windows mapped texture locks were resolved using same-directory hidden staging plus atomic `os.replace`; Unity was not closed.

Production painting: built-in imagegen only. Python operations: RGBA crop/uniform resize/pad, mechanical comparison boards and installation. QA tint simulation never writes back to production textures.

Pending: parent serial Unity import/GameView check for physical grounding, same support alignment before/after use, legibility and exact material color under each act's final render pipeline.
