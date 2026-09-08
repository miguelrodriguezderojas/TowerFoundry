using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// A repeatable integration check using a temporary preview scene, never the user's scene.
public static class ModuleLifecycleValidation
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    [MenuItem("Tools/Tower Foundry/Validate module lifecycle")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode before running module validation.");
            return;
        }
        var scene = EditorSceneManager.NewPreviewScene();
        var savedPlayer = Player.Instance;
        var savedInventory = PlayerInventory.Instance;
        var temporaryAssets = new List<UnityEngine.Object>();
        try
        {
            var definitions = AssetDatabase.FindAssets("t:ModuleDefinition")
                .Select(g => AssetDatabase.LoadAssetAtPath<ModuleDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            foreach (var definition in definitions)
            {
                var prefab = definition.modulePrefab;
                Check(prefab != null && prefab.Built != null && prefab.Instance != null, definition.name + " missing components");
                Check(prefab.Instance.Definition == definition, definition.name + " definition mismatch");
                Check(prefab.GetComponent<Rigidbody>() != null && prefab.holdOffset != null, definition.name + " missing hold configuration");
                foreach (var component in prefab.GetComponentsInChildren<Component>(true))
                {
                    Check(component != null, definition.name + " missing script");
                    var property = new SerializedObject(component).GetIterator();
                    while (property.Next(true))
                        if (property.propertyType == SerializedPropertyType.ObjectReference)
                            Check(property.objectReferenceValue != null || property.objectReferenceEntityIdValue == default,
                                definition.name + " broken reference: " + property.propertyPath);
                }
            }

            GameObject Create(string name)
            {
                var obj = new GameObject(name);
                SceneManager.MoveGameObjectToScene(obj, scene);
                return obj;
            }
            var player = Create("Validation player").AddComponent<Player>();
            var inventory = Create("Validation inventory").AddComponent<PlayerInventory>();
            Player.Instance = player;
            PlayerInventory.Instance = inventory;
            // Input is intentionally bypassed; the actual inventory/build/dismantle methods run below.
            var held = (PlayerHeldController)FormatterServices.GetUninitializedObject(typeof(PlayerHeldController));
            held.player = player;
            held.holdParent = player.transform;
            Set(player, "heldController", held);
            Set(inventory, "inventorySlots", new List<InventorySlot> { new InventorySlot(0) });

            Turret MakeTurret(string name)
            {
                var go = Create(name);
                var turret = go.AddComponent<Turret>();
                var anchor = Create(name + " anchorage");
                anchor.transform.SetParent(go.transform);
                turret.foundationAnchorage = anchor.AddComponent<Anchorage>();
                turret.foundationAnchorage.fittingModule = ModuleSlot.Foundation;
                var definition = ScriptableObject.CreateInstance<TurretDefinition>();
                temporaryAssets.Add(definition);
                definition.requiredSlots = new List<ModuleSlot> { ModuleSlot.Foundation, ModuleSlot.Structure, ModuleSlot.Weapon, ModuleSlot.Battery };
                turret.turretDefinition = definition;
                typeof(Turret).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(turret, null);
                return turret;
            }
            WorldModule MakeModule(ModuleDefinition definition)
            {
                var module = UnityEngine.Object.Instantiate(definition.modulePrefab);
                SceneManager.MoveGameObjectToScene(module.gameObject, scene);
                module.Instance.SetState(ModuleState.World);
                return module;
            }
            void Equip(WorldModule module)
            {
                module.Instance.SetState(ModuleState.Equipped);
                module.isHeld = true;
                module.transform.SetParent(player.transform);
                Set(held, "currentHeldItem", module);
                Set(inventory, "inventorySlots", new List<InventorySlot> { new InventorySlot(0) });
                var slots = (List<InventorySlot>)typeof(PlayerInventory).GetField("inventorySlots", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(inventory);
                slots[0].SetSlotItem(module);
            }

            void LeaveOneFreeSlot(WorldModule heldModule)
            {
                Equip(heldModule);
                var slots = (List<InventorySlot>)typeof(PlayerInventory).GetField("inventorySlots", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(inventory);
                slots.Add(new InventorySlot(1));
            }

            var first = MakeTurret("First turret");
            var second = MakeTurret("Second turret");
            var foundation = definitions.First(d => d.name == "BasicFoundation");
            var moduleA = MakeModule(foundation);
            var moduleB = MakeModule(foundation);
            var identity = moduleA;
            moduleA.Built.SetModuleWear(63f);
            moduleB.Built.SetModuleWear(28f);
            Equip(moduleA);
            Check(first.TryBuildModule(moduleA), "First build failed");
            Check(moduleA.gameObject.activeSelf && !moduleA.isHeld && !moduleA.CanInteract, "Invalid mounted state");
            LeaveOneFreeSlot(moduleB);
            first.RemoveModule(moduleA.Built);
            Check(first.GetBuiltModules().Count == 0 && first.foundationAnchorage.installedModule == null, "Dismantle left an occupied slot");
            Check(moduleA.Instance.State == ModuleState.Inventory && moduleA.transform.parent == player.transform
                && moduleA.GetComponent<Rigidbody>().isKinematic && !moduleA.gameObject.activeSelf,
                "Dismantled module was not stored in the available slot");
            var storedSlots = (List<InventorySlot>)typeof(PlayerInventory).GetField("inventorySlots", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(inventory);
            Check(storedSlots[1].GetSlotItem() == moduleA && !moduleA.isHeld
                && storedSlots[0].GetSlotItem() == moduleB && moduleB.isHeld, "Storage changed the held item or lost the recovered module");
            Equip(moduleA);
            Check(second.TryBuildModule(moduleA), "Rebuild failed");
            Check(ReferenceEquals(moduleA, identity) && moduleA.Built.GetModuleWear() == 63f, "Identity/wear lost during transfer");

            var stat = ScriptableObject.CreateInstance<StatContribution>();
            temporaryAssets.Add(stat);
            stat.statType = TurretStatType.Range;
            stat.flatValue = 100;
            stat.wearEffect = WearEffect.Linear;
            var stats = new TurretStats();
            stats.AddContribution(stat, moduleA.Built);
            stats.AddPreviewContribution(stat, moduleB.Built);
            Check(stats.GetStatOfType(TurretStatType.Range).GetCurrentValue() == 63, "Preview changed live wear source");
            Check(stats.GetStatOfType(TurretStatType.Range).GetCurrentPreviewValue() == 91, "Preview used wrong wear");
            stats.ResetPreviews();
            stats.AddContribution(stat, moduleB.Built);
            stats.RemoveModule(moduleA.Built);
            Check(stats.GetStatOfType(TurretStatType.Range).GetCurrentValue() == 28, "Contributions were not removed per instance");

            var child = MakeModule(definitions.First(d => d.name == "SmallStructure"));
            child.Built.SetModuleWear(42f);
            Equip(child);
            Check(second.TryBuildModule(child), "Child build failed");
            LeaveOneFreeSlot(moduleB);
            second.RemoveModule(moduleA.Built);
            Check(second.GetBuiltModules().Count == 0 && child.Instance.State == ModuleState.Inventory
                && moduleA.CanInteract && moduleA.transform.parent == null && !moduleA.GetComponent<Rigidbody>().isKinematic,
                "Recursive dismantle did not fill the last free slot and leave the overflow in the world");
            Check(!inventory.TryStoreItem(moduleA) && moduleA.CanInteract, "A full inventory should leave the module in the world");
            Check(child.Built.GetModuleWear() == 42f && child.Built.GetParentModule() == null && moduleA.Built.GetChildModules().Count == 0, "Child state was not preserved/cleared");
            Check(second.turretStats.GetStatOfType(TurretStatType.MaxWeight).GetCurrentValue() == 0, "Removed stats remain on turret");
            moduleA.Built.SetModuleWear(-5f);
            Check(moduleA.Built.GetModuleWear() == 0f, "Wear is not clamped");
            moduleA.Built.RepairModule();
            Check(moduleA.Built.GetModuleWear() == 100f && moduleB.Built.GetModuleWear() == 28f, "Repair affected another instance");
            var message = "PASS: " + definitions.Length + " prefabs; mount, dismantle to inventory, full-inventory overflow, transfer, recursive removal, independent wear, preview, repair and clamps.";
            File.WriteAllText("unity-module-validation-result.log", message);
            Debug.Log(message);
        }
        catch (Exception exception)
        {
            File.WriteAllText("unity-module-validation-result.log", "FAIL: " + exception);
            throw;
        }
        finally
        {
            Player.Instance = savedPlayer;
            PlayerInventory.Instance = savedInventory;
            EditorSceneManager.ClosePreviewScene(scene);
            foreach (var asset in temporaryAssets) UnityEngine.Object.DestroyImmediate(asset);
        }
    }
}
