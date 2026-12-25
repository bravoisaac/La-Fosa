using System;
using System.Linq;
using UnityEngine;

namespace LaFosa
{
    public enum DeveloperScenario { FirstExpedition, FirstMining, FirstSanctuary = FirstMining }

    public sealed partial class GameSession
    {
        SaveData developerSnapshot;
        public bool DeveloperSession => developerSnapshot != null;
        public bool DeveloperMode { get; private set; }
        public bool DeveloperPanelOpen { get; private set; }
        public bool DeveloperInfiniteAir { get; private set; }
        public bool DeveloperFastMove { get; private set; }

        public void ToggleDeveloperMode()
        {
            if (Intro || Diver == null) return;
            if (!DeveloperSession)
            {
                if (!SaveNow()) { Notify("No se pudo guardar tu progreso. No se iniciaron las pruebas."); return; }
                developerSnapshot = CaptureSave();
                FinishExpeditionReport("developer_session");
            }
            DeveloperMode = !DeveloperMode;
            DeveloperPanelOpen = DeveloperMode;
            Paused = false; InventoryOpen = false; ShopOpen = false; ResetCargoPanel();
            SaveStatus = "PRUEBA TEMPORAL · los cambios no se guardan.";
            ApplyPause();
            Notify(DeveloperMode ? "DEVELOP · F1 herramientas · F2 probar como jugador" : "JUGADOR DE PRUEBA · reglas normales · F2 volver a Develop");
        }
        public void ToggleDeveloperPanel()
        {
            if (!DeveloperSession || Intro) return;
            DeveloperPanelOpen = !DeveloperPanelOpen;
            Paused = false; InventoryOpen = false; ShopOpen = false; ResetCargoPanel();
            ApplyPause();
        }
        public void EndDeveloperSession()
        {
            if (!DeveloperSession) return;
            // Keep writes blocked until the entire original progress has been restored.
            ApplySave(developerSnapshot);
            developerSnapshot = null;
            DeveloperMode = false; DeveloperPanelOpen = false;
            DeveloperInfiniteAir = false; DeveloperFastMove = false;
            SaveStatus = "Pruebas descartadas. Progreso original recuperado en la playa.";
            ApplyPause(); StartExpeditionReport("after_developer"); Notify(SaveStatus);
        }
        public void ToggleDeveloperAir() { if (DeveloperMode) DeveloperInfiniteAir = !DeveloperInfiniteAir; }
        public void ToggleDeveloperSpeed() { if (DeveloperMode) DeveloperFastMove = !DeveloperFastMove; }
        public bool DeveloperPrepareScenario(DeveloperScenario scenario)
        {
            if (!DeveloperSession || !DeveloperMode || Intro) return false;
            if (scenario != DeveloperScenario.FirstExpedition && scenario != DeveloperScenario.FirstMining) return false;
            var fresh = CreateFreshSave();
            bool sanctuary = scenario == DeveloperScenario.FirstMining;
            if (sanctuary)
            {
                fresh.gear = new[] { nameof(GearKind.MiningPick) };
                fresh.selectedTool = 0;
            }
            // Apply only to the temporary session. Never replace developerSnapshot or save to disk.
            ApplySave(fresh);
            DeveloperInfiniteAir = false; DeveloperFastMove = false;
            if (sanctuary)
            {
                var station = Config.zones[0].stationPosition;
                Diver.LeaveVehicle(station + new Vector3(0, 2, 3));
                Diver.LookAt(station + Vector3.up * 2);
                Physics.SyncTransforms();
            }
            DeveloperPanelOpen = true;
            SaveStatus = "PRUEBA TEMPORAL · escenario reiniciado sin guardar.";
            ApplyPause();
            Notify(sanctuary ? "Primera minería: pico listo junto al cobre. F2 para probar como jugador."
                : "Inicio: manos, mochila vacía y sin dinero. F2 para probar como jugador.");
            return true;
        }
        public void DeveloperAddMoney()
        {
            if (!DeveloperMode) return;
            var state = CaptureSave();
            Economy.Restore((int)Math.Min(int.MaxValue, (long)Economy.Money + 1000), state.gear);
            Notify("+ $1000 de prueba. No se guardan.");
        }
        public void DeveloperMaterials()
        {
            if (!DeveloperMode) return;
            int added = 0;
            foreach (var mineral in Config.minerals) if (Diver.Inventory.TryAdd(mineral, 10)) added++;
            Notify("Materiales de prueba: +10 de " + added + " tipos. Libera mochila si está llena; no se guardan.");
        }
        public void DeveloperEquip()
        {
            if (!DeveloperMode) return;
            var extra = new[] { GearKind.Trident, GearKind.ReinforcedHarpoon, GearKind.Net, GearKind.Fins, GearKind.OxygenTank, GearKind.MiningPick, GearKind.UnderwaterCrossbow };
            Economy.Restore(Economy.Money, CaptureSave().gear.Concat(extra.Select(g => g.ToString())).Distinct().ToArray());
            Diver.Upgrade(DeepTrenchProfile.BottomDepth, 2200);
            Diver.ApplyOxygenTank(Config.shop.oxygenBonus);
            RefreshRoutes(); Notify("Equipo de prueba preparado; las recetas conservan su progreso.");
        }
        public void DeveloperTravel(float depth)
        {
            if (!DeveloperMode) return;
            float viewOffset = Diver.View.transform.position.y - Diver.transform.position.y;
            var position = DeepTrenchProfile.Route(Mathf.Clamp(depth, 1, 1080));
            Vector3 target = depth <= 0 ? Config.spawn : position + Vector3.up * (Config.waterLevel - viewOffset);
            Diver.LeaveVehicle(target);
            Physics.SyncTransforms();
            Notify(depth <= 0 ? "Playa de prueba." : "Profundidad de prueba: " + depth.ToString("0") + " m.");
        }
    }
}
