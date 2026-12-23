using UnityEngine;

namespace LaFosa
{
    public sealed partial class DiveHUD
    {
        Texture2D atlas;
        float atlasZoom = 1;
        Vector2 atlasOffset;

        internal bool AtlasReady => atlas && atlas.width > 2 && atlas.height > 2;
        bool atlasLoaded;
        void OnDestroy() { if (atlas) Destroy(atlas); }

        internal void LoadAtlas()
        {
            if (!atlasLoaded)
            {
                atlasLoaded = true;
                var path = System.IO.Path.Combine(Application.streamingAssetsPath, "AtlasFosa.png");
                if (System.IO.File.Exists(path))
                {
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                    if (texture.LoadImage(System.IO.File.ReadAllBytes(path), true)) atlas = texture;
                    else Destroy(texture);
                }
            }
        }

        void DrawAtlas()
        {
            DimWorld(new Color(.01f, .035f, .05f, .97f));
            Panel(1190, 270, 360, 360);
            Text("ATLAS DE EXPLORACIÓN", 1215, 295, 320, 36, 23, Gold);
            Text($"Profundidad actual   {session.Diver.Depth:0} m", 1215, 345, 320, 32, 18, Mint);
            Text("Usa la rueda para ampliar y arrastra el mapa para desplazarte.", 1215, 390, 310, 65, 17, Muted);
            if (Button("−", 1215, 470, 70, 44)) atlasZoom /= 1.4f;
            if (Button("VER TODO", 1295, 470, 150, 44)) atlasZoom = 1;
            if (Button("+", 1455, 470, 70, 44)) atlasZoom *= 1.4f;
            if (Button("VOLVER   [M / ESC]", 1215, 550, 310, 50)) session.ToggleAtlas();
            if (!atlas)
            {
                Text("No se pudo cargar el atlas.", 300, 420, 600, 50, 24, Gold);
                return;
            }

            var view = new Rect(20, 12, 1140, 876);
            var e = Event.current;
            if (view.Contains(e.mousePosition))
            {
                if (e.type == EventType.ScrollWheel)
                {
                    float next = Mathf.Clamp(atlasZoom * Mathf.Pow(1.1f, -e.delta.y), 1, 4);
                    atlasOffset += (e.mousePosition - view.center - atlasOffset) * (1 - next / atlasZoom);
                    atlasZoom = next;
                    e.Use();
                }
                if (e.type == EventType.MouseDrag && e.button == 0)
                {
                    atlasOffset += e.delta;
                    e.Use();
                }
            }
            atlasZoom = Mathf.Clamp(atlasZoom, 1, 4);
            float h = view.height * atlasZoom, w = h * 2 / 3;
            float dx = Mathf.Max(0, (w - view.width) / 2), dy = (h - view.height) / 2;
            atlasOffset.x = Mathf.Clamp(atlasOffset.x, -dx, dx);
            atlasOffset.y = Mathf.Clamp(atlasOffset.y, -dy, dy);
            GUI.BeginGroup(view);
            GUI.DrawTexture(new Rect((view.width - w) / 2 + atlasOffset.x, atlasOffset.y - dy, w, h), atlas);
            GUI.EndGroup();
        }
    }
}
