"""Static current-input audit. Does not judge art or mutate source/review/install data."""
from pathlib import Path
from datetime import datetime
import hashlib
import json
import re
import shutil

BASE = Path(__file__).resolve().parent
ROOT = BASE.parents[2]
TARGET = BASE / "ReferenceAudit.json"
HISTORY = BASE / "History/PrePoseCorrection-ReferenceAudit.json"


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest() if path.is_file() else None


def resolve(value):
    path = Path(value)
    if path.is_absolute():
        return path
    if value.replace("\\", "/").startswith(("Assets/", "Docs/")):
        return ROOT / path
    return BASE / path


if not HISTORY.exists():
    HISTORY.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(TARGET, HISTORY)
prior = read(HISTORY)
known = {}
for row in prior.get("species", []):
    for ref in row.get("ddCreatureInputs", []):
        path = resolve(ref.get("resolvedPath", ref["declaredInput"]))
        known[str(path).casefold()] = {
            "subject": ref.get("ddCreature"),
            "sourceUrls": ref.get("sourceUrls", []),
            "provenance": str(HISTORY),
        }
provenance = BASE / "References/B1-SubjectReferences.json"
for ref in read(provenance).get("sources", []):
    path = BASE / "References" / ref["name"]
    known.setdefault(str(path).casefold(), {
        "subject": ref["name"], "sourceUrls": [ref["url"]],
        "provenance": str(provenance),
    })

inventory = read(BASE / "Inventory.json")["monsters"]
originals = {row["species"]: row for row in read(BASE / "PoseOriginals.json")["monsters"]}
manifest = {row["species"]: row for row in read(BASE / "Install.json").get("items", [])}
manifest_source = (BASE / "build_manifest.py").read_text(encoding="utf-8-sig")
manifest_salt = re.search(r"\+b'([^']+)'", manifest_source).group(1).encode()
rows = []
for item in inventory:
    species = item["species"]
    sheet = BASE / "Sheets" / (species + ".png")
    review_path = sheet.with_suffix(".review.json")
    review = read(review_path) if review_path.exists() else {}
    frozen = originals[species]["frames"]
    states = {}
    for state, info in frozen.items():
        path = Path(info["input"])
        digest = sha(path)
        states[state] = {
            "path": str(path), "exists": path.is_file(), "sha256": digest,
            "matchesFrozenManifest": digest is not None and digest == info.get("sha256"),
        }
    actual = []
    pose_inputs = []
    other = []
    covered = set()
    contact_declared = False
    for index, raw in enumerate(review.get("references", [])):
        ref = {"path": raw} if isinstance(raw, str) else dict(raw)
        value = ref.get("path", "")
        path = resolve(value)
        entry = {"inputIndex": index, "declaredInput": value, "resolvedPath": str(path),
                 "exists": path.is_file(), "sha256": sha(path), "declaredRole": ref.get("role")}
        lower = str(path).casefold()
        is_pose = "poseoriginals" in lower
        is_dd = ("references" in lower and path.name.casefold().startswith("dd-")) or "warriorknight" in lower
        if is_pose:
            if path.name == "OriginalStates.png":
                expected = BASE / "PoseOriginals" / species / "OriginalStates.png"
                if path.is_file() and expected.is_file() and sha(path) == sha(expected):
                    contact_declared = True
                    covered.update(frozen)
                entry["kind"] = "original-state contact sheet"
                entry["matchesOwnOriginalContactSheet"] = contact_declared
            else:
                entry["kind"] = "individual original state"
                matches = [state for state, state_info in states.items()
                           if entry["sha256"] and entry["sha256"] == state_info["sha256"]]
                covered.update(matches)
                entry["matchesOwnFrozenStates"] = matches
            entry["authority"] = "Original per-state pose, camera, framing, gaze, anatomy and equipment; absolute."
            pose_inputs.append(entry)
        elif is_dd:
            previous = known.get(str(path).casefold(), {})
            urls = list(dict.fromkeys(([ref["url"]] if ref.get("url") else []) + previous.get("sourceUrls", [])))
            entry.update({"subject": previous.get("subject", path.stem), "sourceUrls": urls,
                          "provenance": previous.get("provenance", "current review reference record"),
                          "authority": "DRAWING STYLE ONLY. Never anatomy, pose, camera, gaze or composition authority.",
                          "auditViewedActualImage": False,
                          "generationInputEvidence": "Listed by current source review; static audit cannot replay historical imagegen calls."})
            recorded = review.get("referenceSha256", {}).get(value)
            if recorded:
                entry["recordedGenerationHash"] = recorded
                entry["recordedHashMatchesCurrent"] = recorded == entry["sha256"]
            actual.append(entry)
        else:
            other.append(entry)
    digest = sha(sheet)
    recorded_source = review.get("sourceSha256")
    missing_states = sorted(set(frozen) - covered)
    declared_ready = review.get("sourceReady") is True
    pose_gate = review.get("originalPoseReview", {}).get("passed") is True
    has_dd = any(ref["exists"] for ref in actual)
    original_integrity = all(ref["matchesFrozenManifest"] for ref in states.values())
    install = manifest.get(species)
    expected_install_hash = None
    if sheet.exists():
        extra = b''.join(Path(c['source']).read_bytes() for c in review.get('crops', []) if c.get('source'))
        expected_install_hash = hashlib.sha256(sheet.read_bytes() + json.dumps(review.get("crops", []), sort_keys=True).encode() + manifest_salt + extra).hexdigest()
    row = {
        "species": species, "data": item["data"], "reviewPath": str(review_path),
        "sheetPath": str(sheet), "sheetExists": sheet.is_file(), "sourceSha256AtAudit": digest,
        "recordedReviewSourceSha256": recorded_source,
        "recordedReviewSourceHashMatches": recorded_source == digest if recorded_source else None,
        "sourceReady": declared_ready, "originalPoseGatePassed": pose_gate,
        "documentedActualDDInputExists": has_dd,
        "allFrozenAuthoredStatesCoveredByDeclaredInputs": not missing_states,
        "missingFrozenStateInputs": missing_states,
        "frozenOriginalFiles": states, "frozenOriginalIntegrity": original_integrity,
        "ddStyleOnlyInputs": actual, "absoluteOriginalPoseInputs": pose_inputs,
        "otherInputs": other, "newStateException": review.get("originalPoseReview", {}).get("Stunned"),
        "sharedOriginals": review.get("sharedOriginals"),
        "currentInstallManifestContainsSource": install is not None,
        "currentInstallManifestSourceHash": install.get("sourceHash") if install else None,
        "expectedInstallSourceHash": expected_install_hash,
        "currentInstallManifestHashMatches": install.get("sourceHash") == expected_install_hash if install else None,
        "staticGatePassed": bool(sheet.is_file() and declared_ready and pose_gate and has_dd and not missing_states and original_integrity and (recorded_source is None or recorded_source == digest)),
        "visualAcceptance": "Not evaluated by this static audit. Current author source reviews and separate installed runtime review remain required.",
    }
    rows.append(row)

result = {
    "auditAt": datetime.now().astimezone().isoformat(),
    "scope": "Current 45-species static audit of current Sheets reviews, declared actual-DD inputs, frozen original state inputs, pose gates and source hashes. No art/code/data/install mutation or Unity execution.",
    "direction": "DD is DRAWING STYLE ONLY. Each original state is absolute authority for camera, composition, pose, player-facing gaze, anatomy, equipment and silhouette. New Stunned is separately authored only when original state is absent.",
    "installManifestHashSaltAtAudit": manifest_salt.decode(),
    "limits": [
        "Documented generation inputs and file hashes are audited; this is not a fresh visual review of all DD originals or a replay of historical tool invocations.",
        "sourceReady and originalPoseReview.passed are recorded author declarations, not independently re-issued artistic/runtime passes.",
        "Source SHA256 is computed at this snapshot even when a review omits a historical hash. Current generation hashes cannot be retroactively proved where not recorded.",
        "Install manifest hash comparison is point-in-time and may lag concurrent production. It is reported separately from the static input gate.",
        "Individual original inputs shared by training variants count only when content SHA256 matches that species' frozen original state.",
    ],
    "summary": {
        "speciesTotal": len(rows),
        "sourceReadyTrue": sum(row["sourceReady"] for row in rows),
        "originalPoseGatePassed": sum(row["originalPoseGatePassed"] for row in rows),
        "documentedActualDDInputExists": sum(row["documentedActualDDInputExists"] for row in rows),
        "allFrozenAuthoredStatesCovered": sum(row["allFrozenAuthoredStatesCoveredByDeclaredInputs"] for row in rows),
        "frozenOriginalIntegrityPassed": sum(row["frozenOriginalIntegrity"] for row in rows),
        "staticGatePassed": sum(row["staticGatePassed"] for row in rows),
        "staticGatePending": [row["species"] for row in rows if not row["staticGatePassed"]],
        "recordedSourceHashMismatches": [row["species"] for row in rows if row["recordedReviewSourceHashMatches"] is False],
        "recordedDDInputHashMismatches": [row["species"] for row in rows if any(ref.get("recordedHashMatchesCurrent") is False for ref in row["ddStyleOnlyInputs"])],
        "installManifestPendingOrStale": [row["species"] for row in rows if row["staticGatePassed"] and row["currentInstallManifestHashMatches"] is not True],
    },
    "species": rows,
}
TARGET.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps(result["summary"], ensure_ascii=True))
