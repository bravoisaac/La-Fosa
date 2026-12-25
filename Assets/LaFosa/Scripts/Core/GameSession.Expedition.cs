using System.Linq;
using UnityEngine;

namespace LaFosa
{
    // Earlier values retained for compatibility with diagnostic tooling; puzzle steps are no longer used.
    public enum ExpeditionStep { Fishing, Sell, BuyTrident, Puzzle, ActivateSeal, ClaimTreasure, Return, Descend, Complete, Surface, FreeSpace, BuyPick, Mine, Craft }
    public readonly struct ExpeditionObjective
    {
        public readonly ExpeditionStep Step;
        public readonly string Title, Hint, Marker;
        public readonly Vector3 Destination;
        public ExpeditionObjective(ExpeditionStep step, string title, string hint, string marker, Vector3 destination)
        { Step = step; Title = title; Hint = hint; Marker = marker; Destination = destination; }
    }
    public sealed partial class GameSession
    {
        public static readonly Vector3 CabinWaypoint = new Vector3(-12, 4.3f, -18.8f);
        public Vector3 FishingWaypoint => new Vector3(0, Config.waterLevel - 1.8f, 14);
        bool firstReturnPending;
        FishAgent[] guideFish;
        public int TridentPrice => Config.shop.offers.First(o => o.gear == GearKind.Trident).price;
        public int MiningPickPrice => Config.shop.offers.First(o => o.gear == GearKind.MiningPick).price;
        internal void MarkMineralTrip() { firstReturnPending = true; }
        void UpdateExpeditionReturn()
        {
            if (firstReturnPending && !Diver.Underwater && Vector3.Distance(Diver.transform.position, Config.spawn) < 12)
            {
                ReportExpeditionReturn(); firstReturnPending = false;
                Notify("Minerales recuperados. Marea fabrica trajes; el Astillero construye obras. La Veta compra minerales.");
            }
        }
        public ExpeditionObjective ExpeditionObjective()
        {
            if (Diver.NeedsAirReturn)
                return new ExpeditionObjective(ExpeditionStep.Surface, "Recupera aire", "Sigue las luces hacia arriba con ESPACIO. Rodea las bóvedas. R te rescata conservando la mochila.", "", Vector3.zero);
            if (Diver.Depth >= 1094)
                return new ExpeditionObjective(ExpeditionStep.Complete, "Corazón alcanzado", "Llegaste a la cámara del fondo. Recoge cristal y sigue las luces hacia la superficie.", "", Vector3.zero);
            if (Diver.Depth >= 88 || (Complete && ExploredDepth < 1094))
                return new ExpeditionObjective(ExpeditionStep.Complete, "Desciende al Corazón", "Fondo a 1100 m. Sigue las balizas turquesa o ámbar. Cruza de pared a pared. M muestra la ruta. Récord " + ExploredDepth.ToString("0") + " m.", "", Vector3.zero);
            if (Complete && InfrastructureLevel < Config.infrastructure.Length)
                return new ExpeditionObjective(ExpeditionStep.Craft, "Amplía la ciudad y el muelle", "Visita Astillero Bruma: dinero y minerales construyen el muelle, dos zonas de pesca automática y una base con enlace a la ciudad y descensor.", "", new Vector3(13, 4, -34));
            if (Complete)
                return new ExpeditionObjective(ExpeditionStep.Complete, "Explora la fosa profunda", "Equipo abisal fabricado. Explora hasta 1100 m, pesca y recoge cristal del fondo. Vigila presión y reserva de regreso.", "", Vector3.zero);
            bool hasPick = Economy.Has(GearKind.MiningPick);
            var recipe = Config.recipes.First(r => !r.craftsTool && r.upgrade == Config.zones[CraftedUpgrades]);
            int price = hasPick ? recipe.price : MiningPickPrice;
            if (hasPick && !Diver.Inventory.HasIngredients(recipe.ingredients))
            {
                if (Diver.Inventory.Stacks.Count >= Diver.Inventory.capacity)
                    return new ExpeditionObjective(ExpeditionStep.FreeSpace, "Prepara espacio para mineral", "Vende pesca en la caleta o descarta una pila desde TAB. El pico extrae tres unidades por depósito.", "", CabinWaypoint);
                string materials = string.Join(" · ", recipe.ingredients.Select(i => i.item.displayName + " " + Diver.Inventory.Count(i.item) + "/" + i.amount));
                return new ExpeditionObjective(ExpeditionStep.Mine, "Minerales para " + recipe.title,
                    materials + ". Cobre a 24 m, hierro a 52 m y cristal a 88 m. Acércate a las vetas brillantes y pulsa E. Después fabrica en Marea · Buceo ($" + recipe.price + ").", "", recipe.upgrade.stationPosition);
            }
            if (Economy.Money >= price)
                return new ExpeditionObjective(hasPick ? ExpeditionStep.Craft : ExpeditionStep.BuyPick,
                    hasPick ? "Fabrica tu siguiente equipo" : "Compra el pico submarino",
                    hasPick ? "Tienes dinero y minerales. E en Marea · Buceo → FABRICAR EQUIPO → " + recipe.title + ". La mejora se equipa automáticamente."
                    : "E en La Veta · Minería → Pico submarino ($" + MiningPickPrice + "). El tridente es opcional para pescar a mayor distancia.", "", CabinWaypoint);
            if (Economy.FishCount > 0 && (Economy.Money + Economy.SaleValue >= price || Diver.Inventory.Stacks.Count >= Diver.Inventory.capacity))
                return new ExpeditionObjective(ExpeditionStep.Sell, "Vende tu pesca", "Llevas $" + Economy.SaleValue + " en peces. E en Don Lucho y VENDER. Reserva minerales para trajes y obras; puedes vender excedentes en La Veta.", "", CabinWaypoint);
            if (Diver.Inventory.Stacks.Count >= Diver.Inventory.capacity)
                return new ExpeditionObjective(ExpeditionStep.FreeSpace, "Haz espacio para pescar", "TAB abre la mochila. Conserva minerales para la receta; vende peces o descarta una pila.", "", CabinWaypoint);
            return new ExpeditionObjective(ExpeditionStep.Fishing, "Pesca para financiar tu equipo",
                "CLIC junto a peces de la orilla: manos a 1,6 m. Faltan $" + Mathf.Max(0, price - Economy.Money - (int)Economy.SaleValue) + " en pesca para " + (hasPick ? recipe.title : "el pico") + ". Vende en la caleta; ESPACIO sube a respirar.", "", FishingWaypoint);
        }
    }
}
