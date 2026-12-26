using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LaFosa
{
    // Opt-in integration check: never runs during a normal game.
    public sealed partial class SmokeCheck : MonoBehaviour
    {
        string output, resultPath;
        bool failed;
        int checks;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartIfRequested()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "--smoke-test") >= 0)
                new GameObject("Verificación de integración").AddComponent<SmokeCheck>();
        }
        void Awake()
        {
            output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Verification"));
            Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "errors.txt"), ""); Application.logMessageReceived += OnLog;
            var args = Environment.GetCommandLineArgs();
            string resultName = Array.IndexOf(args, "--save-restart-write") >= 0 ? "restart-write.txt"
                : Array.IndexOf(args, "--save-restart-read") >= 0 ? "restart-read.txt"
                : Array.IndexOf(args, "--water-preview") >= 0 ? "water-preview.txt" : "result.txt";
            resultPath = Path.Combine(output, resultName);
            File.WriteAllText(resultPath, "RUNNING · Checks not completed");
        }
        void OnDestroy() { Application.logMessageReceived -= OnLog; }
        void OnLog(string message, string trace, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Error && type != LogType.Assert) return;
            failed = true; File.AppendAllText(Path.Combine(output, "errors.txt"), message + "\n" + trace + "\n"); Application.Quit(2);
            if (resultPath != null) File.WriteAllText(resultPath, "FAILED · " + checks + " checks reached; see errors.txt");
        }
        void Check(bool condition, string message)
        {
            checks++;
            if (!condition) { failed = true; Debug.LogError("SMOKE_FAILED: " + message); }
            else Debug.Log("SMOKE_OK: " + message);
        }
        IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(1);
            var bootstrap = FindFirstObjectByType<GameBootstrap>();
            Check(bootstrap != null && bootstrap.Session != null, "Arranque de escena");
            if (bootstrap == null || bootstrap.Session == null) yield break;
            var session = bootstrap.Session; var diver = session.Diver; var args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, "--save-restart-read") >= 0)
            {
                Check(session.ContinueGame() && session.HasUpgrade(session.Config.zones[0]) && session.Economy.Has(GearKind.MiningPick), "Carga económica entre procesos");
                Check(session.CaptureSave().version == 2 && session.CaptureSave().minerals.Any(m => m.readyAtUtcTicks > 0), "Materiales y agotamiento persisten entre procesos");
            }
            else
            {
                Check(session.NewGame(true), "Nueva partida aislada para economía");
                session.ToggleAtlas();
                Check(session.Blocked && Time.timeScale == 0, "Atlas pausa la partida");
                yield return new WaitForEndOfFrame();
                Check(FindFirstObjectByType<DiveHUD>().AtlasReady, "Imagen del atlas cargada en el HUD");
                Physics.SyncTransforms();
                foreach (int direction in new[] {1,-1})
                foreach (int branch in new[] {1,-1})
                {
                    int blockedAt = 0;
                    for (int m = direction > 0 ? 86 : 1098; direction > 0 ? m < 1098 : m > 86; m += direction)
                    {
                        Vector3 start = DeepTrenchProfile.Route(m,branch);
                        Vector3 delta = DeepTrenchProfile.Route(m+direction,branch)-start;
                        if (Physics.CapsuleCast(start + Vector3.down * 1.25f, start, .42f, delta.normalized, out var obstruction, delta.magnitude, ~0, QueryTriggerInteraction.Ignore))
                        {
                            Debug.Log("Obstáculo " + obstruction.collider.name + " a " + m);
                            blockedAt = m; break;
                        }
                    }
                    Check(blockedAt == 0, (direction > 0 ? "Descenso" : "Ascenso") + " por ramal " + branch + " entre 86 y 1098 m. Bloqueo " + blockedAt);
                }
                Check(Physics.Raycast(DeepTrenchProfile.Route(91),Vector3.down,90), "Bóveda interrumpe el descenso recto");
                Check(session.Config.ReturnAir(1100,1100,6)*2.4f < session.Config.zones.Last().unlockedOxygen, "Aire para ida y vuelta por las curvas");
                var reefs = FindObjectsByType<MarineLife>(FindObjectsSortMode.None);
                Check(reefs.Length == 8, "Ocho hábitats marinos");
                Check(reefs.All(r => r.GetComponentsInChildren<MeshFilter>().Length == 25 &&
                    r.GetComponentsInChildren<MeshFilter>().All(m => m.sharedMesh.vertexCount > 0) &&
                    r.GetComponentInChildren<Light>() != null), "Jardines, peces, medusas e iluminación en cada hábitat");
                var atlasHud = FindFirstObjectByType<DiveHUD>();
                Check(atlasHud.AtlasLayer(0) == 0 && atlasHud.AtlasLayer(1) == 1, "Costa y primera inmersión");
                for(int i=0;i<5;i++)
                {
                    float bridge=DeepTrenchProfile.Bridges[i];
                    Check(atlasHud.AtlasLayer(bridge)==i+1,"Cámara del atlas a "+bridge);
                    float crossing=DeepTrenchProfile.CrossingStart(i);
                    Vector3 before=DeepTrenchProfile.Route(crossing);
                    Vector3 after=DeepTrenchProfile.Route(crossing+20);
                    Check((after.x-before.x)*(i%2==0?-1:1)>55 && Physics.Raycast(before,Vector3.down,140),"Cruce obligatorio "+i);
                    Check((DiveHUD.ChartPoint(crossing+20,after.x).x-DiveHUD.ChartPoint(crossing,before.x).x)*(after.x-before.x)>0,"Dirección en el atlas "+i);
                    atlasHud.FocusLayer(i+1);
                }
                Check(atlasHud.AtlasLayer(1092)==6 && Mathf.Abs(DeepTrenchProfile.Route(1092).x)<.1f,"Regreso central al Corazón");
                atlasHud.FocusLayer(-1);
                session.ToggleAtlas();
                Check(!session.Blocked && Time.timeScale == 1, "Cerrar atlas reanuda la partida");
                Check(session.Config.zones.Last().unlockedDepth >= 1100, "Traje preparado para la cámara final");
                foreach(float stop in GameSession.DescentStops)
                {
                    if(stop<100) continue;
                    Vector3 arrival=DeepTrenchProfile.Route(stop);
                    Check(!Physics.CheckCapsule(arrival,arrival+Vector3.down*1.3f,.45f,~0,QueryTriggerInteraction.Ignore),"Descensor libre a "+stop);
                }
                Check(atlasHud.harborView && atlasHud.harborView.IsCreated(),"Vista de inicio disponible");
                foreach(var counter in FindObjectsByType<ShopCounter>(FindObjectsSortMode.None))
                {
                    Vector3 approach=counter.transform.position+Vector3.forward*2.1f;
                    approach.y=4.7f;
                    Check(Physics.Raycast(approach,Vector3.back,out var hit,3) && hit.collider.GetComponent<ShopCounter>()==counter,"Acceso al mostrador "+counter.shop);
                }
                Check(!Physics.SphereCast(new Vector3(0,4.7f,-21),.32f,Vector3.forward,out _,10),"Salida de la plaza a la playa");
                Check(!Physics.SphereCast(new Vector3(0,4.7f,-23),.32f,Vector3.back,out _,22),"Paso hasta la torre");
                Check(!Physics.SphereCastAll(new Vector3(0,-1,76),.5f,Vector3.down,89,~0,QueryTriggerInteraction.Ignore).Any(h=>h.collider.GetComponentInParent<FishAgent>()==null),"Entrada de buceo despejada");
                var channel=new[]{new Vector3(0,.7f,32),new Vector3(-34,.7f,32),new Vector3(-34,.7f,53),new Vector3(-18,.7f,67)};
                for(int n=1;n<channel.Length;n++)
                {
                    Vector3 leg=channel[n]-channel[n-1];
                    Check(!Physics.BoxCast(channel[n-1],new Vector3(1.5f,1.4f,2),leg.normalized,Quaternion.LookRotation(leg),leg.magnitude,~0,QueryTriggerInteraction.Ignore),"Ruta de la bahía "+n);
                }
                Check(atlasHud.BayChart().width==520,"Carta de navegación");
                Check(!Physics.BoxCast(new Vector3(-34,.8f,33),new Vector3(1.5f,1.5f,2),Vector3.forward,Quaternion.identity,22,~0,QueryTriggerInteraction.Ignore),"Canal del arco navegable");
                Check(!Physics.SphereCastAll(new Vector3(-22,-47,67),.55f,Vector3.forward,8,~0,QueryTriggerInteraction.Ignore).Any(h=>h.collider.GetComponentInParent<FishAgent>()==null),"Cubierta del velero accesible");
                if (Array.IndexOf(args,"--port-preview")>=0)
                {
                    diver.Upgrade(1100,2200);
                    var pano=atlasHud.harborView;
                    Check(pano && pano.IsCreated(),"Panorámica del menú");
                    var oldTarget=RenderTexture.active;
                    RenderTexture.active=pano;
                    var picture=new Texture2D(1600,900,TextureFormat.RGB24,false);
                    picture.ReadPixels(new Rect(0,0,1600,900),0,0);picture.Apply();
                    File.WriteAllBytes(Path.Combine(output,"port-menu.png"),picture.EncodeToPNG());
                    RenderTexture.active=oldTarget; Destroy(picture);
                    Vector3[] points={session.Config.spawn,new Vector3(0,3.3f,-13),new Vector3(0,-66,71),new Vector3(-13,10,24)};
                    Vector3[] aim={new Vector3(0,4,3),new Vector3(0,5,-36),new Vector3(0,-88,76),new Vector3(1,3,-16)};
                    for(int i=0;i<points.Length;i++)
                    {
                        Teleport(diver,points[i]); diver.LookAt(aim[i]);
                        yield return new WaitForSecondsRealtime(.35f);
                        Capture(diver.View,"port-"+i+".png");
                    }
                    File.WriteAllText(resultPath,failed?"FAILED":"CAPTURED");
                    Application.Quit();yield break;
                }
                if (Array.IndexOf(args,"--crossing-preview")>=0)
                {
                    diver.Upgrade(1100,2200);
                    for(int i=0;i<6;i++)
                    {
                        float level=DeepTrenchProfile.CrossingStart(i);
                        var origin=DeepTrenchProfile.Route(level);
                        Teleport(diver,origin+Vector3.up*3);
                        diver.LookAt(DeepTrenchProfile.Route(level+15));
                        yield return new WaitForSecondsRealtime(.25f);
                        Capture(diver.View,"crossing-"+i+".png");
                    }
                    File.WriteAllText(resultPath,failed?"FAILED":"CAPTURED");
                    Application.Quit();yield break;
                }
                if (Array.IndexOf(args, "--height-preview") >= 0)
                {
                    diver.Upgrade(1100,2200);
                    foreach(int level in new[]{164,340,540,756,976,1092})
                    {
                        var c=DeepTrenchProfile.Center(level);
                        var p=new Vector3(c.x,-level,c.y);
                        Teleport(diver,p+(level==1092?new Vector3(7,12,-16):new Vector3(9,42,-10)));
                        diver.LookAt(p+(level==1092?Vector3.zero:new Vector3(0,0,20)));
                        yield return new WaitForSecondsRealtime(.25f);
                        Capture(diver.View,"height-"+level+".png");
                    }
                    File.WriteAllText(resultPath,failed?"FAILED":"CAPTURED");
                    Application.Quit(); yield break;
                }
                if (Array.IndexOf(args, "--sites-preview") >= 0)
                {
                    diver.Upgrade(1100,2200);
                    for(int i=0;i<5;i++)
                    {
                        var p=TrenchSites.Point(i);
                        var side=Vector3.right*TrenchSites.Side(i);
                        Teleport(diver,p-side*10);
                        diver.LookAt(p);
                        yield return new WaitForSecondsRealtime(.25f);
                        Capture(diver.View,"site-"+i+".png");
                        Check(!Physics.SphereCast(p-side*10,.65f,side,out _,10),"Entrada libre al lugar "+i);
                        Teleport(diver,p);
                        session.DiscoverSites();
                        Check(session.VisitedSite(i),"Registro de lugar "+i);
                    }
                    Check(session.SiteCount==5 && session.CaptureSave().siteFlags==31,"Cinco lugares profundos");
                    for(int i=5;i<7;i++)
                    {
                        var p=TrenchSites.Point(i);
                        Teleport(diver,p+(i==5?new Vector3(0,0,-14):new Vector3(6,1,-13)));
                        diver.LookAt(p+Vector3.up*(i==5?5:1));
                        yield return new WaitForSecondsRealtime(.28f);
                        Capture(diver.View,"site-"+i+".png");
                        Teleport(diver,p);
                        session.DiscoverSites();
                        Check(session.VisitedSite(i),"Descubrimiento costero "+i);
                    }
                    Check(session.SiteCount==7 && session.CaptureSave().siteFlags==127,"Atlas completo");
                    session.ReturnToMenu();
                    Check(session.ContinueGame() && session.SiteCount==7,"Siete lugares tras volver al menú y cargar");
                    File.WriteAllText(resultPath,failed?"FAILED":"CAPTURED");
                    Application.Quit(); yield break;
                }
                if (Array.IndexOf(args, "--reef-preview") >= 0)
                {
                    diver.Upgrade(1100,2200);
                    foreach (int level in new[] {164,340,540,756,976,1092})
                    {
                        var c = DeepTrenchProfile.Center(level);
                        var origin = new Vector3(c.x,-level,c.y);
                        Teleport(diver, origin + (level == 1092 ? new Vector3(6,2,-14) : new Vector3(13,16,-13)));
                        diver.LookAt(origin + Vector3.up * (level == 1092 ? -2 : 10));
                        yield return new WaitForSecondsRealtime(.3f);
                        Capture(diver.View,"reef-"+level+".png");
                    }
                    File.WriteAllText(resultPath,"CAPTURED");
                    Application.Quit(); yield break;
                }
                if (Array.IndexOf(args, "--water-preview") >= 0)
                {
                    yield return CaptureWaterViews(session);
                    File.WriteAllText(resultPath, failed ? "FAILED" : "CAPTURED · Requires visual inspection");
                    Application.Quit(failed ? 2 : 0); yield break;
                }
                Check(session.GetComponentsInChildren<StoneCircuitPuzzle>().Length == 0 && session.GetComponentsInChildren<TreasureChest>().Length == 0, "Mundo sin puzles ni cofres de progreso");
                var deposits = session.GetComponentsInChildren<MineralDeposit>();
                Check(deposits.Length == 35, "Minerales generados en fondo marino");
                var recipe = session.Config.recipes[0];
                for (int i = 0; i < 10 && session.Economy.Money < recipe.price + session.MiningPickPrice; i++)
                {
                    Check(diver.Inventory.TryAdd(session.Config.fish, 10), "Preparar pesca de prueba");
                    session.OpenShop(); Check(session.Economy.SellFish(), "Vender pesca"); session.CloseShop();
                }
                session.OpenShop(ShopKind.Mining);
                Check(session.Economy.Buy(session.Config.shop.offers.First(o => o.gear == GearKind.MiningPick)), "Comprar pico");
                session.CloseShop();
                foreach (var deposit in deposits.Where(d => d.mineral == session.Config.minerals[0]).Take(3))
                {
                    Teleport(diver, deposit.transform.position + Vector3.up); diver.LookAt(deposit.transform.position); Physics.SyncTransforms();
                    Check(deposit.TryMine(diver), "Extraer cobre del depósito " + deposit.id);
                    Check(!deposit.TryMine(diver), "Depósito agotado no duplica mineral");
                    yield return new WaitForSecondsRealtime(.1f);
                }
                diver.Rescue("Regreso de prueba con minerales."); session.OpenShop(ShopKind.Diving);
                Check(session.Economy.Craft(recipe) && session.HasUpgrade(recipe.upgrade), "Fabricar mejora con dinero y cobre");
                int money = session.Economy.Money;
                Check(!session.Economy.Craft(recipe) && session.Economy.Money == money, "No repetir cobro de mejora");
                session.CloseShop();
                var saved = JsonUtility.ToJson(session.CaptureSave());
                Check(session.ReturnToMenu() && session.ContinueGame() && JsonUtility.ToJson(session.CaptureSave()) == saved, "Guardar y cargar economía y depósitos");
                session.ToggleDeveloperMode(); session.DeveloperPrepareScenario(DeveloperScenario.FirstMining); session.EndDeveloperSession();
                Check(JsonUtility.ToJson(session.CaptureSave()) == saved, "Pruebas Develop preservan la expedición económica");
                Check(session.SaveNow(), "Guardar resultado para comprobación entre procesos");
                Capture(diver.View, "economia-final.png");
            }
            File.WriteAllText(resultPath, (failed ? "FAILED" : "PASSED") + " · " + checks + " economic integration checks\n");
            Debug.Log("LA_FOSA_SMOKE_" + (failed ? "FAILED" : "OK") + " · " + checks);
            Application.Quit(failed ? 2 : 0);
        }
        IEnumerator TestCommerce(GameSession session, DiverController diver, HarpoonGun gun)
        {
            var economy = session.Economy; var catalog = session.Config.shop;
            Check(!session.Boat.gameObject.activeSelf && !session.JetSki.gameObject.activeSelf, "Vehículos no disponibles antes de comprar");
            Check(!gun.SelectTool(1) && !gun.SelectTool(2) && !gun.SelectTool(3) && gun.SelectedTool == 0, "Todas las herramientas bloqueadas antes de comprar");
            var counter = FindFirstObjectByType<ShopCounter>();
            Teleport(diver, new Vector3(-6, 3.2f, -10)); diver.LookAt(new Vector3(-13, 6, -23));
            yield return new WaitForSecondsRealtime(.2f);
            Capture(diver.View, "07-cabana.png");
            Teleport(diver, new Vector3(-12, 3.2f, -16.5f)); diver.LookAt(counter.transform.position + Vector3.up * .5f);
            yield return null;
            Check(diver.Target == counter, "Mostrador accesible mediante raycast de interacción");
            counter.Interact(diver);
            Check(session.ShopOpen && Time.timeScale == 0, "Tienda abierta y mundo en pausa");
            Check(!economy.Buy(catalog.offers[0]) && economy.Money == 0, "Compra rechazada sin saldo");
            int shells = diver.Inventory.Count(session.Config.shell);
            int fish = economy.FishCount;
            Check(economy.SellFish() && economy.Money == fish * catalog.fishValue, "Venta paga el valor exacto");
            Check(economy.FishCount == 0 && diver.Inventory.Count(session.Config.shell) == shells, "Venta retira solo peces");
            int balance = economy.Money;
            Check(!economy.SellFish() && economy.Money == balance, "No se puede vender dos veces la misma pesca");
            Check(diver.Inventory.TryAdd(session.Config.fish, 50) && economy.SellFish(), "Venta de varias pilas");
            balance = economy.Money;
            foreach (var offer in catalog.offers)
                if (offer.gear == GearKind.ReinforcedHarpoon || offer.gear == GearKind.Net)
                    Check(!economy.Buy(offer) && economy.Money == balance && !economy.Has(offer.gear), "Tridente requerido incluso con saldo: " + offer.title);
            Check(catalog.offers[0].gear == GearKind.Trident && catalog.offers[0].price == 2 * catalog.fishValue, "Tridente es la primera herramienta y cuesta dos peces");
            foreach (var offer in catalog.offers)
            {
                balance = economy.Money;
                Check(economy.Buy(offer) && economy.Has(offer.gear) && economy.Money == balance - offer.price, "Compra: " + offer.title);
                if (offer.gear == GearKind.Trident)
                    Check(gun.SelectedTool == 1 && gun.toolModels[1].activeSelf && !gun.toolModels[0].activeSelf, "Primer tridente se equipa automáticamente");
                balance = economy.Money;
                Check(!economy.Buy(offer) && economy.Money == balance, "Sin cobro duplicado: " + offer.title);
            }
            Check(Mathf.Approximately(diver.MaxOxygen, session.Config.initialOxygen + catalog.oxygenBonus), "Bombona aumenta reserva inicial");
            Check(gun.SelectTool(2) && diver.SwimSpeedMultiplier > 1 && gun.EffectiveRange == 40 && gun.EffectiveCooldown < 1, "Arpón adquirido se equipa con su alcance y recarga");
            Check(economy.FishCount == 0 && diver.Inventory.Stacks.Count == 1, "Equipo comprado no ocupa mochila");
            session.CloseShop();
            Check(!session.Blocked && Time.timeScale == 1 && !economy.SellFish(), "Cerrar tienda reanuda y bloquea venta remota");

            foreach (var vehicle in new[] { session.Boat, session.JetSki })
            {
                Check(vehicle.gameObject.activeInHierarchy, "Entrega: " + vehicle.DisplayName);
                Teleport(diver, vehicle.transform.position + Vector3.right * 2.5f + Vector3.down * .65f);
                Check(vehicle.TryBoard(diver) && diver.Riding == vehicle, "Embarque: " + vehicle.DisplayName);
                Vector3 start = vehicle.transform.position;
                vehicle.Drive(1, 0, .5f);
                Check(Vector3.Distance(start, vehicle.transform.position) > vehicle.speed * .3f, "Navegación: " + vehicle.DisplayName);
                session.ToggleInventory(); start = vehicle.transform.position; vehicle.Drive(1, 1, .5f);
                Check(vehicle.transform.position == start, "Pausa detiene embarcación"); session.ToggleInventory();
                Check(vehicle.Disembark() && diver.Riding == null && diver.GetComponent<CharacterController>().enabled, "Desembarque seguro");
            }
            Teleport(diver, new Vector3(12, 3, 28)); diver.LookAt(session.Boat.transform.position);
            yield return null; Capture(diver.View, "08-embarcaciones.png");

            var targets = new System.Collections.Generic.List<FishAgent>();
            foreach (var candidate in FindObjectsByType<FishAgent>(FindObjectsSortMode.None))
                if (candidate.Available && candidate.species.id == "baunco" && targets.Count < 3) { candidate.enabled = false; targets.Add(candidate); }
            // A clear patch outside ambient fish/rock spawning makes visibility deterministic.
            Teleport(diver, new Vector3(130, -6.55f, 26)); diver.LookAt(new Vector3(130, -5, 33));
            for (int i = 0; i < 2; i++) targets[i].transform.position = new Vector3(130 + (i == 0 ? -1.1f : 1.1f), -5, 32);
            targets[0].respawnSeconds = .25f;
            Physics.SyncTransforms();
            yield return new WaitForSeconds(1.2f);
            Check(gun.SelectTool(3) && gun.toolModels[3].activeSelf && !gun.toolModels[0].activeSelf, "Seleccionar red y modelo");
            int before = economy.FishCount; gun.Fire();
            Check(economy.FishCount >= before + 2 && !targets[0].Available && !targets[1].Available, "Red captura múltiples peces visibles");
            Check(!targets[0].Catch(diver), "Pez capturado no duplica recompensa");
            targets[0].enabled = true;
            yield return new WaitForSeconds(.35f);
            Check(targets[0].Available && targets[0].GetComponent<Collider>().enabled, "Reposición de peces permite economía continua");
            yield return new WaitForSeconds(4.8f);
            targets[2].transform.position = new Vector3(130, -5, 29);
            Physics.SyncTransforms();
            Check(gun.SelectTool(1) && gun.toolModels[1].activeSelf, "Seleccionar tridente");
            before = economy.FishCount; gun.Fire();
            Check(economy.FishCount == before + 1 && !targets[2].Available, "Tridente captura a corta distancia");
            gun.SelectTool(0);
            Teleport(diver, session.JetSki.transform.position + Vector3.right * 2.5f + Vector3.down * .65f);
            Check(session.JetSki.TryBoard(diver), "Reembarque tras abandonar moto");
            diver.Rescue("Rescate de prueba");
            Check(diver.Riding == null && session.JetSki.Passenger == null && economy.Has(GearKind.JetSki), "Rescate desde vehículo conserva propiedad");
        }
        static void Teleport(DiverController diver, Vector3 position)
        {
            var controller = diver.GetComponent<CharacterController>(); controller.enabled = false; diver.transform.position = position; controller.enabled = true;
            Physics.SyncTransforms();
        }
        void Capture(Camera camera, string name)
        {
            var previous = RenderTexture.active;
            var target = RenderTexture.GetTemporary(1600, 900, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            var originalTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); image.Apply();
                File.WriteAllBytes(Path.Combine(output, name), image.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = originalTarget; RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target); Destroy(image);
            }
        }
    }
}
