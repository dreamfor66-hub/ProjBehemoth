using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    /// <summary>One authored impact/release composition. Only opacity changes during its lifetime.</summary>
    [RequireComponent(typeof(Image))]
    public sealed class SkillImpactPainting : MonoBehaviour
    {
        Image painting;
        CombatController combat;
        float elapsed, lifetime;

        public static SkillImpactPainting Play(RectTransform plane, Sprite sprite, Vector2 position,
            float longEdge, float seconds, CombatController owner)
        {
            if (plane == null || sprite == null || sprite.rect.width <= 0 || sprite.rect.height <= 0) return null;
            var root = new GameObject("Skill impact painting", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(SkillImpactPainting));
            root.transform.SetParent(plane, false);
            var effect = root.GetComponent<SkillImpactPainting>();
            effect.painting = root.GetComponent<Image>();
            effect.painting.sprite = sprite;
            effect.painting.type = Image.Type.Simple;
            effect.painting.preserveAspect = true;
            effect.painting.raycastTarget = false;
            effect.painting.color = Color.white;
            var rect = effect.painting.rectTransform;
            rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
            // Imported sprite pivot is the authored contact point. Derive UI
            // alignment from it so an upward eruption lands at the aimed point.
            rect.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
            rect.anchoredPosition = position;
            rect.sizeDelta = sprite.rect.size * (Mathf.Max(1, longEdge) / Mathf.Max(sprite.rect.width, sprite.rect.height));
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
            effect.combat = owner;
            effect.lifetime = Mathf.Max(.02f, seconds);
            return effect;
        }

        void Update()
        {
            if (combat != null && combat.InputPaused) return;
            elapsed += combat != null ? combat.CombatDeltaTime : Time.deltaTime;
            var progress = Mathf.Clamp01(elapsed / lifetime);
            // The decisive silhouette is complete on the first frame. Hold it
            // briefly, then fade without stretching, rotating or moving it.
            painting.color = new Color(1, 1, 1, 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.35f, 1, progress)));
            if (elapsed >= lifetime) Destroy(gameObject);
        }
    }
}
