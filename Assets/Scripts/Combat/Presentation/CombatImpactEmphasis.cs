using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    /// <summary>
    /// A camera-space transform over painted combat layers. Logical coordinates and
    /// the HUD remain fixed; only the controller's combat clock is slowed.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatImpactEmphasis : MonoBehaviour
    {
        sealed class Layer
        {
            public RectTransform Root;
            public Vector3 Position;
            public Quaternion Rotation;
            public Vector3 Scale;
            public bool CoverViewport;
        }

        struct SlowPulse
        {
            public float Remaining;
            public float Scale;
        }

        readonly List<Layer> layers = new();
        readonly List<SlowPulse> slows = new();
        RectTransform logicalArea;
        bool cameraActive;
        float elapsed, zoomIn, hold, recovery;
        float zoomFrom = 1, zoomTarget = 1, rollFrom, rollTarget;
        Vector2 focusFrom, focusTarget, focus;
        int lastCameraTriggerFrame = -1;

        public bool IsActive => cameraActive || slows.Count > 0;
        public float CurrentZoom { get; private set; } = 1;
        public float CurrentRoll { get; private set; }
        public Vector2 Focus => focus;
        public bool Affects(Transform target) => FindLayer(target) != null;

        Layer FindLayer(Transform target)
        {
            if (target == null) return null;
            foreach (var layer in layers)
                if (layer.Root != null && (target == layer.Root || target.IsChildOf(layer.Root))) return layer;
            return null;
        }

        /// <summary>Remove the actual layer transform, including computed background coverage.</summary>
        public Vector3 CanonicalWorldPoint(Transform target, Vector3 presentedWorld)
        {
            var layer = FindLayer(target);
            return layer == null ? presentedWorld
                : RestWorldMatrix(layer).MultiplyPoint3x4(layer.Root.InverseTransformPoint(presentedWorld));
        }

        public Vector3 PresentedWorldPoint(Transform target, Vector3 canonicalWorld)
        {
            var layer = FindLayer(target);
            return layer == null ? canonicalWorld
                : layer.Root.TransformPoint(RestWorldMatrix(layer).inverse.MultiplyPoint3x4(canonicalWorld));
        }

        static Matrix4x4 RestWorldMatrix(Layer layer)
            => (layer.Root.parent != null ? layer.Root.parent.localToWorldMatrix : Matrix4x4.identity)
                * Matrix4x4.TRS(layer.Position, layer.Rotation, layer.Scale);
        public float SimulationScale
        {
            get
            {
                var value = 1f;
                foreach (var slow in slows) value = Mathf.Min(value, slow.Scale);
                return value;
            }
        }

        /// <summary>Pass independent painted layer roots; do not pass the logical input root or the HUD.</summary>
        public void Configure(RectTransform area, IReadOnlyList<RectTransform> presentationLayers)
        {
            Reset();
            layers.Clear();
            logicalArea = area;
            if (area == null || presentationLayers == null) return;
            foreach (var root in presentationLayers)
            {
                // Transforming the coordinate root, or an ancestor, would move all
                // input/HUD surfaces and defeat the separate presentation camera.
                if (root == null || root == area || area.IsChildOf(root)) continue;
                var duplicate = false;
                foreach (var existing in layers)
                    if (root == existing.Root || root.IsChildOf(existing.Root)) { duplicate = true; break; }
                if (duplicate) continue;
                for (var index = layers.Count - 1; index >= 0; index--)
                    if (layers[index].Root.IsChildOf(root)) layers.RemoveAt(index);
                layers.Add(new Layer { Root = root, Position = root.localPosition,
                    Rotation = root.localRotation, Scale = root.localScale,
                    CoverViewport = IsViewportPainting(root) });
            }
        }

        /// <summary>Overlapping hits replace the camera, never add zoom or multiply slow scales.</summary>
        public void Trigger(HitEmphasisProfile profile, Vector2 hitPosition)
        {
            if (profile == null || !profile.enabled || !profile.TryValidate(out _)) return;
            if (!Finite(hitPosition.x) || !Finite(hitPosition.y)) return;
            if (profile.slowEnabled && profile.slowSeconds > 0 && profile.slowScale < 1)
                AddSlow(profile.slowScale, profile.slowSeconds);
            // A temporarily unprepared scene may still use hit slow, but input
            // conversion must stay identity when there is no painted camera.
            if (logicalArea == null || !HasCameraLayers()) return;

            var nextZoom = profile.zoomEnabled ? profile.zoomMultiplier : 1;
            var nextRoll = profile.rollEnabled ? profile.rollDegrees : 0;
            var nextStrength = Strength(nextZoom, nextRoll);
            if (nextStrength <= 0 || profile.zoomInSeconds + profile.holdSeconds + profile.recoverySeconds <= 0) return;
            if (cameraActive && nextStrength + .0001f < Strength(CurrentZoom, CurrentRoll)) return;
            // An area hit resolves once per recipient. Coalesce those callbacks
            // into one camera beat instead of repeatedly changing the focus.
            if (lastCameraTriggerFrame == Time.frameCount && cameraActive
                && nextStrength <= Strength(zoomTarget, rollTarget) + .0001f) return;

            lastCameraTriggerFrame = Time.frameCount;
            zoomFrom = CurrentZoom;
            rollFrom = CurrentRoll;
            focusFrom = cameraActive ? focus : hitPosition;
            focusTarget = hitPosition;
            zoomTarget = nextZoom;
            rollTarget = nextRoll;
            zoomIn = profile.zoomInSeconds;
            hold = profile.holdSeconds;
            recovery = profile.recoverySeconds;
            elapsed = 0;
            cameraActive = true;
            EvaluateCamera();
            ApplyLayers();
        }

        void AddSlow(float scale, float duration)
        {
            foreach (var pulse in slows)
                if (pulse.Scale <= scale && pulse.Remaining >= duration) return;
            for (var index = slows.Count - 1; index >= 0; index--)
                if (slows[index].Scale >= scale && slows[index].Remaining <= duration) slows.RemoveAt(index);
            slows.Add(new SlowPulse { Scale = scale, Remaining = duration });
        }

        /// <summary>Advance with unscaled time. The owner does not call this while a gameplay modal is paused.</summary>
        public void Tick(float unscaledDeltaTime)
        {
            if (!Finite(unscaledDeltaTime) || unscaledDeltaTime <= 0) return;
            for (var index = slows.Count - 1; index >= 0; index--)
            {
                var pulse = slows[index];
                pulse.Remaining -= unscaledDeltaTime;
                if (pulse.Remaining <= 0) slows.RemoveAt(index);
                else slows[index] = pulse;
            }
            if (!cameraActive) return;
            if (!HasCameraLayers())
            {
                cameraActive = false;
                CurrentZoom = 1;
                CurrentRoll = 0;
                return;
            }
            elapsed += unscaledDeltaTime;
            EvaluateCamera();
            // Input and actor-outline queries run during Update too. Keep the
            // painted matrix and the point-conversion functions on the same beat.
            ApplyLayers();
        }

        void EvaluateCamera()
        {
            if (elapsed >= zoomIn + hold + recovery)
            {
                cameraActive = false;
                CurrentZoom = 1;
                CurrentRoll = 0;
                return;
            }
            if (zoomIn > 0 && elapsed < zoomIn)
            {
                // Fast arrival and a quiet, authored hold; no oscillation or
                // procedural movement is added to the actor's painted pose.
                var t = 1 - Mathf.Pow(1 - Mathf.Clamp01(elapsed / zoomIn), 3);
                CurrentZoom = Mathf.Lerp(zoomFrom, zoomTarget, t);
                CurrentRoll = Mathf.Lerp(rollFrom, Mathf.Lerp(rollFrom, rollTarget, .35f), t);
                focus = Vector2.Lerp(focusFrom, focusTarget, t);
            }
            else
            {
                var t = elapsed <= zoomIn + hold || recovery <= 0 ? 0
                    : Mathf.SmoothStep(0, 1, (elapsed - zoomIn - hold) / recovery);
                CurrentZoom = Mathf.Lerp(zoomTarget, 1, t);
                var holdProgress = hold > 0 ? Mathf.Clamp01((elapsed - zoomIn) / hold) : 1;
                var heldRoll = Mathf.Lerp(Mathf.Lerp(rollFrom, rollTarget, .35f), rollTarget,
                    Mathf.SmoothStep(0, 1, holdProgress));
                CurrentRoll = Mathf.Lerp(heldRoll, 0, t);
                focus = focusTarget;
            }
        }

        public Vector2 TransformPoint(Vector2 logicalPoint)
            => focus + Rotate(logicalPoint - focus, CurrentRoll) * CurrentZoom;

        public Vector2 InversePoint(Vector2 presentedPoint)
            => focus + Rotate(presentedPoint - focus, -CurrentRoll) / Mathf.Max(.0001f, CurrentZoom);

        void LateUpdate() => ApplyLayers();

        void ApplyLayers()
        {
            if (logicalArea == null) return;
            foreach (var layer in layers)
            {
                var root = layer.Root;
                if (root == null) continue;
                if (Mathf.Approximately(CurrentZoom, 1) && Mathf.Approximately(CurrentRoll, 0))
                {
                    Restore(layer);
                    continue;
                }
                var parent = root.parent;
                var restWorldPosition = parent != null ? parent.TransformPoint(layer.Position) : layer.Position;
                var restLogicalPosition = logicalArea.InverseTransformPoint(restWorldPosition);
                var moved = TransformPoint(restLogicalPosition);
                var world = logicalArea.TransformPoint(new Vector3(moved.x, moved.y, restLogicalPosition.z));
                root.position = world;
                var restWorldRotation = parent != null ? parent.rotation * layer.Rotation : layer.Rotation;
                root.rotation = logicalArea.rotation * Quaternion.Euler(0, 0, CurrentRoll)
                    * Quaternion.Inverse(logicalArea.rotation) * restWorldRotation;
                root.localScale = layer.Scale * CurrentZoom;
                if (layer.CoverViewport) CoverViewport(root);
            }
        }

        bool IsViewportPainting(RectTransform root)
        {
            if (root.GetComponent<Image>() == null) return false;
            var corners = new Vector3[4]; root.GetWorldCorners(corners);
            var min = Vector2.one * float.PositiveInfinity;
            var max = Vector2.one * float.NegativeInfinity;
            foreach (var corner in corners)
            {
                var point = (Vector2)logicalArea.InverseTransformPoint(corner);
                min = Vector2.Min(min, point); max = Vector2.Max(max, point);
            }
            var viewport = logicalArea.rect;
            return max.x - min.x >= viewport.width - 1 && max.y - min.y >= viewport.height - 1;
        }

        // Roll-only still needs a little extra BACKGROUND coverage. This is
        // computed from the viewport, never applied to actors or editable FX
        // magnitudes, so disabling zoom retains the actors' authored size.
        void CoverViewport(RectTransform backdrop)
        {
            var bounds = ViewportIn(backdrop);
            var rect = backdrop.rect;
            if (rect.width <= 0 || rect.height <= 0) return;
            var factor = Mathf.Max(1, bounds.width / rect.width, bounds.height / rect.height);
            if (factor > 1)
            {
                var center = backdrop.TransformPoint(rect.center);
                backdrop.localScale *= factor;
                backdrop.position += center - backdrop.TransformPoint(rect.center);
                bounds = ViewportIn(backdrop);
            }
            var low = bounds.max - rect.max;
            var high = bounds.min - rect.min;
            var offset = new Vector3(Mathf.Clamp(0, low.x, Mathf.Max(low.x, high.x)),
                Mathf.Clamp(0, low.y, Mathf.Max(low.y, high.y)), 0);
            backdrop.position += backdrop.TransformVector(offset);
        }

        Rect ViewportIn(RectTransform target)
        {
            var viewport = logicalArea.rect;
            var min = Vector2.one * float.PositiveInfinity;
            var max = Vector2.one * float.NegativeInfinity;
            Observe(viewport.min); Observe(viewport.max);
            Observe(new Vector2(viewport.xMin, viewport.yMax));
            Observe(new Vector2(viewport.xMax, viewport.yMin));
            return new Rect(min, max - min);
            void Observe(Vector2 point)
            {
                var local = (Vector2)target.InverseTransformPoint(logicalArea.TransformPoint(point));
                min = Vector2.Min(min, local); max = Vector2.Max(max, local);
            }
        }

        public void Reset()
        {
            foreach (var layer in layers) Restore(layer);
            slows.Clear();
            cameraActive = false;
            elapsed = 0;
            CurrentZoom = 1;
            CurrentRoll = 0;
            focus = Vector2.zero;
            lastCameraTriggerFrame = -1;
        }

        void OnDisable() => Reset();

        static void Restore(Layer layer)
        {
            if (layer.Root == null) return;
            layer.Root.localPosition = layer.Position;
            layer.Root.localRotation = layer.Rotation;
            layer.Root.localScale = layer.Scale;
        }

        static Vector2 Rotate(Vector2 point, float degrees)
        {
            var radians = degrees * Mathf.Deg2Rad;
            var c = Mathf.Cos(radians); var s = Mathf.Sin(radians);
            return new Vector2(point.x * c - point.y * s, point.x * s + point.y * c);
        }

        static float Strength(float zoom, float roll) => (zoom - 1) * 10 + Mathf.Abs(roll) / 12;
        bool HasCameraLayers()
        {
            foreach (var layer in layers) if (layer.Root != null) return true;
            return false;
        }
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
