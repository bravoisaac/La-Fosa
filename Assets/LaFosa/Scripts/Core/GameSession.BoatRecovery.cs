namespace LaFosa
{
    public sealed partial class GameSession
    {
        public string BoatRecoveryFeedback { get; private set; } = "La bodega y la propiedad se conservan.";
        public string BoatRecoveryRequirement()
        {
            if (Intro || !ShopOpen || CurrentShop != ShopKind.Construction || Paused || DeveloperPanelOpen || InventoryOpen || CargoOpen)
                return "Solicita la recuperación en el Astillero Bruma.";
            if (Diver == null || Diver.Riding != null) return "Desembarca antes de solicitar la recuperación.";
            if (Boat == null) return "Lancha no disponible.";
            return Boat.DockRecoveryRequirement();
        }
        public bool RecoverBoat()
        {
            UnityEngine.Physics.SyncTransforms();
            string requirement = BoatRecoveryRequirement();
            if (requirement.Length > 0) { BoatRecoveryFeedback = requirement; return false; }
            if (!Boat.RecoverToDock()) { BoatRecoveryFeedback = Boat.DockRecoveryRequirement(); return false; }
            MarkSaveDirty(); RecordExpeditionEvent("boat_recovery");
            bool saved = SaveNow();
            BoatRecoveryFeedback = saved ? "Lancha en el muelle, desamarrada y con toda su carga." :
                "Lancha recuperada en esta sesión. No se pudo guardar; reintenta desde pausa antes de salir.";
            Notify(BoatRecoveryFeedback); return true;
        }
    }
}
