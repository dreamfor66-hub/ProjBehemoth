using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    public sealed class WallSearchEffect : MaskableGraphic
    {
        public RectTransform wall;
        private Vector2 wallRest;
        private Vector2 origin;
        private float started;
        private bool opening;
        public bool IsPlaying { get; private set; }
        public void Play(Vector2 anchor, bool revealed)
        {
            Cancel();
            origin = rectTransform.rect.min + Vector2.Scale(rectTransform.rect.size, anchor);
            if (wall != null) wallRest = wall.anchoredPosition;
            opening = revealed; started = Time.unscaledTime; IsPlaying = true;
            raycastTarget = false; enabled = true; SetVerticesDirty();
        }
        public void Cancel()
        {
            if (IsPlaying && wall != null) wall.anchoredPosition = wallRest;
            IsPlaying = false; SetVerticesDirty();
        }
        private void Update()
        {
            if (!IsPlaying) return;
            var age = Time.unscaledTime - started;
            if (wall != null)
            {
                var amount = GamePreferences.ScreenShake ? Mathf.Max(0, 1 - age / .2f) * .8f : 0;
                wall.anchoredPosition = wallRest + new Vector2(Mathf.Sin(age * 98), Mathf.Cos(age * 121) * .45f) * amount;
            }
            if (age >= 1.15f) Cancel(); else SetVerticesDirty();
        }
        protected override void OnDisable() { Cancel(); base.OnDisable(); }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!IsPlaying) return;
            var age = Time.unscaledTime - started;
            var scale = rectTransform.rect.height / 1000f;
            var count = opening ? 22 : 12;
            for (var index = 0; index < count; index++)
            {
                var time = age - (index % 4) * .035f;
                if (time < 0) continue;
                var spread = Mathf.Sin(index * 17.31f);
                var center = origin + new Vector2(spread * (30 + time * 24), 15 + index % 3 * 11 - 35 * time - 190 * time * time) * scale;
                var size = (2.5f + index % 4) * scale;
                var fade = Mathf.Clamp01((1.1f - time) / .35f);
                var shade = index % 3 == 0 ? new Color(.30f, .29f, .25f, fade) : new Color(.12f, .125f, .12f, fade);
                var first = mesh.currentVertCount;
                mesh.AddVert(center + new Vector2(-size, 0), new Color(.02f, .02f, .018f, fade), Vector2.zero);
                mesh.AddVert(center + new Vector2(0, size), shade, Vector2.zero);
                mesh.AddVert(center + new Vector2(size, -size * .3f), shade, Vector2.zero);
                mesh.AddVert(center + new Vector2(-size * .3f, -size), new Color(.025f, .025f, .02f, fade), Vector2.zero);
                mesh.AddTriangle(first, first + 1, first + 2); mesh.AddTriangle(first, first + 2, first + 3);
            }
        }
    }
}
