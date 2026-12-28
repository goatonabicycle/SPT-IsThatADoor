using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace IsThatADoor
{
    internal enum FakeDoorIcon { X, Dash }

    [BepInPlugin("goatonabicycle.IsThatADoor", "goatonabicycle-IsThatADoor", "1.1.0")]
    public class Plugin : BasePlugin
    {
        internal static ConfigEntry<bool> ShowMarkers = null!;
        internal static ConfigEntry<bool> MarkDoors = null!;
        internal static ConfigEntry<bool> MarkFakeDoors = null!;
        internal static ConfigEntry<bool> MarkOpenDoors = null!;
        internal static ConfigEntry<bool> ShowKeyNames = null!;
        internal static ConfigEntry<bool> MarkContainers = null!;
        internal static ConfigEntry<bool> MarkJackets = null!;
        internal static ConfigEntry<int> MaxDistance = null!;
        internal static ConfigEntry<int> DotSize = null!;
        internal static ConfigEntry<Color> DotColor = null!;
        internal static ConfigEntry<Color> KeyDotColor = null!;
        internal static ConfigEntry<Color> BootColor = null!;
        internal static ConfigEntry<Color> OtherSideDotColor = null!;
        internal static ConfigEntry<Color> SwitchDotColor = null!;
        internal static ConfigEntry<FakeDoorIcon> FakeDoorIcon = null!;
        internal static ConfigEntry<Color> FakeDoorColor = null!;
        internal static ConfigEntry<int> LockSize = null!;
        internal static ConfigEntry<int> BootSize = null!;
        internal static ConfigEntry<int> FakeDoorSize = null!;
        internal static ConfigEntry<int> KeyNameSize = null!;
        internal static ConfigEntry<Color> LockColor = null!;
        internal static ConfigEntry<Color> StashLockColor = null!;

        public override void Load()
        {
            ShowMarkers = Config.Bind("1. General", "Show Door Markers", true, new ConfigDescription(
                "White dot: it opens, or it is a jacket you can search. Green dot: you have the key. Yellow boot: kick it open. Red dot: it only kicks open from the other side. " +
                "Cyan dot: a switch opens it. White lock: you don't own the key. Orange lock: the key is in your stash.",
                null, new ConfigurationManagerAttributes { Order = 1 }));
            MarkDoors = Config.Bind("1. General", "Mark Doors", true,
                "Mark the doors that work, and show their key names.");
            MarkFakeDoors = Config.Bind("1. General", "Mark Fake Doors", false,
                "Show an X or a dash on doors that are not doors.");
            MarkOpenDoors = Config.Bind("1. General", "Mark Open Doors", false,
                "Also show the dot on doors that are already open.");
            ShowKeyNames = Config.Bind("1. General", "Show Key Names", true,
                "Show in small text which key the door you face takes, also when it is already unlocked or open.");
            MarkContainers = Config.Bind("1. General", "Mark Safes And Car Trunks", true,
                "Also mark safes, car trunks and other containers that take a key.");
            MarkJackets = Config.Bind("1. General", "Mark Jackets", true,
                "Is that a jacket? Also show the dot on hanging jackets that you can search.");
            MaxDistance = Config.Bind("1. General", "Marker Distance", 20,
                new ConfigDescription("How close a door must be to get a marker, in metres.", new AcceptableValueRange<int>(5, 50)));

            var sizeRange = new AcceptableValueRange<int>(2, 40);
            DotSize = Config.Bind("2. Look", "Dot Size", 7,
                new ConfigDescription("Pixels on a 1080p screen. Grows with the resolution.", sizeRange));
            DotColor = Config.Bind("2. Look", "Dot Color", Color.white, "Color of the dot.");
            KeyDotColor = Config.Bind("2. Look", "Key Dot Color", Color.green,
                "Color of the dot on locked doors that you have the key for.");
            BootColor = Config.Bind("2. Look", "Boot Color", Color.yellow,
                "Color of the boot on doors that take no key, but that you can kick open from where you stand.");
            OtherSideDotColor = Config.Bind("2. Look", "Other Side Dot Color", Color.red,
                "Color of the dot on doors that you can only kick open from the other side.");
            SwitchDotColor = Config.Bind("2. Look", "Switch Dot Color", Color.cyan,
                "Color of the dot on doors that a switch somewhere else opens.");
            FakeDoorIcon = Config.Bind("2. Look", "Fake Door Icon", IsThatADoor.FakeDoorIcon.X,
                "What to show on doors that are not doors.");
            FakeDoorColor = Config.Bind("2. Look", "Fake Door Color", Color.red,
                "Color of the X or dash on doors that are not doors.");
            LockSize = Config.Bind("2. Look", "Lock Size", 14,
                new ConfigDescription("Size of the lock. Pixels on a 1080p screen. Grows with the resolution.", sizeRange));
            BootSize = Config.Bind("2. Look", "Boot Size", 14,
                new ConfigDescription("Size of the boot. Pixels on a 1080p screen. Grows with the resolution.", sizeRange));
            FakeDoorSize = Config.Bind("2. Look", "Fake Door Size", 14,
                new ConfigDescription("Size of the X or dash on doors that are not doors. Pixels on a 1080p screen. Grows with the resolution.", sizeRange));
            KeyNameSize = Config.Bind("2. Look", "Key Name Size", 10,
                new ConfigDescription("Size of the key name text. Pixels on a 1080p screen. Grows with the resolution.", sizeRange));
            LockColor = Config.Bind("2. Look", "Lock Color", Color.white, "Color of the lock.");
            StashLockColor = Config.Bind("2. Look", "Stash Lock Color", new Color(1f, 0.6f, 0f),
                "Color of the lock when the key is in your stash.");

            AddComponent<DoorMarkers>();
        }
    }

    // The F12 menu finds this class by its name. It sorts settings by highest Order first, then by name.
    internal sealed class ConfigurationManagerAttributes
    {
        public int? Order;
    }
}
