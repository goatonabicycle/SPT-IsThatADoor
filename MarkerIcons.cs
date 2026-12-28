using UnityEngine;

namespace IsThatADoor
{
    // Draws the dot, the lock, the boot, the X or dash and the key name on screen, at a position in the world.
    internal static class MarkerIcons
    {
        private static readonly string[] DotPixels =
        {
            ".....######.....",
            "...##########...",
            "..############..",
            ".##############.",
            ".##############.",
            "################",
            "################",
            "################",
            "################",
            "################",
            "################",
            ".##############.",
            ".##############.",
            "..############..",
            "...##########...",
            ".....######.....",
        };

        private static readonly string[] LockPixels =
        {
            "................",
            ".....######.....",
            "....########....",
            "...###....###...",
            "...##......##...",
            "...##......##...",
            "...##......##...",
            "..############..",
            "..############..",
            "..############..",
            "..############..",
            "..############..",
            "..############..",
            "..############..",
            "..############..",
            "................",
        };

        private static readonly string[] BootPixels =
        {
            "................",
            "...#######......",
            "...#######......",
            "...#######......",
            "...#######......",
            "...#######......",
            "...#######......",
            "...########.....",
            "...##########...",
            "...############.",
            "...#############",
            "...#############",
            "................",
            "...#############",
            "...#####..######",
            "................",
        };

        private static readonly string[] CrossPixels =
        {
            "................",
            ".###........###.",
            ".####......####.",
            ".#####....#####.",
            "..#####..#####..",
            "...##########...",
            "....########....",
            ".....######.....",
            ".....######.....",
            "....########....",
            "...##########...",
            "..#####..#####..",
            ".#####....#####.",
            ".####......####.",
            ".###........###.",
            "................",
        };

        private static readonly string[] DashPixels =
        {
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
            ".##############.",
            ".##############.",
            ".##############.",
            ".##############.",
            "................",
            "................",
            "................",
            "................",
            "................",
            "................",
        };

        private static Texture2D? _dot;
        private static Texture2D? _lock;
        private static Texture2D? _boot;
        private static Texture2D? _cross;
        private static Texture2D? _dash;
        private static GUIStyle? _textStyle;

        public static void Draw(Marker marker, Camera camera, Vector3 worldPosition)
        {
            if (marker == Marker.None || !ToScreen(camera, worldPosition, out var point, out float alpha)) return;

            if (_dot == null) _dot = MakeTexture(DotPixels);
            if (_lock == null) _lock = MakeTexture(LockPixels);
            if (_boot == null) _boot = MakeTexture(BootPixels);
            if (_cross == null) _cross = MakeTexture(CrossPixels);
            if (_dash == null) _dash = MakeTexture(DashPixels);

            var icon = marker switch
            {
                Marker.Lock or Marker.StashLock => _lock,
                Marker.Boot => _boot,
                Marker.FakeDoor => Plugin.FakeDoorIcon.Value == FakeDoorIcon.Dash ? _dash : _cross,
                _ => _dot,
            };
            var sizeSetting = marker switch
            {
                Marker.Lock or Marker.StashLock => Plugin.LockSize,
                Marker.Boot => Plugin.BootSize,
                Marker.FakeDoor => Plugin.FakeDoorSize,
                _ => Plugin.DotSize,
            };
            float size = sizeSetting.Value * Screen.height / 1080f;

            var color = marker switch
            {
                Marker.Lock => Plugin.LockColor.Value,
                Marker.StashLock => Plugin.StashLockColor.Value,
                Marker.KeyDot => Plugin.KeyDotColor.Value,
                Marker.Boot => Plugin.BootColor.Value,
                Marker.OtherSideDot => Plugin.OtherSideDotColor.Value,
                Marker.SwitchDot => Plugin.SwitchDotColor.Value,
                Marker.FakeDoor => Plugin.FakeDoorColor.Value,
                _ => Plugin.DotColor.Value,
            };
            color.a *= alpha;

            GUI.color = color;
            GUI.DrawTexture(new Rect(point.x - size / 2f, point.y - size / 2f, size, size), icon);
            GUI.color = Color.white;
        }

        public static void DrawKeyName(string keyName, Camera camera, Vector3 worldPosition)
        {
            if (!ToScreen(camera, worldPosition, out var point, out float alpha)) return;

            _textStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, wordWrap = false };
            _textStyle.fontSize = Mathf.RoundToInt(Plugin.KeyNameSize.Value * Screen.height / 1080f);

            // Under the lock, so the two never overlap.
            float top = point.y + Plugin.LockSize.Value * Screen.height / 1080f / 2f;
            var area = new Rect(point.x - 300f, top, 600f, _textStyle.fontSize * 2f);

            // A black copy behind the text keeps it readable on bright walls.
            GUI.color = new Color(0f, 0f, 0f, alpha);
            GUI.Label(new Rect(area.x + 1f, area.y + 1f, area.width, area.height), keyName, _textStyle);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.Label(area, keyName, _textStyle);
            GUI.color = Color.white;
        }

        private static bool ToScreen(Camera camera, Vector3 worldPosition, out Vector2 point, out float alpha)
        {
            // Viewport coordinates run from 0 to 1, so they fit any render resolution.
            var viewport = camera.WorldToViewportPoint(worldPosition);
            point = new Vector2(viewport.x * Screen.width, (1f - viewport.y) * Screen.height);

            // Far markers are fainter.
            alpha = Mathf.Lerp(1f, 0.3f, viewport.z / Plugin.MaxDistance.Value);

            bool inFrontOfCamera = viewport.z > 0f;
            return inFrontOfCamera;
        }

        private static Texture2D MakeTexture(string[] rows)
        {
            int size = rows.Length;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            for (int row = 0; row < size; row++)
            for (int column = 0; column < size; column++)
            {
                // Unity counts texture rows from the bottom.
                bool filled = rows[row][column] == '#';
                texture.SetPixel(column, size - 1 - row, filled ? Color.white : new Color(1f, 1f, 1f, 0f));
            }
            texture.Apply();
            return texture;
        }
    }
}
