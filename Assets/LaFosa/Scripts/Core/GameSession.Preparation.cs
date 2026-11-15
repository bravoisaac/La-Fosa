using UnityEngine;

namespace LaFosa
{
    public sealed partial class GameSession
    {
        bool NeedsSupplies => Diver != null && (Diver.Oxygen < Diver.MaxOxygen || Diver.Health < 100);
        public bool CanPrepareBaseSupplies => CargoAtBase && CargoActionsAvailable && NeedsSupplies;
        public bool CanPrepareBoatSupplies => !CargoAtBase && CargoActionsAvailable && CanAccessBoatCargo &&
            !Diver.Underwater && Vector3.Distance(Diver.transform.position, Boat.transform.TransformPoint(Boat.SeatPosition)) <= .5f && NeedsSupplies;
        public bool CanPrepareSupplies => CargoAtBase ? CanPrepareBaseSupplies : CanPrepareBoatSupplies;
        public bool PrepareBaseSupplies() => CanPrepareBaseSupplies && PrepareSupplies();
        public bool PrepareBoatSupplies() => CanPrepareBoatSupplies && PrepareSupplies();
        public bool PrepareSupplies()
        {
            if (!CanPrepareSupplies) return false;
            Diver.RefillSupplies();
            RecordExpeditionEvent(CargoAtBase ? "base_preparation" : "boat_preparation");
            Notify("Preparado: aire y salud completos. El equipo y tus recursos se conservan.");
            return true;
        }
    }
}
