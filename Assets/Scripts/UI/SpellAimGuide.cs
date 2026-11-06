using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SpellAimGuide : MaskableGraphic
    {
        public CombatInputController input;
        public CombatController combat;
        private SkillAimState aim;
        private SkillTargetOutline highlighted;
        public SkillAimState CurrentAim => aim;
        private void LateUpdate()
        {
            aim = input != null && combat != null && combat.IsActive && !combat.InputPaused ? input.SkillAim : null;
            var painting = aim != null && aim.Valid && aim.Skill.aimMode == SkillTargetingMode.Actor ? aim.Target?.Painting : null;
            var next = painting != null ? painting.GetComponent<SkillTargetOutline>() ?? painting.gameObject.AddComponent<SkillTargetOutline>() : null;
            if (highlighted != next && highlighted != null) highlighted.enabled = false;
            highlighted = next;
            if (highlighted != null)
            {
                highlighted.effectColor = AimColor(); highlighted.effectDistance = new Vector2(3, 3);
                highlighted.useGraphicAlpha = true; highlighted.enabled = true;
            }
            SetVerticesDirty();
        }
        protected override void OnDisable()
        {
            if (highlighted != null) highlighted.enabled = false;
            highlighted = null; aim = null; base.OnDisable();
        }
        private Color AimColor() => aim == null || !aim.Valid ? new Color32(200, 88, 80, 240)
            : !aim.Ready ? new Color32(145, 140, 135, 220)
            : aim.Skill.allegiance == SkillAllegiance.Support ? new Color32(124, 184, 163, 240) : new Color32(219, 168, 110, 240);
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear(); if (aim == null) return;
            var tint = AimColor();
            void Line(Vector2 a, Vector2 b, float width, Color color)
            {
                var normal = new Vector2(-(b - a).normalized.y, (b - a).normalized.x) * width * .5f;
                var index = mesh.currentVertCount;
                mesh.AddVert(a - normal, color, Vector2.zero); mesh.AddVert(a + normal, color, Vector2.zero);
                mesh.AddVert(b + normal, color, Vector2.zero); mesh.AddVert(b - normal, color, Vector2.zero);
                mesh.AddTriangle(index, index + 1, index + 2); mesh.AddTriangle(index, index + 2, index + 3);
            }
            void Arc(Vector2 center, float radius, float start, float span, int steps)
            {
                for (var i = 0; i < steps; i++)
                {
                    var a = start + i * span / steps; var b = start + (i + 1) * span / steps;
                    var p = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                    var q = center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius;
                    Line(p, q, 6, new Color(0, 0, 0, .8f)); Line(p, q, 2.5f, tint);
                }
            }
            if (aim.Skill.aimMode == SkillTargetingMode.Actor)
            {
                Line(aim.Origin + Vector2.left * 9, aim.Origin + Vector2.right * 9, 2.5f, tint);
                Line(aim.Origin + Vector2.down * 9, aim.Origin + Vector2.up * 9, 2.5f, tint);
                return;
            }
            foreach (var indicator in aim.Indicators)
            {
                if (indicator.Type == IndicatorType.Shield)
                {
                    for (var i = 0; i < indicator.VertexCount; i++)
                    {
                        var a = indicator.Vertex(i); var b = indicator.Vertex((i + 1) % indicator.VertexCount);
                        var index = mesh.currentVertCount;
                        var fill = new Color(tint.r, tint.g, tint.b, .12f);
                        mesh.AddVert(indicator.Center, fill, Vector2.zero); mesh.AddVert(a, fill, Vector2.zero); mesh.AddVert(b, fill, Vector2.zero);
                        mesh.AddTriangle(index, index + 1, index + 2);
                        Line(a, b, 6, new Color(0, 0, 0, .8f)); Line(a, b, 2.5f, tint);
                    }
                }
                else if (indicator.Type == IndicatorType.Circle) Arc(indicator.Center, indicator.Radius, 0, Mathf.PI * 2, 80);
                else
                {
                    var a = indicator.Segment.Start; var b = indicator.Segment.End;
                    if ((b - a).sqrMagnitude < .001f) { Arc(a, indicator.Radius, 0, Mathf.PI * 2, 80); continue; }
                    var normal = new Vector2(-(b - a).normalized.y, (b - a).normalized.x) * indicator.Radius;
                    Line(a, b, indicator.Segment.Width, new Color(tint.r, tint.g, tint.b, .12f));
                    Line(a - normal, b - normal, 6, new Color(0, 0, 0, .8f)); Line(a + normal, b + normal, 6, new Color(0, 0, 0, .8f));
                    Line(a - normal, b - normal, 2.5f, tint); Line(a + normal, b + normal, 2.5f, tint); Line(a, b, 2.5f, tint);
                    var angle = Mathf.Atan2(b.y - a.y, b.x - a.x);
                    Arc(a, indicator.Radius, angle + Mathf.PI * .5f, Mathf.PI, 40);
                    Arc(b, indicator.Radius, angle - Mathf.PI * .5f, Mathf.PI, 40);
                }
            }
            Line(aim.Origin + Vector2.left * 7, aim.Origin + Vector2.right * 7, 2, tint);
            Line(aim.Origin + Vector2.down * 7, aim.Origin + Vector2.up * 7, 2, tint);
        }
    }
    public sealed class SkillTargetOutline : Outline { }
}
