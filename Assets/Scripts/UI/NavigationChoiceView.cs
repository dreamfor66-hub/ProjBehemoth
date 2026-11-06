using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed class NavigationChoiceView : MonoBehaviour
    {
        [SerializeField] private List<RoomChoiceButton> choices = new();
        [Tooltip("Optional saved illustration slots, ordered Forward / Left / Right / Back. Empty preserves the existing default layout.")]
        public Vector2[] artworkPositions = Array.Empty<Vector2>();
        private Vector2[] boundPositions = Array.Empty<Vector2>();

        public void Configure(IEnumerable<RoomChoiceButton> newChoices) => choices = newChoices.ToList();

        public void Bind(DungeonRunState state, Action<RelativeDirection> selected, Action<FacingDirection?> hovered = null)
        {
            foreach (RelativeDirection relative in Enum.GetValues(typeof(RelativeDirection)))
            {
                var absolute = DirectionUtility.ToAbsolute(state.Player.Facing, relative);
                var target = state.Graph.At(state.Player.CurrentRoom.Position + DirectionUtility.Offset(absolute));
                var available = target != null && state.Player.CurrentRoom.Connections.Contains(target.RoomId)
                    && state.CanTravel(state.Player.CurrentRoom, target);
                var index=(int)relative;
                Vector2? artworkPosition=artworkPositions!=null&&index<artworkPositions.Length?artworkPositions[index]:null;
                choices[index].Bind(relative, absolute, available, selected, hovered, artworkPosition);
            }
            boundPositions = choices.Select(choice => ((RectTransform)choice.transform).anchoredPosition).ToArray();
        }

        public void AvoidWorldArtwork(IEnumerable<RoomObjectSlot> slots)
        {
            for (var index = 0; index < choices.Count && index < boundPositions.Length; index++)
                ((RectTransform)choices[index].transform).anchoredPosition = boundPositions[index];
            foreach (var slot in slots)
            {
                if (slot == null || !slot.gameObject.activeInHierarchy || slot.BoundData == null || !slot.BoundData.fitsDoorway) continue;
                var index = slot.BoundView == 0 ? 0 : slot.BoundView == 1 ? 1 : 2;
                if (index >= choices.Count || !choices[index].gameObject.activeInHierarchy) continue;
                var control = (RectTransform)choices[index].transform;
                var parent = (RectTransform)control.parent;
                var door = BoundsIn(parent, (RectTransform)slot.transform);
                var plaque = BoundsIn(parent, control);
                if (!door.Overlaps(plaque)) continue;
                var padding = plaque.width * .12f;
                var target = index == 1 ? door.xMax + plaque.width * .5f + padding : door.xMin - plaque.width * .5f - padding;
                control.anchoredPosition += new Vector2(target - plaque.center.x, 0);
            }
            var living = slots.Where(slot => slot != null && slot.gameObject.activeInHierarchy && slot.BoundData != null && slot.BoundData.facePlayerOnFirstEncounter).ToArray();
            if (living.Length == 0) return;
            var obstacles = slots.Where(slot => slot != null && slot.gameObject.activeInHierarchy && slot.BoundData != null
                && (slot.BoundData.facePlayerOnFirstEncounter || slot.BoundData.fitsDoorway)).ToArray();
            foreach (var choice in choices)
            {
                if (!choice.gameObject.activeInHierarchy) continue;
                var control = (RectTransform)choice.transform;
                var parent = (RectTransform)control.parent;
                var plaque = BoundsIn(parent, control);
                if (!living.Any(slot => BoundsIn(parent, (RectTransform)slot.transform).Overlaps(plaque))) continue;
                var bounds = obstacles.Select(slot => BoundsIn(parent, (RectTransform)slot.transform)).ToArray();
                var canvas = (RectTransform)control.GetComponentInParent<Canvas>().rootCanvas.transform;
                var screen = BoundsIn(parent, canvas);
                var padding = plaque.width * .12f;
                var candidates = bounds.Where(obstacle => obstacle.yMin < plaque.yMax && obstacle.yMax > plaque.yMin)
                    .SelectMany(obstacle => new[] { obstacle.xMin - plaque.width * .5f - padding, obstacle.xMax + plaque.width * .5f + padding })
                    .OrderBy(target => Mathf.Abs(target - plaque.center.x));
                foreach (var target in candidates)
                {
                    var moved = new Rect(target - plaque.width * .5f, plaque.yMin, plaque.width, plaque.height);
                    if (moved.xMin < screen.xMin || moved.xMax > screen.xMax || moved.yMin < screen.yMin || moved.yMax > screen.yMax
                        || bounds.Any(obstacle => obstacle.Overlaps(moved))) continue;
                    control.anchoredPosition += new Vector2(target - plaque.center.x, 0);
                    break;
                }
            }
        }

        private static Rect BoundsIn(RectTransform parent, RectTransform target)
        {
            var corners = new Vector3[4]; target.GetWorldCorners(corners);
            var minimum = (Vector2)parent.InverseTransformPoint(corners[0]);
            var maximum = (Vector2)parent.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(minimum.x, minimum.y, maximum.x, maximum.y);
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
