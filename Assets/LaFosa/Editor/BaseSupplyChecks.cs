using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace LaFosa.Editor
{
    public static class BaseSupplyChecks
    {
        public static void Validate(GameSession session, SaveStore store)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var capture = typeof(GameSession).GetMethod("CaptureSave", flags);
            var apply = typeof(GameSession).GetMethod("ApplySave", flags);
            var validate = typeof(GameSession).GetMethod("ValidateSave", flags);
            SaveData Capture() => (SaveData)capture.Invoke(session, null);
            void Apply(SaveData data) => apply.Invoke(session, new object[] { data });
            bool Valid(SaveData data) => (bool)validate.Invoke(session, new object[] { data });
            SaveData Copy(SaveData data) => JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));
            var original = Capture(); var diver = session.Diver; var config = session.Config;
            var backpack = diver.Inventory; var storage = session.BaseStorage;
            var fish = config.fish; var mineral = config.minerals[0];
            var world = new GameObject("Base de prueba sin Play Mode"); world.transform.SetParent(session.transform);
            GameObject obstacle = null;
            int checks = 0;
            void Check(bool condition, string message)
            { if (!condition) throw new Exception("LA_FOSA_BASE_FAILED: " + message); checks++; }
            try
            {
                new WorldBuilder(world.transform, config).BuildInfrastructure(session);
                var stations = world.GetComponentsInChildren<BaseStation>(true);
                Check(stations.Length == 1, "Una estación física, vinculada a cuarta obra");
                var station = stations[0];
                void Approach()
                {
                    diver.LeaveVehicle(new Vector3(-14, config.waterLevel + 2.55f, 77.5f));
                    diver.LookAt(station.transform.position); Physics.SyncTransforms();
                }
                void Open()
                {
                    Approach(); station.Interact(diver);
                    if (!session.CargoAtBase) throw new Exception("No se pudo abrir estación de base");
                }
                var fresh = Copy(original);
                fresh.inventory = new SavedStack[0]; fresh.baseStorage = null; fresh.boatCargo = null;
                fresh.infrastructureLevel = 3; fresh.automaticFish = new int[2]; fresh.fishingProgress = new float[2];
                Apply(fresh); Approach();
                Check(!station.gameObject.activeInHierarchy && !session.OpenBaseStorage(station), "Sin cuarta obra no aparece ni abre estación");
                fresh.infrastructureLevel = 4; Apply(fresh); Approach();
                Check(station.gameObject.activeInHierarchy && session.CanUseBaseStation(station), "Cuarta obra habilita estación accesible");
                Check(Physics.Raycast(diver.View.transform.position, diver.View.transform.forward, out var hit, 4.5f) &&
                    hit.collider.GetComponentInParent<BaseStation>() == station, "Raycast de interacción alcanza armario desde cubierta");
                Check(!Physics.Raycast(new Vector3(0, 10, 76), Vector3.down, 90), "Estación no obstruye eje de descenso");
                var controller = diver.GetComponent<CharacterController>();
                Vector3 arrival = GameSession.BaseArrival + Vector3.up * config.waterLevel + controller.center;
                Check(!Physics.CheckCapsule(arrival - Vector3.up * .55f, arrival + Vector3.up * .55f, .32f), "Llegada a base sigue libre");
                diver.LeaveVehicle(config.spawn); Physics.SyncTransforms();
                Check(!session.OpenBaseStorage(station), "Sin acceso remoto desde ciudad");
                Approach(); obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obstacle.transform.position = (diver.View.transform.position + station.transform.position) * .5f;
                obstacle.transform.localScale = Vector3.one; Physics.SyncTransforms();
                Check(!session.OpenBaseStorage(station), "Pared intermedia impide abrir");
                UnityEngine.Object.DestroyImmediate(obstacle); obstacle = null; Physics.SyncTransforms();
                station.enabled = false;
                Check(!session.OpenBaseStorage(station), "Estación deshabilitada no permite acceso"); station.enabled = true;
                diver.LeaveVehicle(station.transform.position + new Vector3(0, -5, -1)); Physics.SyncTransforms();
                Check(!session.OpenBaseStorage(station), "No reponer ni transferir buceando bajo la base");
                Open();
                Check(session.Blocked && Time.timeScale == 0 && session.ActiveCargo == storage, "Panel pausa y selecciona almacén independiente");
                session.ToggleInventory(); session.OpenShop();
                Check(!session.InventoryOpen && !session.ShopOpen && !session.OpenCargo(), "No superponer mochila, tienda o lancha");
                backpack.TryAdd(fish, 3); backpack.TryAdd(mineral, 4); backpack.TryAdd(config.shell);
                Check(session.TransferCargo(true, fish, 3) && session.TransferCargo(true, mineral, 4) && session.BoatCargo.Stacks.Count == 0,
                    "Depositar pesca/minerales solo en base");
                string before = JsonUtility.ToJson(Capture());
                Check(!session.TransferCargo(true, config.shell, 1) && !session.TransferCargo(false, fish, 4) &&
                    !session.TransferCargo(false, fish, 0) && before == JsonUtility.ToJson(Capture()), "Rechazos no cambian recursos");
                bool coherent = true; int notices = 0;
                Action observe = () => { notices++; coherent &= storage.Count(fish) + backpack.Count(fish) == 3 && Valid(Capture()); };
                backpack.Changed += observe; storage.Changed += observe;
                try { Check(session.TransferCargo(false, fish, 1), "Retirar unidad de base"); }
                finally { backpack.Changed -= observe; storage.Changed -= observe; }
                Check(coherent && notices == 2 && storage.Count(fish) == 2 && backpack.Count(fish) == 1, "Observadores ven transferencia completa sin duplicación");
                typeof(DiverController).GetProperty("Oxygen").SetValue(diver, 15f);
                typeof(DiverController).GetProperty("Health").SetValue(diver, 42f);
                float maxAir = diver.MaxOxygen, safeDepth = diver.SafeDepth; Vector3 position = diver.transform.position;
                before = JsonUtility.ToJson(Capture());
                Check(session.CanPrepareBaseSupplies && session.PrepareBaseSupplies() && diver.Oxygen == maxAir && diver.Health == 100,
                    "Preparación repone reservas actuales");
                Check(diver.MaxOxygen == maxAir && diver.SafeDepth == safeDepth && diver.transform.position == position && before == JsonUtility.ToJson(Capture()),
                    "Preparación no mejora equipo, teletransporta, consume ni regala objetos/dinero");
                Check(!session.CanPrepareBaseSupplies && !session.PrepareBaseSupplies(), "Reservas llenas deshabilitan repetición");
                session.CloseCargo();
                Check(!session.CargoAtBase && !session.Blocked && !session.TransferCargo(false, fish, 1) && !session.PrepareBaseSupplies(),
                    "Cerrar limpia acceso y reanuda");
                Check(session.SaveNow() && store.TryLoad(out _, out _), "Persistencia en archivo aislado");
                store.TryLoad(out var stocked, out _);
                Check(stocked.baseStorage.Sum(s => s.count) == 6 && stocked.boatCargo.Length == 0, "Archivo separa base y lancha");
                Check(session.ReturnToMenu() && session.ContinueGame() && JsonUtility.ToJson(Capture()) == JsonUtility.ToJson(stocked), "Menú/Continuar recupera carga exacta");
                Check(!session.CargoOpen && !session.OpenBaseStorage(station), "Continuar en playa no deja acceso remoto");
                var invalid = Copy(stocked); invalid.infrastructureLevel = 3;
                Check(!Valid(invalid), "Rechazar almacén con recursos sin base construida");
                invalid = Copy(stocked); invalid.baseStorage = new SavedStack[] { null }; Check(!Valid(invalid), "Rechazar pila nula");
                invalid.baseStorage = new[] { new SavedStack { id = "desconocido", count = 1 } }; Check(!Valid(invalid), "Rechazar ID desconocido");
                invalid.baseStorage[0].id = config.shell.id; Check(!Valid(invalid), "Rechazar objetos no admitidos");
                invalid.baseStorage[0].id = fish.id; invalid.baseStorage[0].count = 0; Check(!Valid(invalid), "Rechazar cantidad cero");
                invalid.baseStorage[0].count = -1; Check(!Valid(invalid), "Rechazar cantidad negativa");
                invalid.baseStorage[0].count = fish.maxStack + 1; Check(!Valid(invalid), "Rechazar pila sobre límite");
                invalid.baseStorage = Enumerable.Range(0, GameSession.BaseStorageSlots + 1).Select(_ => new SavedStack { id = fish.id, count = 1 }).ToArray();
                Check(!Valid(invalid), "Rechazar más de 36 espacios");
                var full = Copy(stocked);
                full.baseStorage = Enumerable.Range(0, GameSession.BaseStorageSlots).Select(_ => new SavedStack { id = fish.id, count = fish.maxStack }).ToArray();
                full.inventory = new[] { new SavedStack { id = fish.id, count = 2 } };
                Apply(full); Open(); before = JsonUtility.ToJson(Capture());
                Check(!session.TransferCargo(true, fish, 1) && before == JsonUtility.ToJson(Capture()), "Base llena no pierde pesca");
                session.CloseCargo(); full.baseStorage[0].count--; Apply(full); Open(); before = JsonUtility.ToJson(Capture());
                Check(!session.TransferCargo(true, fish, 2) && before == JsonUtility.ToJson(Capture()), "Espacio parcial rechaza pila completa sin mover");
                Check(session.TransferCargo(true, fish, 1) && storage.Count(fish) == GameSession.BaseStorageSlots * fish.maxStack, "Completar pila con 36 espacios ocupados");
                session.CloseCargo(); full.inventory = Enumerable.Range(0, backpack.capacity).Select(_ => new SavedStack { id = mineral.id, count = mineral.maxStack }).ToArray();
                Apply(full); Open(); before = JsonUtility.ToJson(Capture());
                Check(!session.TransferCargo(false, fish, 1) && before == JsonUtility.ToJson(Capture()), "Mochila llena preserva almacén");
                session.CloseCargo(); Apply(stocked); Open(); diver.Rescue("Prueba");
                Check(!session.CanAccessCargo && !session.TransferCargo(false, fish, 1) && !session.PrepareBaseSupplies() && storage.Count(fish) == 2,
                    "Rescate conserva almacén y bloquea acceso residual");
                session.CloseCargo(); Apply(stocked);
                session.OpenTransit(true); Check(session.Travel(-1) && storage.Count(fish) == 2, "Viajar conserva almacén");
                session.OpenTransit(false); Check(session.Travel(0) && storage.Count(mineral) == 4, "Volver a base conserva materiales");
                var both = Copy(stocked); both.gear = both.gear.Concat(new[] { nameof(GearKind.Boat) }).Distinct().ToArray();
                both.boatCargo = new[] { new SavedStack { id = fish.id, count = 7 } }; Apply(both);
                diver.LeaveVehicle(session.Boat.transform.position + Vector3.up); Physics.SyncTransforms();
                Check(session.Boat.TryBoard(diver) && !session.OpenBaseStorage(station) && session.OpenCargo() && !session.CargoAtBase, "Embarcado accede solo a lancha");
                Check(session.ActiveCargo == session.BoatCargo && session.TransferCargo(false, fish, 1) && storage.Count(fish) == 2 && session.BoatCargo.Count(fish) == 6,
                    "Cambiar de base a lancha no mezcla recursos");
                session.CloseCargo(); Apply(both); session.SaveNow();
                var beforeDevelop = Capture(); // Capture uses canonical gear ordering, unlike the fixture's appended Boat ID.
                session.ToggleDeveloperMode();
                byte[] main = File.ReadAllBytes(store.FilePath), backup = File.ReadAllBytes(store.BackupPath);
                session.ToggleDeveloperMode(); Open(); session.TransferCargo(false, fish, 1); session.SaveNow();
                Check(main.SequenceEqual(File.ReadAllBytes(store.FilePath)) && backup.SequenceEqual(File.ReadAllBytes(store.BackupPath)), "Develop no escribe base en partida ni respaldo");
                session.ToggleDeveloperMode();
                Check(!session.CargoAtBase && session.DeveloperPrepareScenario(DeveloperScenario.FirstExpedition) && storage.Stacks.Count == 0, "Escenario reinicia almacén y panel");
                session.EndDeveloperSession();
                Check(JsonUtility.ToJson(Capture()) == JsonUtility.ToJson(beforeDevelop), "Terminar Develop restaura base y lancha separadas");
                var legacy = Copy(stocked); legacy.baseStorage = null;
                Check(Valid(legacy), "v2 anterior admite campo ausente"); Apply(legacy);
                Check(storage.Stacks.Count == 0 && session.InfrastructureLevel == 4, "Carga antigua vacía almacén conservando base");
                legacy.version = 1; legacy.infrastructureLevel = 0; legacy.treasures = legacy.equipmentUpgrades;
                legacy.discoveredZones = config.zones.Select(z => z.id).ToArray();
                legacy.puzzles = config.zones.Select(z => new SavedPuzzle { id = z.id, turns = new int[z.stonePuzzle.Count], solved = true }).ToArray();
                Check(Valid(legacy), "v1 sin almacén sigue válido"); Apply(legacy);
                Check(storage.Stacks.Count == 0 && session.SaveNow(), "Migrar v1 con almacén vacío");
                Apply(both); session.ReturnToMenu();
                Check(session.NewGame(true) && storage.Stacks.Count == 0 && session.BoatCargo.Stacks.Count == 0 && session.InfrastructureLevel == 0,
                    "Nueva partida vacía los dos almacenes y obras");
                Debug.Log("LA_FOSA_BASE_TESTS_OK · " + checks + " comprobaciones de almacén, preparación y continuidad, sin Play Mode.");
            }
            finally
            {
                if (session.DeveloperSession) session.EndDeveloperSession();
                session.CloseCargo(); Apply(original); session.SaveNow();
                if (obstacle != null) UnityEngine.Object.DestroyImmediate(obstacle);
                foreach (var view in world.GetComponentsInChildren<InfrastructureView>(true)) view.Release();
                var materials = world.GetComponentsInChildren<Renderer>(true).Select(r => r.sharedMaterial).Where(m => m != null && !UnityEditor.AssetDatabase.Contains(m)).Distinct().ToArray();
                UnityEngine.Object.DestroyImmediate(world);
                foreach (var material in materials) UnityEngine.Object.DestroyImmediate(material);
                Physics.SyncTransforms();
            }
        }
    }
}
