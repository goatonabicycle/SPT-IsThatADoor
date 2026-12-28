using System.Collections.Generic;
using System.Text.RegularExpressions;
using EFT.Interactive;
using UnityEngine;

namespace IsThatADoor
{
    // Finds the doors that are only decoration. They use the same models as the doors that work,
    // so they have a door panel with a collider, but nothing on it that can open.
    internal static class FakeDoors
    {
        private const float SearchAgainMetres = 2f;

        // For example "Inside_Door_Wood_02_R_210-110_Door". Cupboards, cars and fridges have other names.
        private static readonly Regex PanelName = new(
            @"^(Inside|Outside|Exterior|Bunker|Icebreaker_interior)_Door_.+_Door(_[LR])?( ?\(\d+\))?$", RegexOptions.IgnoreCase);

        private static readonly HashSet<int> Checked = new();
        private static readonly List<(Transform Panel, Vector3 Middle)> Found = new();
        private static Vector3? _searchedFrom;

        public static void Clear()
        {
            Checked.Clear();
            Found.Clear();
            _searchedFrom = null;
        }

        public static IEnumerable<Vector3> Near(Vector3 eye, float distance)
        {
            if (_searchedFrom == null || Vector3.Distance(eye, _searchedFrom.Value) > SearchAgainMetres)
            {
                _searchedFrom = eye;
                Search(eye, distance + SearchAgainMetres);
            }

            foreach (var (panel, middle) in Found)
                if (Vector3.Distance(eye, middle) <= distance && panel != null && panel.gameObject.activeInHierarchy)
                    yield return middle;
        }

        private static void Search(Vector3 eye, float distance)
        {
            int layers = LayerMask.GetMask("DoorLowPolyCollider", "LowPolyCollider");
            foreach (var collider in Physics.OverlapSphere(eye, distance, layers, QueryTriggerInteraction.Ignore))
            {
                if (!Checked.Add(collider.GetInstanceID())) continue;

                // A panel can have more than one collider.
                var panel = collider.transform.parent;
                if (panel == null || !PanelName.IsMatch(panel.name) || !Checked.Add(panel.GetInstanceID())) continue;

                // Loose panels lie on the floor or lean on something. In these models, forward points up.
                bool isUpright = Mathf.Abs(panel.forward.y) > 0.999f;
                if (!isUpright) continue;

                if (!CanOpen(panel)) Found.Add((panel, collider.bounds.center));
            }
        }

        private static bool CanOpen(Transform panel)
        {
            if (panel.GetComponentInParent<WorldInteractiveObject>() != null) return true;

            // Some double doors have one half that opens. The fixed half is not a fake door.
            bool isHalf = PanelName.Match(panel.name).Groups[2].Success;
            return isHalf && panel.parent != null && panel.parent.GetComponentInChildren<WorldInteractiveObject>(true) != null;
        }
    }
}
