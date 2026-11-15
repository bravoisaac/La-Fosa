using UnityEngine;

namespace LaFosa
{
    public sealed class BaseStation : Interactable
    {
        public GameSession session;
        public override string Prompt => "Almacén de base · " + session.BaseStorage.Stacks.Count + "/" +
            GameSession.BaseStorageSlots + " espacios · preparar aire y salud";
        public override void Interact(DiverController diver)
        {
            if (session != null && diver == session.Diver) session.OpenBaseStorage(this);
        }
    }
}
