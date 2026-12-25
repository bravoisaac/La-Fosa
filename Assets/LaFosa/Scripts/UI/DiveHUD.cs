using UnityEngine;

namespace LaFosa
{
    public sealed partial class DiveHUD : MonoBehaviour
    {
        public GameSession session;
        public HarpoonGun harpoon;
        static readonly Color Ink = new Color(.025f, .075f, .1f, .93f);
        static readonly Color Mint = new Color(.45f, .93f, .79f);
        static readonly Color Muted = new Color(.75f, .84f, .85f);
        static readonly Color Gold = new Color(1, .73f, .39f);
        GUIStyle style;
        bool showControls = true;
        bool confirmNewGame;
        void OnGUI()
        {
            if (session == null || session.Diver == null) return;
            var previousMatrix = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1600f, Screen.height / 900f);
            var offset = new Vector3((Screen.width - 1600 * scale) * .5f, (Screen.height - 900 * scale) * .5f, 0);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
            if (style == null) style = new GUIStyle(GUI.skin.label) { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), wordWrap = true, richText = false };
            try { DrawHud(scale, offset); }
            finally { GUI.matrix = previousMatrix; }
        }
        void DrawHud(float scale, Vector3 offset)
        {
            if (session.Intro) { Intro(); return; }
            if (session.AtlasOpen) { DrawAtlas(); return; }
            var diver = session.Diver;
            Panel(30, 28, 270, 82);
            Text("L A  F O S A", 50, 38, 260, 36, 29, Color.white);
            Text("CALETA BRUMA   /   CHILE", 52, 78, 240, 22, 12, Mint);
            string zone = "COSTA DEL PACÍFICO";
            foreach (var entry in session.Config.zones) if (diver.Depth >= entry.startsAtDepth) zone = entry.displayName.ToUpperInvariant();
            if(diver.Depth>=88) zone=AtlasNames[AtlasLayer(diver.Depth)].ToUpperInvariant();
            Panel(1260, 28, 310, 82);
            Text(zone, 1282, 40, 270, 28, 16, Mint);
            string routeHint=diver.Underwater ? "INMERSIÓN EN CURSO" : "SUPERFICIE · AIRE LIBRE";
            if(diver.Depth>=88)
            {
                bool up=diver.NeedsAirReturn || Input.GetKey(KeyCode.Space);
                int section=AtlasLayer(diver.Depth)-1;
                float turn=DeepTrenchProfile.CrossingStart(section);
                bool inShaft=up ? diver.Depth>turn+22 : diver.Depth<turn-2;
                int targetIndex=(up!=inShaft)?section:section+1;
                float target=DeepTrenchProfile.Exits[targetIndex];
                Vector3 pos=diver.View.transform.position;
                Vector2 delta=new Vector2(target-pos.x,DeepTrenchProfile.Axis.y-pos.z);
                string heading=Mathf.Abs(delta.x)>Mathf.Abs(delta.y)?(delta.x>0?"ESTE":"OESTE"):(delta.y>0?"NORTE":"SUR");
                routeHint=diver.Depth>=1094 && !up ? "CORAZÓN DE LA FOSA" :
                    delta.magnitude<6 ? (up?"SUBE · ESPACIO":"BAJA · C / CTRL") :
                    (up?"ASCENSO":section==5?"CORAZÓN":"BAJADA")+"  /  "+heading+"  "+Mathf.RoundToInt(delta.magnitude)+" m";
            }
            Text(routeHint,1282,76,270,20,13,Muted);
            Text("N   ·   NE   ·   E   ·   SE   ·   S   ·   SO   ·   O   ·   NO", 550, 34, 500, 25, 12, Muted, TextAnchor.MiddleCenter);
            Text(Mathf.RoundToInt(diver.transform.eulerAngles.y).ToString("000") + "°", 740, 65, 120, 30, 21, Color.white, TextAnchor.MiddleCenter);

            var objective = session.ExpeditionObjective();
            float hintHeight = Mathf.Max(102, TextHeight(objective.Hint, 270, 16));
            float notebookBottom = 242 + hintHeight + 14;
            Panel(30, 137, 315, notebookBottom - 137);
            Text("CUADERNO · ZONAS " + session.DiscoveredZoneCount + "/" + session.Config.zones.Length, 50, 153, 280, 22, 12, Gold);
            Text(objective.Title, 50, 184, 275, 55, 20, Color.white);
            Text(objective.Hint, 50, 242, 270, hintHeight, 16, Muted);
            float pocketY = notebookBottom + 18;
            Panel(30, pocketY, 315, 94);
            Text("BOLSILLO   $" + session.Economy.Money, 50, pocketY + 12, 275, 30, 22, Gold);
            Text("PESCA PARA VENDER   $" + session.Economy.SaleValue + "\nMejoras: " + session.CraftedUpgrades + " / " + session.Config.zones.Length, 50, pocketY + 48, 270, 40, 14, Muted);

            Panel(30, 680, 345, 190);
            Text("O₂", 50, 693, 50, 35, 25, Mint);
            Text(Mathf.CeilToInt(diver.Oxygen) + " / " + Mathf.CeilToInt(diver.MaxOxygen) + " u", 215, 702, 140, 25, 16, Color.white, TextAnchor.MiddleRight);
            bool needsAir = diver.NeedsAirReturn;
            Bar(50, 739, 305, 7, diver.Oxygen / diver.MaxOxygen, needsAir ? Gold : Mint);
            float airRate = diver.CurrentAirConsumption;
            int seconds = airRate > 0 ? Mathf.FloorToInt(diver.Oxygen / airRate) : 0;
            string duration = airRate > 0
                ? "~" + (seconds / 60) + ":" + (seconds % 60).ToString("00") + " AL RITMO ACTUAL · " + airRate.ToString("0.##") + " u/s"
                : diver.Oxygen < diver.MaxOxygen ? "SUPERFICIE · RECUPERANDO AIRE" : "SUPERFICIE · RESERVA COMPLETA";
            if (session.DeveloperMode && session.DeveloperInfiniteAir) duration = "DEVELOP · AIRE Y SALUD FIJOS";
            Text(duration, 50, 759, 305, 38, 13, needsAir ? Gold : Mint);
            Text("SALUD  " + Mathf.CeilToInt(diver.Health) + "%", 50, 807, 160, 24, 13, Muted);
            Text("MOCHILA  " + diver.Inventory.Stacks.Count + "/" + diver.Inventory.capacity, 210, 807, 145, 24, 13, Muted, TextAnchor.MiddleRight);
            Text("REGRESO ~" + Mathf.CeilToInt(diver.ReturnAirReserve) + " u · TAB mochila", 50, 839, 305, 20, 12, Mint);
            Panel(1240, 680, 330, 190);
            Text(diver.Depth.ToString("0.0") + " m", 1260, 690, 280, 48, 38, Color.white, TextAnchor.MiddleRight);
            Text("LÍMITE DEL EQUIPO   " + diver.SafeDepth + " m", 1260, 747, 280, 24, 13, diver.Depth > diver.SafeDepth ? Gold : Muted, TextAnchor.MiddleRight);
            Text("PRESIÓN N" + diver.PressureLevel + " · SIN ACELERAR ×" + diver.PressureOxygenMultiplier.ToString("0.##"), 1260, 773, 280, 20, 12, Mint, TextAnchor.MiddleRight);
            string nextPressure = "ÚLTIMO NIVEL DE PRESIÓN";
            if (session.Config.pressureBands != null)
                foreach (var band in session.Config.pressureBands)
                    if (band.depth > diver.Depth)
                    {
                        nextPressure = "PRÓXIMO UMBRAL  " + band.depth.ToString("0") + " m · FALTAN " + Mathf.CeilToInt(band.depth - diver.Depth) + " m";
                        break;
                    }
            Text(nextPressure, 1260, 797, 280, 30, 12, Muted, TextAnchor.MiddleRight);
            Text(harpoon.ToolName + (harpoon.ReadyIn > 0 ? " · RECARGANDO" : " · LISTO"), 1260, 833, 280, 24, 13, Mint, TextAnchor.MiddleRight);
            if (!session.Blocked)
            {
                RectColor(798, 440, 4, 4, Color.white);
                if (diver.Riding != null)
                {
                    Panel(540, 705, 520, 90);
                    Text(diver.Riding.DisplayName + " · WASD conducir · E desembarcar", 550, 731, 500, 28, 16, Mint, TextAnchor.MiddleCenter);
                    if (diver.Riding.kind == GearKind.Boat)
                        Text(diver.Riding.MooringHint + " · B preparar", 550, 765, 500, 24, 14, Gold, TextAnchor.MiddleCenter);
                }
                if (diver.Target != null)
                {
                    Panel(510, 500, 580, 76);
                    Text("[ E ]   " + diver.Target.Prompt, 530, 510, 540, 56, 17, Color.white, TextAnchor.MiddleCenter);
                }
                if (needsAir)
                {
                    Panel(460, 620, 680, 74);
                    Text(diver.Depth > diver.SafeDepth ? "PROFUNDIDAD EXCESIVA · AIRE ×" + diver.PressureOxygenMultiplier.ToString("0.#") : "OXÍGENO BAJO · RECUPERA AIRE", 480, 630, 640, 26, 20, Gold, TextAnchor.MiddleCenter);
                    Text("Sigue las balizas · ESPACIO asciende · R te rescata", 480, 660, 640, 24, 15, Color.white, TextAnchor.MiddleCenter);
                }
                if (diver.Target == null && diver.ObservedFish != null && diver.ObservedFish.Available)
                {
                    var fish = diver.ObservedFish;
                    Panel(510, 500, 580, 94);
                    Text(fish.item.displayName + " · $" + fish.item.salePrice, 530, 508, 540, 28, 19, Color.white, TextAnchor.MiddleCenter);
                    Text(fish.species != null ? fish.species.scientificName : "CLIC para pescar", 530, 538, 540, 25, 13, Mint, TextAnchor.MiddleCenter);
                    float distance = Vector3.Distance(diver.View.transform.position, fish.transform.position);
                    Text(distance.ToString("0.0") + " m · " + (distance <= harpoon.EffectiveRange ? "CLIC para capturar" : "Acércate") + " · Alcance " + harpoon.EffectiveRange.ToString("0.#") + " m", 530, 566, 540, 22, 13, Gold, TextAnchor.MiddleCenter);
                }
                if (showControls)
                {
                    Panel(395, 810, 810, 65);
                    Text("1 MANOS   2 TRIDENTE   3 ARPÓN   4 RED   5 BALLESTA", 410, 819, 780, 22, 14, Mint, TextAnchor.MiddleCenter);
                    Text(harpoon.SelectedTool == 4 ? "CLIC disparar · mantener CLIC DERECHO: mira · 60 m · recarga 2 s" : "CLIC pescar   E interactuar   TAB mochila   M mapa   R rescate   F2 Develop", 410, 846, 780, 22, 14, Muted, TextAnchor.MiddleCenter);
                }
            }
            if (Time.unscaledTime < session.MessageUntil)
            {
                Panel(410, 112, 780, 60);
                Text(session.Message, 435, 123, 730, 42, 17, Mint, TextAnchor.MiddleCenter);
            }
            if (session.SaveFailed && !session.Intro)
                Text(session.SaveStatus, 410, 180, 780, 55, 16, Gold, TextAnchor.MiddleCenter);
            if (session.DeveloperSession) DeveloperBadge();

            if (session.CargoOpen) Cargo();
            else if (session.ShopOpen) Shop();
            else if (session.InventoryOpen) Inventory();
            else if (session.Paused) Pause();
            if (session.DeveloperPanelOpen) DeveloperPanel();
        }
        internal RenderTexture harborView;
        void LateUpdate()
        {
            if(session==null || !session.Intro || session.Diver==null || (harborView && harborView.IsCreated())) return;
            if(!harborView) harborView=new RenderTexture(1600,900,24);
            var obj=new GameObject("Panorámica de la caleta");
            var cam=obj.AddComponent<Camera>();
            cam.CopyFrom(session.Diver.View);
            cam.enabled=false;
            cam.targetTexture=harborView;
            cam.aspect=16f/9;
            cam.fieldOfView=48;
            cam.transform.position=new Vector3(16,15,30);
            cam.transform.LookAt(new Vector3(11,4,-16));
            try { cam.Render(); }
            finally { cam.targetTexture=null; Destroy(obj); }
        }
        void Intro()
        {
            DimWorld(new Color(.016f,.058f,.081f));
            if(harborView) GUI.DrawTexture(new Rect(0,0,1600,900),harborView);
            RectColor(0,0,586,900,new Color(.012f,.061f,.086f,.96f));
            RectColor(585,0,2,900,new Color(.34f,.8f,.72f,.6f));
            Text("C A L E T A   B R U M A     /     C H I L E",66,91,480,34,16,Mint);
            Text("LA FOSA",60,137,512,120,94,Color.white);
            RectColor(68,274,65,4,Gold);
            Text("1.100 metros hasta el Corazón",66,306,472,52,28,Gold);
            Text("Empieza en la orilla. Atrapa peces con un clic y véndelos a Don Lucho.",66,380,445,88,21,Color.white);
            Text("Compra un pico en La Veta por $" + session.MiningPickPrice + " y fabrica tu traje en Marea. Sigue las boyas rojas hasta la entrada.",66,474,451,110,18,Muted);
            if(confirmNewGame)
            {
                Text("Se reemplazarán la partida y su respaldo. ¿Empezar desde cero?",66,603,452,68,18,Gold);
                if(Button("SÍ, EMPEZAR",66,688,216,56)) { if(session.NewGame(true)) confirmNewGame=false; }
                if(Button("CANCELAR",296,688,216,56)) confirmNewGame=false;
            }
            else
            {
                if(session.CanContinue && Button("CONTINUAR",66,605,446,60)) session.ContinueGame();
                if(Button("NUEVA PARTIDA",66,session.CanContinue?680:605,446,60))
                { if(session.HasSaveFiles) confirmNewGame=true; else session.NewGame(); }
            }
            Text(session.SaveStatus,66,770,450,85,15,session.SaveFailed?Gold:Muted);
            Panel(1110,790,430,62);
            Text("M   Atlas      /      TAB   Mochila      /      ESC   Pausa",1128,791,395,60,16,Color.white,TextAnchor.MiddleCenter);
        }

        void Inventory()
        {
            DimWorld(new Color(0, .025f, .045f, .75f));
            Panel(310, 145, 980, 610);
            Text("EQUIPO & HALLAZGOS", 350, 181, 600, 50, 32, Color.white);
            Text("$" + session.Economy.Money + " · Aletas " + (session.Economy.Has(GearKind.Fins) ? "equipadas" : "básicas") + " · Descartar elimina la pila sin pagar dinero.", 350, 240, 820, 30, 16, Muted);
            var inventory = session.Diver.Inventory;
            for (int i = 0; i < inventory.capacity; i++)
            {
                int col = i % 4, row = i / 4; float x = 350 + col * 225, y = 295 + row * 123;
                RectColor(x, y, 210, 108, new Color(.065f, .14f, .17f));
                if (i < inventory.Stacks.Count)
                {
                    var stack = inventory.Stacks[i];
                    RectColor(x, y, 4, 108, stack.item.color);
                    Text(stack.item.displayName, x + 14, y + 7, 180, 40, 15, Color.white);
                    if (stack.item.isFish) Text("$" + stack.item.salePrice + " / pez", x + 14, y + 45, 180, 20, 12, Gold);
                    Text("× " + stack.count, x + 14, y + 64, 60, 30, 17, Color.white);
                    if (Button("Descartar", x + 84, y + 65, 112, 29)) { inventory.RemoveAt(i); break; }
                }
                else Text("—", x, y + 32, 210, 35, 20, Muted, TextAnchor.MiddleCenter);
            }
            if (Button("VOLVER AL MAR  [TAB]", 920, 690, 310, 40)) session.ToggleInventory();
            Text("Equipo: " + session.Diver.SafeDepth + " m  /  " + session.Diver.MaxOxygen + " u de O₂", 350, 696, 520, 30, 17, Mint);
        }
        void Pause()
        {
            DimWorld(new Color(0, .025f, .045f, .75f));
            Panel(535, 210, 530, 470);
            if (Button("MAPA DE LA FOSA   [M]", 580, 142, 440, 52)) session.ToggleAtlas();
            Text("EN LA CALMA", 580, 246, 440, 50, 33, Color.white);
            Text("Expedición en pausa", 580, 304, 440, 30, 17, Muted);
            if (Button("CONTINUAR", 580, 370, 440, 52)) session.Resume();
            if (Button("VOLVER A LA PLAYA", 580, 438, 440, 52)) { session.Diver.Rescue("De regreso en Caleta Bruma."); session.Resume(); }
            if (Button(showControls ? "OCULTAR CONTROLES" : "MOSTRAR CONTROLES", 580, 506, 440, 52)) showControls = !showControls;
            if (Button("GUARDAR Y VOLVER AL MENÚ", 580, 574, 440, 42)) session.ReturnToMenu();
            Text(session.SaveStatus, 580, 626, 440, 44, 13, session.SaveFailed ? Gold : Muted);
            Panel(535, 695, 530, 75);
            if (Button(session.DeveloperSession ? "HERRAMIENTAS DE PRUEBA [F1]" : "ENTRAR EN DEVELOP [F2]", 550, 708, 500, 48))
            { if (session.DeveloperSession) session.ToggleDeveloperPanel(); else session.ToggleDeveloperMode(); }
        }
        void DimWorld(Color color)
        {
            // Menus still cover the whole window outside the centered 16:9 HUD canvas.
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.identity;
            RectColor(0, 0, Screen.width, Screen.height, color);
            GUI.matrix = matrix;
        }
        float TextHeight(string value, float width, int size)
        {
            style.fontSize = size;
            return style.CalcHeight(new GUIContent(value), width);
        }
        void Panel(float x, float y, float w, float h) { RectColor(x, y, w, h, Ink); RectColor(x, y, 3, h, new Color(.35f, .76f, .68f, .6f)); }
        void RectColor(float x, float y, float w, float h, Color color) { GUI.color = color; GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture); GUI.color = Color.white; }
        void Bar(float x, float y, float w, float h, float value, Color color) { RectColor(x, y, w, h, new Color(.17f, .26f, .28f)); RectColor(x, y, w * Mathf.Clamp01(value), h, color); }
        void Text(string value, float x, float y, float w, float h, int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            style.fontSize = size; style.normal.textColor = color; style.alignment = anchor; GUI.Label(new Rect(x, y, w, h), value, style);
        }
        bool Button(string label, float x, float y, float w, float h)
        {
            var rect = new Rect(x, y, w, h); bool hover = rect.Contains(Event.current.mousePosition);
            RectColor(x, y, w, h, hover ? new Color(.23f, .52f, .47f) : new Color(.12f, .32f, .31f));
            Text(label, x + 8, y, w - 16, h, 15, Color.white, TextAnchor.MiddleCenter);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }
    }
}
