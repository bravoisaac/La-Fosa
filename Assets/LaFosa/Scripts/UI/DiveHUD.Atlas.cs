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
            FocusLayer(-1);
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

        static readonly string[] AtlasNames = {
            "Costa del Umbral", "Jardines Sumergidos", "Catedral de las Mareas",
            "Bosque de Luz", "Archivo Hundido", "Fractura Termal", "Corazón de la Fosa"
        };
        // The artwork is schematic. Interpolate within each illustrated layer.
        static readonly float[] LayerEdges = { 160, 255, 425, 620, 780, 955, 1140, 1450 };
        static readonly Rect AtlasView = new Rect(460, 12, 1128, 876);
        int selectedLayer = -1;

        internal int AtlasLayer(float depth) => depth <= .15f ? 0 : Mathf.Min(6, 1 + session.Config.PressureLevel(depth));
        float LayerDepth(int i) => i < 2 ? 0 : i >= 7 ? DeepTrenchProfile.BottomDepth : session.Config.pressureBands[i - 2].depth;

        internal void FocusLayer(int layer)
        {
            selectedLayer = layer;
            atlasZoom = layer < 0 ? 1 : 2.35f;
            atlasOffset = layer < 0 ? Vector2.zero : new Vector2(0,
                (.5f - (LayerEdges[layer] + LayerEdges[layer + 1]) / 3072f) * AtlasView.height * atlasZoom);
        }

        void ZoomAtlas(float factor, Vector2 anchor)
        {
            float next = Mathf.Clamp(atlasZoom * factor, 1, 4);
            atlasOffset += (anchor - AtlasView.center - atlasOffset) * (1 - next / atlasZoom);
            atlasZoom = next;
            selectedLayer = -1;
        }

        void DrawAtlas()
        {
            DimWorld(new Color(.012f, .043f, .061f, .99f));
            var d = session.Diver;
            int current = AtlasLayer(d.Depth);
            float air = Mathf.Clamp01(d.Oxygen / Mathf.Max(1, d.MaxOxygen));
            Panel(22, 22, 420, 856);
            Text("L A   F O S A     /     A T L A S", 46, 40, 370, 26, 15, Gold);
            Text($"{d.Depth:0.0} m", 44, 69, 182, 54, 36, Color.white);
            Text($"AIRE   {air:P0}", 236, 74, 180, 28, 17, Mint, TextAnchor.MiddleRight);
            Bar(242, 108, 172, 6, air, d.NeedsAirReturn ? Gold : Mint);
            Text($"Límite del equipo   {d.SafeDepth:0} m", 46, 131, 370, 27, 17, Muted);
            Text(d.NeedsAirReturn ? "Regresa a la superficie" : $"Consumo por presión   ×{d.PressureOxygenMultiplier:0.##}", 46, 158, 370, 28, 17, d.NeedsAirReturn ? Gold : Mint);
            if (Button("CENTRAR EN MI NIVEL", 46, 197, 370, 42)) FocusLayer(current);
            Text("TRAMOS ORIENTATIVOS", 46, 257, 370, 24, 14, Gold);
            for (int i = 0; i < AtlasNames.Length; i++)
            {
                float y = 290 + i * 53;
                var row = new Rect(46, y, 370, 48);
                bool hover = row.Contains(Event.current.mousePosition);
                RectColor(46, y, 370, 48, hover || selectedLayer == i ? new Color(.13f,.32f,.35f) : new Color(.06f,.15f,.19f));
                if (i == current) RectColor(46, y, 4, 48, Mint);
                Text($"0{i+1}", 56, y, 32, 48, 15, Gold, TextAnchor.MiddleLeft);
                Text(AtlasNames[i], 90, y, 215, 48, 17, current == i ? Mint : Color.white, TextAnchor.MiddleLeft);
                Text(i == 0 ? "Superficie" : $"{LayerDepth(i):0}–{LayerDepth(i+1):0} m", 302, y, 104, 48, 15, Muted, TextAnchor.MiddleRight);
                if (GUI.Button(row, GUIContent.none, GUIStyle.none)) FocusLayer(i);
            }
            if (Button("-", 46, 681, 60, 42)) ZoomAtlas(.75f, AtlasView.center);
            if (Button($"VER TODO    {atlasZoom:0.0}×", 114, 681, 234, 42)) FocusLayer(-1);
            if (Button("+", 356, 681, 60, 42)) ZoomAtlas(1.333f, AtlasView.center);
            Text("Rueda para ampliar · Arrastra para mover\nDoble clic para ampliar o ver todo", 46, 736, 370, 60, 16, Muted, TextAnchor.MiddleCenter);
            if (Button("VOLVER    [M / ESC]", 46, 812, 370, 44)) session.ToggleAtlas();
            if (!atlas)
            {
                Text("No se pudo cargar el atlas.", 730, 420, 600, 50, 24, Gold);
                return;
            }

            var view = AtlasView;
            var e = Event.current;
            if (view.Contains(e.mousePosition))
            {
                if (e.type == EventType.ScrollWheel)
                {
                    ZoomAtlas(Mathf.Pow(1.1f, -e.delta.y), e.mousePosition);
                    e.Use();
                }
                if (e.type == EventType.MouseDown && e.button == 0 && e.clickCount == 2)
                {
                    if (atlasZoom > 1) FocusLayer(-1);
                    else ZoomAtlas(2.5f, e.mousePosition);
                    e.Use();
                }
                if (e.type == EventType.MouseDrag && e.button == 0)
                {
                    selectedLayer = -1;
                    atlasOffset += e.delta;
                    e.Use();
                }
            }
            float h = view.height * atlasZoom, w = h * atlas.width / atlas.height;
            float dx = Mathf.Max(0, (w - view.width) / 2), dy = (h - view.height) / 2;
            atlasOffset.x = Mathf.Clamp(atlasOffset.x, -dx, dx);
            atlasOffset.y = Mathf.Clamp(atlasOffset.y, -dy, dy);
            GUI.BeginGroup(view);
            var map = new Rect((view.width - w) / 2 + atlasOffset.x, atlasOffset.y - dy, w, h);
            GUI.DrawTexture(map, atlas);
            float t = current == 0 ? .5f : Mathf.InverseLerp(LayerDepth(current), LayerDepth(current+1), d.Depth);
            float level = map.y + h * Mathf.Lerp(LayerEdges[current], LayerEdges[current+1], t) / 1536f;
            if (level >= 0 && level <= view.height)
            {
                float end = Mathf.Min(view.width, map.xMax);
                float x = Mathf.Min(end + 8, view.width - 114);
                float y = Mathf.Clamp(level - 18, 0, view.height - 36);
                RectColor(x - 36, level - 2, 36, 4, Ink);
                RectColor(x - 36, level - 1, 36, 2, Mint);
                RectColor(x, y, 114, 36, Ink);
                RectColor(x, y, 3, 36, Mint);
                Text($"{d.Depth:0.0} m", x, y, 114, 36, 18, Mint, TextAnchor.MiddleCenter);
            }
            GUI.EndGroup();
        }
    }
}
