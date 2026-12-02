using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

namespace DungeonSlash.EditorTools
{
    [CustomEditor(typeof(HitFxTable))]
    public sealed class HitFxTableEditor : Sirenix.OdinInspector.Editor.OdinEditor
    {
        public override void OnInspectorGUI()
        {
            ((HitFxTable)target).BindEditorRows();
            base.OnInspectorGUI();
            if (!((HitFxTable)target).TryValidate(out var error)) EditorGUILayout.HelpBox(error, MessageType.Error);
        }
    }

    [CustomEditor(typeof(SpellData)), CanEditMultipleObjects]
    internal sealed class SpellDataEditor : LocalizedDataInspector
    {
        bool preview;
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (targets.Length != 1) return;
            var skill = (SpellData)target;
            if (!skill.TryValidate(out var error)) EditorGUILayout.HelpBox(error, MessageType.Error);
            EditorGUILayout.ObjectField("공용 HitFx 테이블", HitFxTable.Instance, typeof(HitFxTable), false);
            preview = EditorGUILayout.Foldout(preview, "범위 미리보기", true);
            if (preview) DrawPreview(skill);
        }

        static void DrawPreview(SpellData skill)
        {
            var rect = GUILayoutUtility.GetRect(200, 280, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, new Color(.07f, .07f, .075f));
            if (skill.indicators.Count == 0) return;
            var areas = skill.indicators.Where(area => area != null).Select(area => area.Resolve(Vector2.zero)).ToArray();
            if (areas.Length == 0) return;
            var min = Vector2.zero; var max = Vector2.zero;
            foreach (var area in areas)
            {
                min = Vector2.Min(min, area.Bounds.min);
                max = Vector2.Max(max, area.Bounds.max);
            }
            var extent = max - min;
            if (float.IsNaN(extent.x) || float.IsNaN(extent.y) || float.IsInfinity(extent.x) || float.IsInfinity(extent.y)) return;
            var scale = Mathf.Min((rect.width - 36) / Mathf.Max(1, extent.x), (rect.height - 36) / Mathf.Max(1, extent.y));
            Vector3 P(Vector2 value) { var v = (value - (min + max) * .5f) * scale; return new Vector3(rect.center.x + v.x, rect.center.y - v.y); }
            Handles.BeginGUI();
            Handles.color = new Color(.35f, .35f, .35f);
            Handles.DrawLine(P(Vector2.left * 8), P(Vector2.right * 8)); Handles.DrawLine(P(Vector2.down * 8), P(Vector2.up * 8));
            for (var i = 0; i < areas.Length; i++)
            {
                var area = areas[i]; var segment = area.Segment;
                Handles.color = Color.Lerp(new Color(.87f, .66f, .4f), new Color(.48f, .77f, .71f), areas.Length <= 1 ? 0 : (float)i / (areas.Length - 1));
                if (area.Type == IndicatorType.Shield)
                    Handles.DrawAAPolyLine(2, Enumerable.Range(0, area.VertexCount + 1).Select(index => P(area.Vertex(index % area.VertexCount))).ToArray());
                else if (area.Type == IndicatorType.Circle || (segment.End - segment.Start).sqrMagnitude < .001f)
                    Handles.DrawWireDisc(P(area.Center), Vector3.forward, area.Radius * scale);
                else
                {
                    var normal = new Vector2(-(segment.End - segment.Start).normalized.y, (segment.End - segment.Start).normalized.x) * area.Radius;
                    Handles.DrawAAPolyLine(2, P(segment.Start - normal), P(segment.End - normal));
                    Handles.DrawAAPolyLine(2, P(segment.Start + normal), P(segment.End + normal));
                    var angle = Mathf.Atan2(segment.End.y - segment.Start.y, segment.End.x - segment.Start.x);
                    void Cap(Vector2 center, float start)
                    {
                        var points = Enumerable.Range(0, 25).Select(n => P(center + new Vector2(Mathf.Cos(start + n * Mathf.PI / 24), Mathf.Sin(start + n * Mathf.PI / 24)) * area.Radius)).ToArray();
                        Handles.DrawAAPolyLine(2, points);
                    }
                    Cap(segment.Start, angle + Mathf.PI * .5f); Cap(segment.End, angle - Mathf.PI * .5f);
                }
                var label = P(segment.Start) + new Vector3(4, i * 3);
                GUI.Label(new Rect(label.x, label.y, 140, 20), $"{i + 1} → Hit {area.HitId}", EditorStyles.whiteMiniLabel);
            }
            Handles.EndGUI();
        }
    }

}
