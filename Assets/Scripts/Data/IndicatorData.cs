using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DungeonSlash
{
    public enum IndicatorType { Circle, Line, Shield }

    [Serializable]
    public sealed class IndicatorData
    {
        public IndicatorType type;
        [ShowIf(nameof(IsLine))] public Vector2 startPos = new(-200, 0);
        [ShowIf(nameof(IsLine))] public Vector2 endPos = new(200, 0);
        [Min(0), Tooltip("Circle: 반지름. Shield: 높이/너비의 절반. Line: 전체 두께(반두께가 아님). 전투 영역의 로컬 단위입니다.")] public float radius = 100;
        [HideIf(nameof(IsLine)), Tooltip("조준 기준점으로부터의 로컬 오프셋")] public Vector2 offset;
        [Tooltip("Hits 목록에서 참조할 ID. 실행 순서는 ID가 아니라 Indicators 목록 순서입니다.")] public int hitId;
        public bool IsLine => type == IndicatorType.Line;

        public ResolvedIndicator Resolve(Vector2 origin) => new(type, hitId,
            IsLine ? new AttackSegment(origin + startPos, origin + endPos, radius)
                : new AttackSegment(origin + offset, origin + offset, radius * 2));
    }

    // Preview and collision consume the same immutable indicator. No second hitbox.
    public readonly struct ResolvedIndicator
    {
        // One canonical shield contour supplies aiming, impact presentation and collision.
        // Shape is a shared primitive; only its authored radius/offset vary per skill.
        static readonly Vector2[] shield =
        {
            new(-.72f, 1), new(.72f, 1), new(1, .7f), new(.85f, -.18f),
            new(.48f, -.72f), new(0, -1), new(-.48f, -.72f), new(-.85f, -.18f), new(-1, .7f)
        };
        public readonly IndicatorType Type;
        public readonly int HitId;
        public readonly AttackSegment Segment;
        public Vector2 Center => (Segment.Start + Segment.End) * .5f;
        public float Radius => Segment.Width * .5f;
        public int VertexCount => Type == IndicatorType.Shield ? shield.Length : 0;
        public Vector2 Vertex(int index) => Center + shield[index] * Radius;
        public Rect Bounds => Rect.MinMaxRect(
            Mathf.Min(Segment.Start.x, Segment.End.x) - Radius, Mathf.Min(Segment.Start.y, Segment.End.y) - Radius,
            Mathf.Max(Segment.Start.x, Segment.End.x) + Radius, Mathf.Max(Segment.Start.y, Segment.End.y) + Radius);
        public ResolvedIndicator(IndicatorType type, int hitId, AttackSegment segment)
        { Type = type; HitId = hitId; Segment = segment; }
        bool ContainsShield(Vector2 point)
        {
            if (Radius <= 0) return (point - Center).sqrMagnitude < .000001f;
            for (var i = 0; i < VertexCount; i++)
            {
                var a = Vertex(i); var edge = Vertex((i + 1) % VertexCount) - a; var relative = point - a;
                if (edge.x * relative.y - edge.y * relative.x > .0001f) return false;
            }
            return true;
        }
        public bool Intersects(CircleHitShape body)
        {
            if (Type != IndicatorType.Shield) return SegmentHitResolver.Intersects(Segment, body);
            if (ContainsShield(body.Center)) return true;
            for (var i = 0; i < VertexCount; i++)
                if (SegmentHitResolver.DistanceSquaredToSegment(body.Center, Vertex(i), Vertex((i + 1) % VertexCount)) <= body.Radius * body.Radius) return true;
            return false;
        }
        public bool Intersects(Rect body)
        {
            if (Type == IndicatorType.Shield)
            {
                if (ContainsShield(body.min) || ContainsShield(body.max)
                    || ContainsShield(new Vector2(body.xMin, body.yMax)) || ContainsShield(new Vector2(body.xMax, body.yMin))) return true;
                var target = new RectHitShape(body.center, body.size);
                for (var i = 0; i < VertexCount; i++)
                {
                    var vertex = Vertex(i);
                    if (body.Contains(vertex) || RectHitResolver.Intersects(new AttackSegment(vertex, Vertex((i + 1) % VertexCount), 0), target)) return true;
                }
                return false;
            }
            if (RectHitResolver.Intersects(Segment, new RectHitShape(body.center, body.size))) return true;
            float PointDistance(Vector2 point) => (point - new Vector2(Mathf.Clamp(point.x, body.xMin, body.xMax), Mathf.Clamp(point.y, body.yMin, body.yMax))).sqrMagnitude;
            var distance = Mathf.Min(PointDistance(Segment.Start), PointDistance(Segment.End));
            foreach (var corner in new[] { body.min, body.max, new Vector2(body.xMin, body.yMax), new Vector2(body.xMax, body.yMin) })
                distance = Mathf.Min(distance, SegmentHitResolver.DistanceSquaredToSegment(corner, Segment.Start, Segment.End));
            return distance <= Radius * Radius;
        }
    }
}
