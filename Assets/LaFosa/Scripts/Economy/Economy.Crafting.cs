using System;

namespace LaFosa
{
    public sealed partial class Economy
    {
        public string CraftRequirement(CraftingRecipe recipe)
        {
            if (recipe == null || Array.IndexOf(session.Config.recipes, recipe) < 0 || recipe.price <= 0 ||
                (recipe.craftsTool ? recipe.tool != GearKind.UnderwaterCrossbow || recipe.upgrade != null : recipe.upgrade == null)) return "Receta no disponible";
            if (HasCrafted(recipe)) return "FABRICADO";
            if (recipe.craftsTool)
            {
                if (!Has(GearKind.ReinforcedHarpoon)) return "Primero compra el arpón en Don Lucho";
            }
            else
            {
                int index = Array.IndexOf(session.Config.zones, recipe.upgrade);
                if (index < 0) return "Receta no disponible";
                if (index > 0 && !session.HasUpgrade(session.Config.zones[index - 1])) return "Fabrica el equipo anterior";
            }
            if (!session.Diver.Inventory.HasIngredients(recipe.ingredients)) return "Faltan minerales";
            if (Money < recipe.price) return "Faltan $" + (recipe.price - Money);
            return "";
        }
        public bool Craft(CraftingRecipe recipe)
        {
            if (!session.ShopOpen || session.CurrentShop != ShopKind.Diving) return Reject("Fabrica tu equipo en Marea · Buceo.");
            string requirement = CraftRequirement(recipe);
            if (requirement.Length > 0) return Reject(requirement);
            // All preconditions are checked before consuming; a failed recipe spends nothing.
            if (!session.Diver.Inventory.TryConsume(recipe.ingredients)) return Reject("Los materiales cambiaron. Revisa la mochila.");
            Money -= recipe.price;
            if (recipe.craftsTool)
            {
                owned.Add(recipe.tool);
                session.Diver.GetComponent<HarpoonGun>()?.SelectTool(4);
            }
            else session.CompleteCraft(recipe.upgrade);
            session.RecordExpeditionEvent("craft", recipe.craftsTool ? recipe.tool.ToString() : recipe.upgrade.id);
            Feedback = "Fabricaste " + recipe.title + (recipe.craftsTool ? ". Tecla 5 · mantener clic derecho para apuntar." : ". Equipo mejorado para " + recipe.upgrade.unlockedDepth + " m.");
            session.SaveNow(); return true;
        }
        public bool HasCrafted(CraftingRecipe recipe) => recipe != null && (recipe.craftsTool ? Has(recipe.tool) : session.HasUpgrade(recipe.upgrade));
    }
}
