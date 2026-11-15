using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace LaFosa.Editor
{
    public static class CrossbowChecks
    {
        public static void Validate(GameSession session, SaveStore store)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var capture = typeof(GameSession).GetMethod("CaptureSave", flags);
            var apply = typeof(GameSession).GetMethod("ApplySave", flags);
            var validate = typeof(GameSession).GetMethod("ValidateSave", flags);
            var freshMethod = typeof(GameSession).GetMethod("CreateFreshSave", flags);
            var gun = session.Diver.GetComponent<HarpoonGun>(); var diver = session.Diver;
            SaveData Capture() => (SaveData)capture.Invoke(session, null);
            void Apply(SaveData state) => apply.Invoke(session, new object[] { state });
            SaveData Copy(SaveData state) => JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(state));
            bool Valid(SaveData state) => (bool)validate.Invoke(session, new object[] { state });
            var original = Capture(); float fov = diver.View.fieldOfView; int capacity = diver.Inventory.capacity;
            var root = new GameObject("Pruebas de ballesta sin jugar"); root.transform.SetParent(session.transform);
            var recipe = session.Config.recipes.Single(r => r.craftsTool && r.tool == GearKind.UnderwaterCrossbow);
            int checks = 0;
            void Check(bool condition, string message)
            { if (!condition) throw new Exception("LA_FOSA_CROSSBOW_FAILED: " + message); checks++; }
            void Ready() => typeof(HarpoonGun).GetField("nextShot", flags).SetValue(gun, 0f);
            FishAgent Fish(float distance)
            {
                var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere); obj.name = "Pez de prueba"; obj.transform.SetParent(root.transform);
                obj.transform.position = diver.View.transform.position + diver.View.transform.forward * distance;
                var fish = obj.AddComponent<FishAgent>(); fish.item = session.Config.fish; Physics.SyncTransforms(); return fish;
            }
            try
            {
                var fresh = (SaveData)freshMethod.Invoke(session, null); Apply(fresh);
                Check(Valid(fresh) && !gun.SelectTool(4) && gun.SelectedTool == 0, "Partida anterior sin ballesta sigue válida y no permite seleccionarla");
                Check(!gun.SelectTool(-1) && !gun.SelectTool(5), "Selecciones fuera de rango rechazadas");
                fresh = Capture(); // Normalize absent optional arrays before cloning via JsonUtility.
                var prepared = Copy(fresh); prepared.money = 1000;
                prepared.inventory = recipe.ingredients.Select(i => new SavedStack { id = i.item.id, count = i.amount }).ToArray();
                Apply(prepared); session.OpenShop(ShopKind.Diving); string before = JsonUtility.ToJson(Capture());
                Check(!session.Economy.Craft(recipe) && before == JsonUtility.ToJson(Capture()), "Sin arpón no cobra ni consume");
                prepared.gear = new[] { nameof(GearKind.Trident), nameof(GearKind.ReinforcedHarpoon) };
                Apply(prepared); session.OpenShop(ShopKind.Fishing); before = JsonUtility.ToJson(Capture());
                Check(!session.Economy.Craft(recipe) && before == JsonUtility.ToJson(Capture()), "Comercio incorrecto no fabrica");
                session.CloseShop(); Check(!session.Economy.Craft(recipe), "Taller cerrado no fabrica");
                var missing = Copy(prepared); missing.inventory = missing.inventory.Take(1).ToArray();
                Apply(missing); session.OpenShop(ShopKind.Diving); before = JsonUtility.ToJson(Capture());
                Check(!session.Economy.Craft(recipe) && before == JsonUtility.ToJson(Capture()), "Falta hierro: no consume cobre ni dinero");
                missing = Copy(prepared); missing.money = recipe.price - 1;
                Apply(missing); session.OpenShop(ShopKind.Diving); before = JsonUtility.ToJson(Capture());
                Check(!session.Economy.Craft(recipe) && before == JsonUtility.ToJson(Capture()), "Falta dinero: no consume materiales");
                Apply(prepared); session.OpenShop(ShopKind.Diving);
                Check(!session.Economy.Craft(new CraftingRecipe { craftsTool = true, tool = recipe.tool, price = 1, ingredients = recipe.ingredients }), "Receta ajena rechazada");
                float depth = diver.SafeDepth, air = diver.MaxOxygen;
                Check(session.Economy.Craft(recipe) && session.Economy.Has(GearKind.UnderwaterCrossbow) && gun.SelectedTool == 4, "Fabrica y equipa ballesta después del arpón");
                Check(session.Economy.Money == prepared.money - recipe.price && diver.Inventory.Stacks.Count == 0, "Costes exactos completos; herramienta no ocupa mochila");
                Check(diver.SafeDepth == depth && diver.MaxOxygen == air && session.CraftedUpgrades == 0, "Ballesta independiente del orden y propiedades de trajes");
                before = JsonUtility.ToJson(Capture());
                Check(!session.Economy.Craft(recipe) && before == JsonUtility.ToJson(Capture()), "Fabricación única sin cobrar de nuevo");
                Check(store.TryLoad(out var saved, out _) && saved.selectedTool == 4 && saved.gear.Contains(nameof(GearKind.UnderwaterCrossbow)), "Guardado inmediato de propiedad y selección");
                Check(session.ReturnToMenu() && session.ContinueGame() && before == JsonUtility.ToJson(Capture()), "Continuar restaura receta, costes y selección");
                var invalid = Copy(saved); invalid.gear = invalid.gear.Where(g => g != nameof(GearKind.UnderwaterCrossbow)).ToArray();
                Check(!Valid(invalid), "Guardado no selecciona ballesta sin propiedad");
                invalid = Copy(saved); invalid.gear = invalid.gear.Where(g => g != nameof(GearKind.ReinforcedHarpoon)).ToArray();
                Check(!Valid(invalid), "Guardado no salta requisito de arpón");
                invalid = Copy(saved); invalid.selectedTool = 5; Check(!Valid(invalid), "Guardado rechaza herramienta desconocida");
                Apply(prepared); session.SaveNow(); before = JsonUtility.ToJson(Capture());
                session.ToggleDeveloperMode(); var baseline = File.ReadAllBytes(store.FilePath); var backup = File.ReadAllBytes(store.FilePath + ".bak");
                session.OpenShop(ShopKind.Diving);
                Check(session.Economy.Craft(recipe) && session.Economy.Has(GearKind.UnderwaterCrossbow), "Fabricación durante Develop");
                Check(baseline.SequenceEqual(File.ReadAllBytes(store.FilePath)) && backup.SequenceEqual(File.ReadAllBytes(store.FilePath + ".bak")), "Develop no modifica partida ni respaldo");
                session.EndDeveloperSession();
                Check(JsonUtility.ToJson(Capture()) == before, "Salir de Develop restaura materiales, dinero y selección");
                session.ToggleDeveloperMode(); session.DeveloperEquip();
                Check(session.Economy.Has(GearKind.UnderwaterCrossbow), "Equipo de prueba incluye ballesta"); session.EndDeveloperSession();

                Apply(saved); session.Resume();
                gun.toolModels = new WorldBuilder(root.transform, session.Config).BuildFishingTools(diver.View.transform);
                typeof(HarpoonGun).GetMethod("Start", flags).Invoke(gun, null); gun.SelectTool(4);
                Check(gun.toolModels.Length == 5 && gun.toolModels[4].activeSelf && gun.toolModels.Take(4).All(m => !m.activeSelf), "Modelo propio visible solo al seleccionarlo");
                Check(gun.EffectiveRange == 60 && gun.EffectiveCooldown == 2, "Alcance y recarga diferenciados");
                gun.SetAim(true); Ready(); gun.Fire();
                Check(!gun.Aiming && gun.ReadyIn == 0, "En superficie no apunta ni dispara");
                diver.LeaveVehicle(new Vector3(80, -10, 80)); diver.View.transform.rotation = Quaternion.identity; Physics.SyncTransforms();
                gun.SetAim(true); Check(gun.Aiming && Mathf.Approximately(diver.View.fieldOfView, fov * .5f), "Mira reduce campo visual bajo el agua");
                gun.SetAim(true); Check(Mathf.Approximately(diver.View.fieldOfView, fov * .5f), "Mantener mira no acumula zoom");
                gun.SetAim(false); Check(!gun.Aiming && Mathf.Approximately(diver.View.fieldOfView, fov), "Soltar restaura campo visual");
                gun.SetAim(true); gun.SelectTool(2); Check(!gun.Aiming && Mathf.Approximately(diver.View.fieldOfView, fov), "Cambiar herramienta restaura cámara");
                gun.SelectTool(4); gun.SetAim(true); session.ToggleInventory(); Ready(); gun.Fire();
                Check(!gun.Aiming && diver.View.fieldOfView == fov && gun.ReadyIn == 0, "Panel cancela mira y bloquea disparo"); session.ToggleInventory();
                gun.SetAim(true);
                typeof(HarpoonGun).GetMethod("OnDisable", flags).Invoke(gun, null); // Editor checks invoke lifecycle callbacks explicitly, like Start above.
                Check(!gun.Aiming && diver.View.fieldOfView == fov, "Callback de desactivación restaura cámara");
                var fish = Fish(50); gun.SelectTool(2); Ready(); gun.Fire(); Check(fish.Available, "Arpón no alcanza pez a 50 m");
                gun.SelectTool(4); Ready(); gun.Fire();
                Check(!fish.Available && diver.Inventory.Count(session.Config.fish) == 1 && gun.ReadyIn > 1.9f, "Ballesta captura a 50 m y recarga");
                fish = Fish(30); gun.SelectTool(0); gun.SelectTool(4); gun.Fire();
                Check(fish.Available && diver.Inventory.Count(session.Config.fish) == 1, "Cambiar herramienta no permite disparar durante recarga");
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.SetParent(root.transform);
                wall.transform.position = diver.View.transform.position + Vector3.forward * 15; wall.transform.localScale = new Vector3(4, 4, 1); Physics.SyncTransforms();
                Ready(); gun.Fire(); Check(fish.Available, "Pared bloquea captura"); UnityEngine.Object.DestroyImmediate(wall); Physics.SyncTransforms();
                diver.Inventory.capacity = 1; diver.Inventory.TryAdd(session.Config.fish, session.Config.fish.maxStack - 1); Ready(); gun.Fire();
                Check(fish.Available && diver.Inventory.Count(session.Config.fish) == session.Config.fish.maxStack, "Mochila llena no elimina pez");
                diver.Inventory.TryRemove(session.Config.fish, session.Config.fish.maxStack - 1); diver.Inventory.capacity = capacity;
                Ready(); gun.Fire(); Check(!fish.Available && diver.Inventory.Count(session.Config.fish) == 2, "Liberar capacidad permite capturar");
                fish = Fish(62); Ready(); gun.Fire(); Check(fish.Available, "No captura fuera de alcance");
                gun.SetAim(true); Apply(saved); Check(!gun.Aiming && diver.View.fieldOfView == fov, "Restaurar partida cancela mira aun conservando selección");
                Check(session.ReturnToMenu() && session.NewGame(true) && !session.Economy.Has(GearKind.UnderwaterCrossbow) && gun.SelectedTool == 0, "Nueva partida desde menú elimina propiedad y selección de ballesta");
                Debug.Log("LA_FOSA_CROSSBOW_TESTS_OK · " + checks + " comprobaciones de fabricación, pesca, mira y persistencia, sin Play Mode.");
            }
            finally
            {
                if (session.DeveloperSession) session.EndDeveloperSession();
                gun.SetAim(false); diver.Inventory.capacity = capacity; diver.View.fieldOfView = fov;
                if (gun.toolModels != null)
                {
                    foreach (var model in gun.toolModels) if (model != null) model.transform.SetParent(root.transform, true);
                    gun.toolModels = null;
                }
                var materials = root.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m != null && !AssetDatabase.Contains(m)).Distinct().ToArray();
                var meshes = root.GetComponentsInChildren<MeshFilter>(true).Select(m => m.sharedMesh).Where(m => m != null && m.name == "Octaedro low poly").Distinct().ToArray();
                UnityEngine.Object.DestroyImmediate(root);
                var line = gun.GetComponent<LineRenderer>(); if (line != null) { UnityEngine.Object.DestroyImmediate(line.sharedMaterial); UnityEngine.Object.DestroyImmediate(line); }
                foreach (var material in materials) UnityEngine.Object.DestroyImmediate(material);
                foreach (var mesh in meshes) UnityEngine.Object.DestroyImmediate(mesh);
                Apply(original); session.Resume(); session.SaveNow();
            }
        }
    }
}
