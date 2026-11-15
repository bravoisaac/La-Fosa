using UnityEngine;

namespace LaFosa
{
    public sealed partial class GameSession
    {
        public const int BaseStorageSlots = 36;
        public Inventory BaseStorage { get; private set; }
        BaseStation activeBaseStation;
        public bool CargoAtBase => CargoOpen && activeBaseStation != null;
        public Inventory ActiveCargo => CargoAtBase ? BaseStorage : BoatCargo;
        public bool CanUseBaseStation(BaseStation station)
        {
            if (Intro || InfrastructureLevel < 4 || Diver == null || Diver.Riding != null || Diver.Underwater ||
                station == null || station.session != this || !station.isActiveAndEnabled) return false;
            Vector3 origin = Diver.View.transform.position;
            Vector3 direction = station.transform.position - origin;
            float distance = direction.magnitude;
            if (distance < .01f || distance > 4.5f) return false;
            return Physics.Raycast(origin, direction / distance, out var hit, distance + .05f, ~0, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<BaseStation>() == station;
        }
        public bool OpenBaseStorage(BaseStation station)
        {
            if (Blocked || !CanUseBaseStation(station)) return false;
            activeBaseStation = station; CargoOpen = true; ApplyPause(); return true;
        }
        void ResetCargoPanel() { CargoOpen = false; activeBaseStation = null; }
    }
}
