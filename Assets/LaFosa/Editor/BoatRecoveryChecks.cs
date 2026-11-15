using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace LaFosa.Editor
{
    public static class BoatRecoveryChecks
    {
        public static void Validate(GameSession session, SaveStore store)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var capture = typeof(GameSession).GetMethod("CaptureSave", flags);
            var apply = typeof(GameSession).GetMethod("ApplySave", flags);
            var storeField = typeof(GameSession).GetField("saveStore", flags);
            SaveData Capture() => (SaveData)capture.Invoke(session, null);
            void Apply(SaveData data) => apply.Invoke(session, new object[] { data });
            SaveData Copy(SaveData data) => JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));
            var original = Capture(); var boat = session.Boat; var diver = session.Diver;
            var oldHullSize = boat.hullSize;
            var world = new GameObject("Muelle real de prueba de recuperación"); world.transform.SetParent(session.transform);
            GameObject obstacle = null; BoxCollider boatCollider = null, skiCollider = null;
            int checks = 0;
            void Check(bool condition, string message)
            { if (!condition) throw new Exception("LA_FOSA_RECOVERY_FAILED: " + message); checks++; }
            void Open() { session.OpenShop(ShopKind.Construction); }
            Vector3 dock = SurfaceVehicle.BoatDockPosition(session.Config.waterLevel);
            try
            {
                var builder = new WorldBuilder(world.transform, session.Config);
                typeof(WorldBuilder).GetMethod("BuildCoast", flags).Invoke(builder, null);
                builder.BuildInfrastructure(session);
                boat.hullSize = new Vector3(2.2f, .8f, 4.8f);
                boatCollider = boat.gameObject.AddComponent<BoxCollider>(); boatCollider.center = Vector3.up * .25f; boatCollider.size = boat.hullSize;
                skiCollider = session.JetSki.gameObject.AddComponent<BoxCollider>(); skiCollider.center = Vector3.up * .25f; skiCollider.size = new Vector3(1.5f, 1, 3.4f);
                var owned = Copy(original);
                owned.gear = owned.gear.Concat(new[] { nameof(GearKind.Boat), nameof(GearKind.JetSki) }).Distinct().ToArray();
                owned.infrastructureLevel = 5; owned.automaticFish = new int[2]; owned.fishingProgress = new float[2];
                owned.boatCargo = new[] { new SavedStack { id = session.Config.fish.id, count = 7 }, new SavedStack { id = session.Config.minerals[0].id, count = 3 } };
                owned.baseStorage = new[] { new SavedStack { id = session.Config.minerals[1].id, count = 2 } };
                var savedBoat = owned.vehicles.First(v => v.id == nameof(GearKind.Boat));
                savedBoat.position = SurfaceVehicle.TrenchMooringPosition(session.Config.waterLevel); savedBoat.yaw = 0; savedBoat.moored = true;
                Apply(owned); Physics.SyncTransforms();
                string before = JsonUtility.ToJson(Capture());
                Check(!session.RecoverBoat() && before == JsonUtility.ToJson(Capture()), "Fuera del astillero no recupera");
                session.OpenShop(ShopKind.Fishing);
                Check(!session.RecoverBoat(), "Otros comercios no recuperan"); session.CloseShop();
                var counter = world.GetComponentsInChildren<ShopCounter>().Single(c => c.shop == ShopKind.Construction);
                diver.LeaveVehicle(counter.transform.position + Vector3.forward * 3); Physics.SyncTransforms(); counter.Interact(diver);
                Check(session.ShopOpen && session.CurrentShop == ShopKind.Construction && session.BoatRecoveryRequirement().Length == 0,
                    "Mostrador real habilita recuperación con muelle y obras construidas");
                before = JsonUtility.ToJson(Capture());
                var boatObject = boat.gameObject; int vehicles = session.GetComponentsInChildren<SurfaceVehicle>(true).Length;
                Vector3 playerPosition = diver.transform.position; float oxygen = diver.Oxygen, health = diver.Health;
                var expected = Capture(); var expectedBoat = expected.vehicles.First(v => v.id == nameof(GearKind.Boat));
                expectedBoat.position = dock; expectedBoat.yaw = 0; expectedBoat.moored = false;
                Check(session.RecoverBoat() && boat.transform.position == dock && !boat.IsMoored, "Devuelve a entrega inicial y suelta amarre");
                Check(JsonUtility.ToJson(Capture()) == JsonUtility.ToJson(expected), "Solo cambian posición, orientación y amarre; todas las cargas y propiedad intactas");
                Check(boat.gameObject == boatObject && vehicles == session.GetComponentsInChildren<SurfaceVehicle>(true).Length, "Reutiliza misma lancha sin duplicarla");
                Check(diver.transform.position == playerPosition && diver.Oxygen == oxygen && diver.Health == health && diver.Riding == null,
                    "No mueve ni cura al jugador");
                Check(store.TryLoad(out var recovered, out _) && JsonUtility.ToJson(recovered) == JsonUtility.ToJson(expected), "Recuperación guardada inmediatamente");
                before = JsonUtility.ToJson(Capture()); byte[] savedBytes = File.ReadAllBytes(store.FilePath);
                Check(!session.RecoverBoat() && before == JsonUtility.ToJson(Capture()) && savedBytes.SequenceEqual(File.ReadAllBytes(store.FilePath)),
                    "Repetir en muelle no modifica estado ni archivo");
                Check(session.ReturnToMenu() && session.ContinueGame() && boat.transform.position == dock && !boat.IsMoored &&
                    session.BoatCargo.Count(session.Config.fish) == 7, "Continuar conserva ubicación y bodega");
                diver.LeaveVehicle(dock + Vector3.up); Physics.SyncTransforms();
                Check(boat.TryBoard(diver), "Lancha recuperada permite embarcar");
                session.OpenCargo();
                Check(!session.RecoverBoat() && session.BoatCargo.Count(session.Config.fish) == 7, "No recuperar desde bodega ni con jugador embarcado");
                session.CloseCargo();
                boat.Drive(1, 0, .1f);
                Check(boat.transform.position.z > dock.z, "Puede navegar tras recuperación");
                Check(boat.Disembark(), "Puede desembarcar en muelle despejado");
                Apply(owned); Open(); obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obstacle.transform.position = dock + Vector3.up; obstacle.transform.localScale = Vector3.one;
                before = JsonUtility.ToJson(Capture()); savedBytes = File.ReadAllBytes(store.FilePath);
                Check(!session.RecoverBoat() && before == JsonUtility.ToJson(Capture()) && boat.IsMoored && savedBytes.SequenceEqual(File.ReadAllBytes(store.FilePath)),
                    "Obstáculo en llegada conserva lancha amarrada, cargas y archivo");
                UnityEngine.Object.DestroyImmediate(obstacle); obstacle = null; Physics.SyncTransforms();
                session.JetSki.transform.position = dock;
                Check(!session.RecoverBoat() && boat.IsMoored, "Moto aparcada bloquea llegada");
                session.JetSki.transform.position = owned.vehicles.First(v => v.id == nameof(GearKind.JetSki)).position;
                diver.LeaveVehicle(dock + Vector3.up); Physics.SyncTransforms();
                Check(!session.RecoverBoat() && boat.IsMoored, "Buzo ocupando llegada bloquea recuperación");
                diver.LeaveVehicle(session.Config.spawn); Physics.SyncTransforms();
                Check(session.RecoverBoat(), "Despejar llegada permite recuperar sin perder amarre antes de tiempo");
                Apply(owned); session.CloseShop(); diver.LeaveVehicle(boat.transform.position + Vector3.up); Physics.SyncTransforms();
                Check(boat.TryBoard(diver), "Preparar pasajero para rechazo");
                diver.transform.SetParent(session.transform, true); // Simulate a stale passenger without clearing the vehicle's ownership of it.
                typeof(DiverController).GetProperty("Riding").SetValue(diver, null);
                Open(); before = JsonUtility.ToJson(Capture());
                Check(!session.RecoverBoat() && before == JsonUtility.ToJson(Capture()), "No mueve una lancha que conserva pasajero");
                boat.ClearPassenger(); Apply(owned); Open();
                typeof(GameSession).GetMethod("OnApplicationFocus", flags).Invoke(session, new object[] { false });
                Check(!session.RecoverBoat(), "Pausa por pérdida de foco bloquea recuperación"); session.Resume();
                var unowned = Copy(owned); unowned.gear = unowned.gear.Where(g => g != nameof(GearKind.Boat)).ToArray();
                unowned.boatCargo = null; unowned.vehicles.First(v => v.id == nameof(GearKind.Boat)).moored = false;
                Apply(unowned); Open(); before = JsonUtility.ToJson(Capture());
                Check(!session.RecoverBoat() && before == JsonUtility.ToJson(Capture()) && !boat.gameObject.activeSelf, "Sin compra no regala embarcación");
                Apply(owned); Open(); boat.gameObject.SetActive(false);
                Check(session.RecoverBoat() && boat.gameObject.activeSelf && session.BoatCargo.Count(session.Config.fish) == 7, "Lancha propia inactiva se recupera sin perder bodega");
                Apply(owned); session.SaveNow(); Open();
                savedBytes = File.ReadAllBytes(store.FilePath);
                storeField.SetValue(session, new SaveStore(store.FilePath, _ => false));
                Check(session.RecoverBoat() && session.SaveFailed && boat.transform.position == dock && session.BoatRecoveryFeedback.Contains("No se pudo guardar"),
                    "Fallo de escritura conserva recuperación en memoria y avisa");
                Check(savedBytes.SequenceEqual(File.ReadAllBytes(store.FilePath)) && session.BoatCargo.Count(session.Config.fish) == 7, "Fallo no altera archivo anterior ni pierde carga");
                storeField.SetValue(session, store);
                Check(session.SaveNow() && !session.SaveFailed && store.TryLoad(out recovered, out _) && recovered.vehicles.First(v => v.id == nameof(GearKind.Boat)).position == dock,
                    "Reintento persiste recuperación pendiente");
                Apply(owned); session.CloseShop(); session.SaveNow(); var baseline = Capture(); session.ToggleDeveloperMode();
                savedBytes = File.ReadAllBytes(store.FilePath); byte[] backup = File.ReadAllBytes(store.BackupPath);
                session.ToggleDeveloperMode(); Open();
                Check(session.RecoverBoat() && boat.transform.position == dock, "Recuperación en Jugador de prueba");
                Check(savedBytes.SequenceEqual(File.ReadAllBytes(store.FilePath)) && backup.SequenceEqual(File.ReadAllBytes(store.BackupPath)), "Develop preserva principal/respaldo");
                session.EndDeveloperSession();
                Check(JsonUtility.ToJson(Capture()) == JsonUtility.ToJson(baseline) && boat.IsMoored, "Salir de Develop restaura posición, amarre y bodega anteriores");
                session.ReturnToMenu();
                Check(session.NewGame(true) && !session.Economy.Has(GearKind.Boat) && session.BoatCargo.Stacks.Count == 0, "Nueva partida elimina propiedad y carga previas");
                Open(); Check(!session.RecoverBoat(), "Nueva partida no recupera lancha de otra expedición");
                Debug.Log("LA_FOSA_RECOVERY_TESTS_OK · " + checks + " comprobaciones de recuperación, colisiones y guardado, sin Play Mode.");
            }
            finally
            {
                storeField.SetValue(session, store);
                if (session.DeveloperSession) session.EndDeveloperSession();
                boat.ClearPassenger(); session.CloseShop(); session.Resume(); Apply(original); session.SaveNow();
                if (obstacle != null) UnityEngine.Object.DestroyImmediate(obstacle);
                if (boatCollider != null) UnityEngine.Object.DestroyImmediate(boatCollider);
                if (skiCollider != null) UnityEngine.Object.DestroyImmediate(skiCollider);
                boat.hullSize = oldHullSize;
                foreach (var view in world.GetComponentsInChildren<InfrastructureView>(true)) view.Release();
                var materials = world.GetComponentsInChildren<Renderer>(true).Select(r => r.sharedMaterial).Where(m => m != null && !UnityEditor.AssetDatabase.Contains(m)).Distinct().ToArray();
                var meshes = world.GetComponentsInChildren<MeshFilter>(true).Select(m => m.sharedMesh).Where(m => m != null && m.name == "Octaedro low poly").Distinct().ToArray();
                UnityEngine.Object.DestroyImmediate(world);
                foreach (var material in materials) UnityEngine.Object.DestroyImmediate(material);
                foreach (var mesh in meshes) UnityEngine.Object.DestroyImmediate(mesh);
                Physics.SyncTransforms();
            }
        }
    }
}
