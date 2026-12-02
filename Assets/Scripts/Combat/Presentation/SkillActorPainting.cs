using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    // Selection follows imported sprite geometry and the rendered framing. There
    // are no spell-specific or character-specific editable selection hotspots.
    public static class SkillActorPainting
    {
        static readonly Dictionary<Sprite, Vector2[][]> outlines = new();
        static Vector2[][] Outlines(Sprite sprite)
        {
            if (outlines.TryGetValue(sprite, out var result)) return result;
            var count = sprite.GetPhysicsShapeCount();
            result = new Vector2[count][];
            for (var i = 0; i < count; i++) { var points = new List<Vector2>(); sprite.GetPhysicsShape(i, points); result[i] = points.ToArray(); }
            outlines[sprite] = result; return result;
        }
        static Rect Content(Image image)
        {
            var rect = image.GetPixelAdjustedRect();
            if (!image.preserveAspect || image.sprite == null) return rect;
            var size = image.sprite.rect.size;
            var scale = Mathf.Min(rect.width / size.x, rect.height / size.y);
            var fitted = size * scale;
            return new Rect(rect.center - fitted * .5f, fitted);
        }
        static bool InPolygon(Vector2[] polygon, Vector2 point)
        {
            var inside = false;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
                if ((polygon[i].y > point.y) != (polygon[j].y > point.y)
                    && point.x < (polygon[j].x - polygon[i].x) * (point.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x) inside = !inside;
            return inside;
        }
        public static bool Contains(Image image, RectTransform plane, Vector2 point)
        {
            if (image == null || image.sprite == null || !image.enabled) return false;
            // Pointer/indicator coordinates are canonical even when the painting
            // stays in a fixed HUD layer. Return to presentation space before
            // comparing with the actual rendered image transform.
            var scene = plane.GetComponentInParent<CombatSceneView>();
            if (scene != null) point = scene.LogicalToPresentation(point);
            var local = (Vector2)image.rectTransform.InverseTransformPoint(plane.TransformPoint(point));
            var animator = image.GetComponent<CombatSpriteAnimator>();
            if (animator != null) local = animator.FramePoint(local, true);
            var rect = Content(image);
            if (!rect.Contains(local)) return false;
            var polygons = Outlines(image.sprite);
            if (polygons.Length == 0) return true;
            var pixel = Vector2.Scale(local - rect.min, new Vector2(image.sprite.rect.width / rect.width, image.sprite.rect.height / rect.height));
            var spritePoint = (pixel - image.sprite.pivot) / image.sprite.pixelsPerUnit;
            foreach (var polygon in polygons) if (InPolygon(polygon, spritePoint)) return true;
            return false;
        }
        public static Rect VisibleBounds(Image image, RectTransform plane)
        {
            if (image == null || image.sprite == null) return default;
            var rect = Content(image); var sprite = image.sprite;
            var polygons = Outlines(sprite);
            var min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            var animator = image.GetComponent<CombatSpriteAnimator>();
            var scene = plane.GetComponentInParent<CombatSceneView>();
            void Observe(Vector2 local)
            {
                if (animator != null) local = animator.FramePoint(local);
                var p = (Vector2)plane.InverseTransformPoint(image.rectTransform.TransformPoint(local));
                if (scene != null) p = scene.PresentationToLogical(p);
                min = Vector2.Min(min, p); max = Vector2.Max(max, p);
            }
            if (polygons.Length > 0)
                foreach (var polygon in polygons) foreach (var p in polygon)
                {
                    var pixel = p * sprite.pixelsPerUnit + sprite.pivot;
                    Observe(rect.min + Vector2.Scale(pixel, new Vector2(rect.width / sprite.rect.width, rect.height / sprite.rect.height)));
                }
            else
            {
                // A fixed HUD painting becomes rotated in canonical camera
                // coordinates; opposing corners alone no longer bound it.
                Observe(rect.min); Observe(new Vector2(rect.xMin, rect.yMax));
                Observe(rect.max); Observe(new Vector2(rect.xMax, rect.yMin));
            }
            min = Vector2.Max(min, plane.rect.min); max = Vector2.Min(max, plane.rect.max);
            return new Rect(min, Vector2.Max(Vector2.zero, max - min));
        }
    }
}
