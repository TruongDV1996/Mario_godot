using Godot;

namespace MarioGame;

public partial class CartoonBackdrop : Node2D
{
    public enum BackdropTheme
    {
        Day,
        Night,
        Sunset
    }

    [Export] public BackdropTheme Theme { get; set; } = BackdropTheme.Day;

    public override void _Ready()
    {
        ZIndex = -10;

        Parallax2D skyLayer = new()
        {
            ScrollScale = Vector2.Zero,
            RepeatSize = new Vector2(640.0f, 0.0f)
        };
        skyLayer.AddChild(new SkyDrawer(Theme));
        AddChild(skyLayer);

        Parallax2D farLayer = new()
        {
            ScrollScale = new Vector2(0.15f, 0.0f),
            RepeatSize = new Vector2(640.0f, 0.0f)
        };
        farLayer.AddChild(new FarMountainDrawer(Theme));
        AddChild(farLayer);

        Parallax2D nearLayer = new()
        {
            ScrollScale = new Vector2(0.32f, 0.0f),
            RepeatSize = new Vector2(640.0f, 0.0f)
        };
        nearLayer.AddChild(new NearMountainDrawer(Theme));
        AddChild(nearLayer);
    }

    private partial class SkyDrawer(BackdropTheme theme) : Node2D
    {
        public override void _Draw()
        {
            Color topColor;
            Color bottomColor;
            Color bandColor;
            Color sparkleColor;

            switch (theme)
            {
                case BackdropTheme.Night:
                    topColor = new Color("0F172A");
                    bottomColor = new Color("1E3A5F");
                    bandColor = new Color("254773");
                    sparkleColor = new Color("E2E8F0");
                    break;
                case BackdropTheme.Sunset:
                    topColor = new Color("D9534F");
                    bottomColor = new Color("F6AE65");
                    bandColor = new Color("F9C784");
                    sparkleColor = new Color("FFF3D6");
                    break;
                default:
                    topColor = new Color("66C7F4");
                    bottomColor = new Color("B2EAFF");
                    bandColor = new Color("8EDDFF");
                    sparkleColor = new Color("FFFFFF");
                    break;
            }

            DrawRect(new Rect2(0, 0, 640, 140), topColor);
            DrawRect(new Rect2(0, 140, 640, 110), bandColor);
            DrawRect(new Rect2(0, 250, 640, 130), bottomColor);

            Vector2[] ribbon =
            [
                new Vector2(0, 70),
                new Vector2(220, 40),
                new Vector2(460, 85),
                new Vector2(640, 55),
                new Vector2(640, 95),
                new Vector2(450, 120),
                new Vector2(210, 78),
                new Vector2(0, 105)
            ];
            DrawColoredPolygon(ribbon, new Color(bandColor, 0.55f));

            DrawSparkle(new Vector2(76, 86), 5.0f, sparkleColor);
            DrawSparkle(new Vector2(290, 135), 6.0f, sparkleColor);
            DrawSparkle(new Vector2(495, 72), 5.0f, sparkleColor);
            DrawSparkle(new Vector2(585, 142), 4.0f, sparkleColor);
        }

        private void DrawSparkle(Vector2 center, float size, Color color)
        {
            DrawLine(center + new Vector2(-size, 0), center + new Vector2(size, 0), color, 1.5f);
            DrawLine(center + new Vector2(0, -size), center + new Vector2(0, size), color, 1.5f);
        }
    }

    private partial class FarMountainDrawer(BackdropTheme theme) : Node2D
    {
        public override void _Draw()
        {
            Color mountainColor = theme switch
            {
                BackdropTheme.Night => new Color("1D3557"),
                BackdropTheme.Sunset => new Color("B55449"),
                _ => new Color("4FA9C6")
            };

            Color cloudColor = theme switch
            {
                BackdropTheme.Night => new Color("CBD5E1"),
                BackdropTheme.Sunset => new Color("FFE5CC"),
                _ => Colors.White
            };

            Color cloudShadow = theme switch
            {
                BackdropTheme.Night => new Color("94A3B8"),
                BackdropTheme.Sunset => new Color("F3B68D"),
                _ => new Color("D7F1FA")
            };

            Vector2[] farRidge =
            [
                new Vector2(0, 360),
                new Vector2(0, 210),
                new Vector2(70, 170),
                new Vector2(150, 200),
                new Vector2(240, 150),
                new Vector2(330, 195),
                new Vector2(420, 165),
                new Vector2(520, 205),
                new Vector2(600, 175),
                new Vector2(640, 210),
                new Vector2(640, 360)
            ];
            DrawColoredPolygon(farRidge, mountainColor);

            DrawCloud(new Vector2(95, 58), 1.0f, cloudColor, cloudShadow);
            DrawCloud(new Vector2(265, 92), 0.78f, cloudColor, cloudShadow);
            DrawCloud(new Vector2(440, 52), 0.92f, cloudColor, cloudShadow);
            DrawCloud(new Vector2(590, 84), 0.85f, cloudColor, cloudShadow);
        }

        private void DrawCloud(Vector2 pos, float scale, Color fill, Color shadow)
        {
            DrawCircle(pos + new Vector2(-18, 4) * scale, 12 * scale, shadow);
            DrawCircle(pos + new Vector2(18, 4) * scale, 12 * scale, shadow);
            DrawCircle(pos + new Vector2(0, 2) * scale, 16 * scale, shadow);

            DrawCircle(pos + new Vector2(-18, 1) * scale, 12 * scale, fill);
            DrawCircle(pos + new Vector2(18, 1) * scale, 12 * scale, fill);
            DrawCircle(pos + new Vector2(0, -3) * scale, 16 * scale, fill);
            DrawRect(new Rect2(pos + new Vector2(-18, -3) * scale, new Vector2(36, 16) * scale), fill);
        }
    }

    private partial class NearMountainDrawer(BackdropTheme theme) : Node2D
    {
        public override void _Draw()
        {
            Color nearColor = theme switch
            {
                BackdropTheme.Night => new Color("152842"),
                BackdropTheme.Sunset => new Color("8F3E40"),
                _ => new Color("388CA8")
            };

            Vector2[] nearRidge =
            [
                new Vector2(0, 360),
                new Vector2(0, 245),
                new Vector2(90, 205),
                new Vector2(180, 238),
                new Vector2(280, 198),
                new Vector2(375, 242),
                new Vector2(475, 202),
                new Vector2(565, 236),
                new Vector2(640, 245),
                new Vector2(640, 360)
            ];
            DrawColoredPolygon(nearRidge, nearColor);
        }
    }
}
