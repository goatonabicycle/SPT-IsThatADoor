using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace IsThatADoor
{
    internal enum Marker { None, Dot, KeyDot, Boot, OtherSideDot, SwitchDot, Lock, StashLock }

    // Finds the doors near the player, and draws a marker on the handle of each one in sight.
    // "Door" here also means a safe or a car trunk that takes a key.
    public class DoorMarkers : MonoBehaviour
    {
        private const float RefreshSeconds = 0.25f;
        private const float SpawnDelaySeconds = 3f;
        private const float FacingDegrees = 10f;

        private readonly List<(WorldInteractiveObject Door, Marker Marker, string? KeyName)> _marked = new();
        private readonly HashSet<string> _switchedDoors = new();
        private List<(WorldInteractiveObject Door, Vector3 Position)>? _doors;
        private HashSet<string> _stashKeys = new();
        private float _nextRefresh;

        public DoorMarkers(IntPtr pointer) : base(pointer) { }

        private void Update()
        {
            var player = Singleton<GameWorld>.Instance?.MainPlayer;
            if (player == null)
            {
                _doors = null;
                _marked.Clear();
                _nextRefresh = Time.time + SpawnDelaySeconds;
                return;
            }

            if (Time.time < _nextRefresh) return;
            _nextRefresh = Time.time + RefreshSeconds;
            ChooseMarkers(player);
        }

        private void OnGUI()
        {
            // The cursor shows while the inventory or a menu is open.
            var camera = Camera.main;
            if (camera == null || Cursor.visible || Event.current.type != EventType.Repaint) return;

            string? facingKeyName = null;
            var facingPosition = Vector3.zero;
            float smallestAngle = FacingDegrees;
            foreach (var (door, marker, keyName) in _marked)
            {
                if (door == null) continue;

                var handle = HandlePosition(door);
                MarkerIcons.Draw(marker, camera, handle);

                float angle = Vector3.Angle(camera.transform.forward, handle - camera.transform.position);
                if (keyName == null || angle > smallestAngle) continue;
                (facingKeyName, facingPosition, smallestAngle) = (keyName, handle, angle);
            }

            if (facingKeyName != null) MarkerIcons.DrawKeyName(facingKeyName, camera, facingPosition);
        }

        private void ChooseMarkers(Player player)
        {
            _marked.Clear();
            var camera = Camera.main;
            bool isAiming = player.ProceduralWeaponAnimation?.IsAiming == true;
            if (!Plugin.ShowMarkers.Value || camera == null || isAiming) return;

            // Searching the whole map is slow, so it happens once per raid.
            if (_doors == null) FindDoors();

            // Lazy, because most of the time no locked door is in sight.
            var carriedKeys = new Lazy<HashSet<string>>(() => KeysIn(player.Inventory, EPlayerItems.Equipment));
            var eye = camera.transform.position;
            foreach (var (door, position) in _doors!)
            {
                // The saved position rules out far doors cheaply. The handle can be a few metres from it.
                if (Vector3.Distance(eye, position) > Plugin.MaxDistance.Value + 3f) continue;

                if (door == null || !door.gameObject.activeInHierarchy) continue;
                if (door.DoorState.HasFlag(EDoorState.Sealed)) continue;
                if (!Plugin.MarkContainers.Value && door.TryCast<Door>() == null) continue;

                var handle = HandlePosition(door);
                if (Vector3.Distance(eye, handle) > Plugin.MaxDistance.Value || !InSight(eye, handle)) continue;

                var marker = MarkerFor(door, player, carriedKeys);
                string? keyName = Plugin.ShowKeyNames.Value && door.Operatable ? KeyName(door) : null;
                if (marker != Marker.None || keyName != null) _marked.Add((door, marker, keyName));
            }
        }

        private void FindDoors()
        {
            _doors = new();
            _switchedDoors.Clear();

            bool isHideout = Singleton<GameWorld>.Instance.TryCast<HideoutGameWorld>() != null;
            if (isHideout) return;

            foreach (var found in FindObjectsOfType<WorldInteractiveObject>(true))
            {
                // Safes and car trunks only count if they take a key. Most do not.
                if (found.TryCast<Door>() != null || (TakesKey(found) && IsContainer(found)))
                    _doors.Add((found, found.transform.position));

                var control = found.TryCast<Switch>();
                if (control != null && control.Door != null && control.Interaction is EInteractionType.Open or EInteractionType.Unlock)
                    _switchedDoors.Add(control.Door.Id);
            }

            // The main menu's profile holds the stash.
            var profile = TarkovApplication.Exist(out var app) ? app.Session?.Profile : null;
            _stashKeys = profile != null ? KeysIn(profile.Inventory, EPlayerItems.Stash) : new HashSet<string>();
        }

        private static bool IsContainer(WorldInteractiveObject found) =>
            found.TryCast<LootableContainer>() != null || found.TryCast<Trunk>() != null;

        private static bool TakesKey(WorldInteractiveObject door) => !string.IsNullOrEmpty(door.KeyId);

        private static Vector3 HandlePosition(WorldInteractiveObject door)
        {
            var handle = door._handle != null ? door._handle : door.LockHandle;
            if (handle != null) return handle.transform.position;

            // Some doors have no handle, so the marker goes in the middle.
            return door.Collider != null ? door.Collider.bounds.center : door.transform.position;
        }

        private static bool InSight(Vector3 eye, Vector3 handle)
        {
            // Stop short of the handle, so the door and its frame do not hide it.
            var end = Vector3.MoveTowards(handle, eye, 0.4f);
            int walls = LayerMask.GetMask("HighPolyCollider", "Terrain", "DoorLowPolyCollider");
            return !Physics.Linecast(eye, end, walls, QueryTriggerInteraction.Ignore);
        }

        [HideFromIl2Cpp]
        private Marker MarkerFor(WorldInteractiveObject door, Player player, Lazy<HashSet<string>> carriedKeys)
        {
            if (door.DoorState.HasFlag(EDoorState.Open)) return Plugin.MarkOpenDoors.Value ? Marker.Dot : Marker.None;

            if (door.Operatable)
            {
                if (!door.DoorState.HasFlag(EDoorState.Locked)) return Marker.Dot;
                if (TakesKey(door))
                {
                    if (HasKeyFor(door, carriedKeys.Value)) return Marker.KeyDot;
                    return HasKeyFor(door, _stashKeys) ? Marker.StashLock : Marker.Lock;
                }

                // The game's own test for a kick. It fails on the wrong side of the door.
                var kickable = door.TryCast<Door>();
                if (kickable != null && kickable.CanBeBreached)
                    return kickable.BreachSuccessRoll(player.Position) ? Marker.Boot : Marker.OtherSideDot;
            }
            return _switchedDoors.Contains(door.Id) ? Marker.SwitchDot : Marker.None;
        }

        private static string? KeyName(WorldInteractiveObject door)
        {
            if (!TakesKey(door)) return null;

            // The game returns the text it was given when it has no name for the key.
            string nameId = door.KeyId + " Name";
            string name = nameId.Localized();
            return name == nameId ? null : name;
        }

        private static HashSet<string> KeysIn(Inventory inventory, EPlayerItems place)
        {
            var items = new Il2CppSystem.Collections.Generic.List<Item>();
            inventory.GetPlayerItemsNonAlloc(items, place);

            var keys = new HashSet<string>();
            foreach (var item in items)
            {
                string? keyId = item.GetItemComponent<KeyComponent>()?.Template.KeyId;
                if (!string.IsNullOrEmpty(keyId)) keys.Add(keyId);
            }
            return keys;
        }

        private static bool HasKeyFor(WorldInteractiveObject door, HashSet<string> keys)
        {
            // A keycard door can accept more than one card.
            var extraKeys = door.TryCast<KeycardDoor>()?._additionalKeys;
            return keys.Contains(door.KeyId) || (extraKeys != null && extraKeys.Any(keys.Contains));
        }
    }
}
