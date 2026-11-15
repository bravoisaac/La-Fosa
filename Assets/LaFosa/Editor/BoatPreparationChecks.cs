using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace LaFosa.Editor
{
    public static class BoatPreparationChecks
    {
        public static void Validate(GameSession session, SaveStore store)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var capture = typeof(GameSession).GetMethod("CaptureSave", flags);
            var apply = typeof(GameSession).GetMethod("ApplySave", flags);
            SaveData Capture() => (SaveData)capture.Invoke(session, null);
            void Apply(SaveData data) => apply.Invoke(session, new object[] { data });
            var original = Capture(); var diver = session.Diver; var boat = session.Boat;
            int checks = 0;
            void Check(bool condition, string message)
            { if (!condition) throw new Exception("LA_FOSA_BOAT_PREPARATION_FAILED: " + message); checks++; }
            void Vitals(float oxygen = 15, float health = 42)
            {
                typeof(DiverController).GetProperty("Oxygen").SetValue(diver, oxygen);
                typeof(DiverController).GetProperty("Health").SetValue(diver, health);
            }
            void Board()
            {
                diver.LeaveVehicle(boat.transform.position + Vector3.up); Physics.SyncTransforms();
                if (!boat.TryBoard(diver)) throw new Exception("No se pudo embarcar para preparar salida");
            }
            try
            {
                var ready = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(original));
                ready.gear = ready.gear.Concat(new[] { nameof(GearKind.Boat), nameof(GearKind.JetSki) }).Distinct().ToArray();
                ready.boatCargo = new[] { new SavedStack { id = session.Config.fish.id, count = 3 } };
                Apply(ready); Vitals();
                Check(!session.CanPrepareSupplies && !session.PrepareBoatSupplies(), "No preparar remotamente desde playa");
                Board(); Vitals();
                Check(!session.PrepareSupplies() && diver.Oxygen == 15 && diver.Health == 42, "Requiere abrir panel B");
                Check(session.OpenCargo() && !session.CargoAtBase && session.CanPrepareBoatSupplies, "B habilita preparación en puesto de conducción");
                Check(!session.CanPrepareBaseSupplies && !session.PrepareBaseSupplies(), "La ruta de base no se usa a bordo");
                string before = JsonUtility.ToJson(Capture());
                Vector3 position = boat.transform.position, diverPosition = diver.transform.position;
                Quaternion rotation = boat.transform.rotation;
                float maxAir = diver.MaxOxygen, depth = diver.SafeDepth;
                Check(session.PrepareSupplies() && diver.Oxygen == maxAir && diver.Health == 100, "Acción común repone aire/salud en lancha");
                Check(before == JsonUtility.ToJson(Capture()) && diver.MaxOxygen == maxAir && diver.SafeDepth == depth,
                    "Conserva dinero, inventarios, equipo y guardado");
                Check(boat.transform.position == position && boat.transform.rotation == rotation && diver.transform.position == diverPosition && diver.Riding == boat,
                    "No mueve ni desembarca al jugador");
                Check(!session.CanPrepareSupplies && !session.PrepareBoatSupplies(), "Reservas completas no repiten acción");
                Vitals(maxAir, 60); Check(session.PrepareBoatSupplies() && diver.Health == 100 && diver.Oxygen == maxAir, "Reponer solo salud");
                Vitals(1, 100); Check(session.PrepareBoatSupplies() && diver.Oxygen == maxAir && diver.Health == 100, "Reponer solo aire");
                Vitals(); session.ToggleInventory(); session.OpenShop(); boat.Drive(1, 1, .1f);
                Check(!session.InventoryOpen && !session.ShopOpen && session.Blocked && Time.timeScale == 0 && boat.transform.position == position,
                    "Panel exclusivo pausa conducción");
                boat.gameObject.SetActive(false);
                Check(!session.PrepareBoatSupplies() && diver.Oxygen == 15, "Lancha inactiva no repone"); boat.gameObject.SetActive(true);
                diver.transform.localPosition += Vector3.forward * 2;
                Check(!session.PrepareBoatSupplies() && diver.Health == 42, "Requiere estar en el puesto de conducción");
                diver.transform.localPosition = boat.SeatPosition;
                boat.transform.position += Vector3.down * 5; Physics.SyncTransforms();
                Check(diver.Underwater && !session.PrepareBoatSupplies(), "No reponer bajo el agua");
                boat.transform.position = position; Physics.SyncTransforms();
                typeof(GameSession).GetMethod("OnApplicationFocus", flags).Invoke(session, new object[] { false });
                Check(!session.PrepareBoatSupplies() && diver.Oxygen == 15, "Pérdida de foco bloquea acción"); session.Resume();
                Vitals(); Check(!session.PrepareBoatSupplies(), "Cerrar/resumir invalida preparación");
                Check(session.OpenCargo(), "Reabrir bodega tras pausa");
                diver.Rescue("Prueba de rescate"); Vitals();
                Check(!session.PrepareBoatSupplies() && session.BoatCargo.Count(session.Config.fish) == 3, "Rescate conserva carga y corta preparación remota");
                session.CloseCargo(); diver.LeaveVehicle(session.JetSki.transform.position + Vector3.up);
                Check(session.JetSki.TryBoard(diver) && !session.OpenCargo() && !session.PrepareBoatSupplies(), "Moto sin preparación de lancha");
                diver.LeaveVehicle(session.Config.spawn); Apply(ready); Board();
                boat.transform.SetPositionAndRotation(SurfaceVehicle.TrenchMooringPosition(session.Config.waterLevel), Quaternion.identity); Physics.SyncTransforms();
                Check(boat.ToggleMooring() && boat.IsMoored, "Preparar también en amarre existente");
                session.OpenCargo(); Vitals(); before = JsonUtility.ToJson(Capture());
                Check(session.PrepareBoatSupplies() && boat.IsMoored && before == JsonUtility.ToJson(Capture()), "Reposición conserva amarre y carga");
                session.CloseCargo(); Check(session.SaveNow() && store.TryLoad(out _, out _), "Guardar lancha preparada");
                store.TryLoad(out var saved, out _);
                Check(session.ReturnToMenu() && session.ContinueGame() && boat.IsMoored && session.BoatCargo.Count(session.Config.fish) == 3 &&
                    diver.Riding == null && !session.CanPrepareSupplies, "Continuar conserva lancha/carga y exige embarcar de nuevo");
                Board(); session.OpenCargo(); Vitals();
                session.ToggleDeveloperMode();
                byte[] main = File.ReadAllBytes(store.FilePath), backup = File.ReadAllBytes(store.BackupPath);
                var snapshot = Capture();
                Check(!session.CargoOpen && !session.PrepareBoatSupplies(), "Panel Develop no repone mediante acción de lancha");
                session.ToggleDeveloperMode(); session.OpenCargo(); Vitals();
                Check(session.PrepareBoatSupplies(), "Jugador de prueba prepara con mismas reglas"); session.SaveNow();
                Check(main.SequenceEqual(File.ReadAllBytes(store.FilePath)) && backup.SequenceEqual(File.ReadAllBytes(store.BackupPath)), "Preparar en prueba no modifica principal/respaldo");
                session.EndDeveloperSession();
                Check(JsonUtility.ToJson(Capture()) == JsonUtility.ToJson(snapshot) && !session.CargoOpen, "Salir de Develop restaura progreso y cierra preparación");
                var unowned = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(saved));
                unowned.gear = unowned.gear.Where(g => g != nameof(GearKind.Boat)).ToArray(); unowned.boatCargo = null;
                unowned.vehicles.First(v => v.id == nameof(GearKind.Boat)).moored = false;
                Apply(unowned); Vitals();
                Check(!session.OpenCargo() && !session.PrepareBoatSupplies(), "Sin propiedad no hay preparación");
                Debug.Log("LA_FOSA_BOAT_PREPARATION_TESTS_OK · " + checks + " comprobaciones de preparación a bordo, sin Play Mode.");
            }
            finally
            {
                if (session.DeveloperSession) session.EndDeveloperSession();
                session.CloseCargo(); Apply(original); session.SaveNow();
            }
        }
    }
}
