# Warrior Idle — hand and shield follow the actual supported orientation

> CORRECTION 2026-11-06: Pose evidence is INCOMPLETE. The supplied references establish DD style and isolated grip/occlusion structure, not this exact rear Idle. The preceding internal naturalness/geometry conclusion was insufficiently supported. Keep runtime assignment/return PASS separate from art acceptance. The installed image remains a candidate; no further artwork was generated during the evidence audit. See ../WarriorIdlePoseEvidence-2026-11-06/Audit.md for inspected additional references and why none establishes the same pose.

User correction: the arm is approximately natural; the hand and shield remain posed to exhibit themselves to the rear camera. Keep the alert arm/torso balance. Stop trying to display all fingers, the whole transverse grip and the whole inner plate. Do not revert to the rejected limp arm.

The current two production Idle PNGs/metas are backed up under Before/. No other combat poses, portraits, designer tuning, shader or procedural actor motion are modified.

Built-in imagegen edit. Prompt.txt records the complete main prompt with the entire preceding Idle as target, actual DD Crusader 03 as style authority, and two physical references ONLY for supporting grip structure/occlusion. The target is not itself approved hand/shield evidence. Search queries: knight holding shield rear view left arm shield grip; shield enarmes holding side view forearm reenactment; heater shield back view enarmes arm hand; kite shield enarmes arm grip demonstration.

References directly opened and supplied:

- Actual user DD Crusader: Assets/Art/References/DarkestDungeonVisual/WarriorKnight/03-User-Knight.webp. Selective contours, connected black and quiet large material planes; no reference camera copied.
- Physical rear model: https://www.happyhentoys.com/papo-39956-griffin-knight.html — downloaded exact rear photo in References/Shield-Back-Physical.jpg. Grip/fingers do not all need to be exposed to a rear viewer. Toy design/style/arm pose are not production authority.
- Physical held shield: https://medievalua.com/products/heater-set-3-shield-sword — exact photo in References/Real-Shield-Grip.jpg. Hand wraps around the grip, thumb opposes fingers, forearm shares the load through strap. Its demonstration camera and fully exhibited plate are specifically NOT copied.

Candidate 1 correctly turned the wrist/grip/shield together, but added a silver left forearm cuff absent from the equipment. It was NOT installed. Prompt-EquipmentCorrection.txt records the second built-in edit restoring the established brown leather forearm wrap, retaining the corrected geometry. Generated-Idle.png is the final original generated output; install.py performs only uniform resampling and transparent framing, no painted corrections.

Full-image review after correction: the alert left upper-arm spread/elbow bend remains, forearm extends forward in depth, wrist aligns to an oblique glove back/edge, fingers and short grip are partly occluded rather than a four-finger row facing camera. The shield's inner face is foreshortened consistently with its rim and grip, retains full protective height in depth and plain metal kite identity. It is not a front-facing exhibit and not a full Guard. The original brown left bracer remains. Helmet remains rear-facing; slim torso, neckcloth, slate-blue/ivory colors and right sword-arm identity retained. DD drawing/design/value/geometry review uses the entire character and actual Crusader, not just the hand. No extra hatching, dirt or fragment lines introduced. This records internal review, not user approval.

Runtime evidence: Runtime/Runtime.txt and camera-frame PNGs. Default game framing hides the lower arm; Idle-Unoccluded-ReviewOnly temporarily translates the same imported painting at unchanged pixel scale, restores original position before production Guard/Ready checks, and saves no scene changes. Camera-frame images exclude overlay text. Other pose/portrait hashes and both Idle importer metas are checked. No balance/DPS or unrelated regressions run.
