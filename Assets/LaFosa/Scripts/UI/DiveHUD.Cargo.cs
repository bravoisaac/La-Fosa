using UnityEngine;

namespace LaFosa
{
    public sealed partial class DiveHUD
    {
        Vector2 backpackScroll, cargoScroll;
        void Cargo()
        {
            bool atBase = session.CargoAtBase;
            DimWorld(new Color(0, .025f, .045f, .85f));
            Panel(220, 175, 1160, 640);
            Text(atBase ? "BASE · ALMACÉN Y PREPARACIÓN" : "LANCHA · BODEGA Y PREPARACIÓN", 250, 195, 1090, 44, 30, Color.white);
            Text("Solo pesca y minerales · Cada pila respeta su límite · " + (atBase ? "La expedición está en pausa." : "La navegación está en pausa."), 250, 248, 1090, 30, 16, Muted);
            CargoColumn(session.Diver.Inventory, true, 250, ref backpackScroll);
            CargoColumn(session.ActiveCargo, false, 825, ref cargoScroll);
            {
                var diver = session.Diver;
                Text("AIRE " + Mathf.CeilToInt(diver.Oxygen) + " / " + Mathf.CeilToInt(diver.MaxOxygen) + " u   ·   SALUD " +
                    Mathf.CeilToInt(diver.Health) + "%   ·   EQUIPO " + diver.SafeDepth + " m", 250, 663, 1090, 26, 18, Mint);
                Text(atBase ? "Preparación gratuita en superficie. Conservas el equipo y los recursos." :
                    "Prepara la inmersión desde el puesto de conducción. Sin coste ni consumibles.", 250, 702, 720, 35, 15, Muted);
                GUI.enabled = session.CanPrepareSupplies;
                if (Button(diver.Oxygen >= diver.MaxOxygen && diver.Health >= 100 ? "RESERVAS COMPLETAS" : "REPONER AIRE Y SALUD", 1020, 697, 320, 40))
                    session.PrepareSupplies();
                GUI.enabled = true;
            }
            Text("Retira los recursos a la mochila para vender o fabricar en la ciudad.", 250, 745, 690, 48, 16, Mint);
            if (Button("CERRAR  [B / ESC]", 1020, 749, 320, 44)) session.CloseCargo();
        }
        void CargoColumn(Inventory inventory, bool deposit, float x, ref Vector2 scroll)
        {
            Text((deposit ? "MOCHILA" : session.CargoAtBase ? "ALMACÉN" : "BODEGA") + "  " + inventory.Stacks.Count + " / " + inventory.capacity + " espacios", x, 292, 510, 34, 21, Mint);
            const float height = 310;
            var viewport = new Rect(x, 340, 515, height);
            scroll = GUI.BeginScrollView(viewport, scroll, new Rect(0, 0, 490, Mathf.Max(height, inventory.Stacks.Count * 76)));
            try
            {
                if (inventory.Stacks.Count == 0) Text("Sin carga", 15, 18, 450, 40, 18, Muted);
                for (int i = 0; i < inventory.Stacks.Count; i++)
                {
                    var stack = inventory.Stacks[i]; float y = i * 76;
                    RectColor(0, y, 490, 69, new Color(.065f, .14f, .17f));
                    RectColor(0, y, 3, 69, stack.item.color);
                    Text(stack.item.displayName, 12, y + 6, 240, 38, 16, Color.white);
                    Text(stack.count + " / " + Mathf.Max(1, stack.item.maxStack) + " por pila", 12, y + 44, 240, 22, 13, Muted);
                    if (!session.IsCargoItem(stack.item))
                    { Text("Solo en mochila", 266, y + 24, 214, 32, 14, Muted); continue; }
                    GUI.enabled = session.CanTransferCargo(deposit, stack.item, 1);
                    bool one = Button((deposit ? "Guardar" : "Retirar") + " 1", 262, y + 9, 108, 48);
                    GUI.enabled = session.CanTransferCargo(deposit, stack.item, stack.count);
                    bool pile = Button("Pila (" + stack.count + ")", 377, y + 9, 103, 48);
                    GUI.enabled = true;
                    if (one || pile)
                    { session.TransferCargo(deposit, stack.item, one ? 1 : stack.count); break; }
                }
            }
            finally { GUI.enabled = true; GUI.EndScrollView(); }
        }
    }
}
