using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class ResearchUnlockValidation
{
    [MenuItem("Tools/Tower Foundry/Validate research unlocks")]
    public static void Run()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Run isolated validation outside Play Mode.");
        var random = UnityEngine.Random.state;
        try
        {
            for (int tier = 1; tier <= 3; tier++)
            {
                var definition = AssetDatabase.LoadAssetAtPath<TurretDefinition>($"Assets/Scripts/Turrets/Definitions/Tier{tier}Turret.asset");
                Check(definition != null && (int)definition.turretFloor == tier, "Authored turret tier does not match its definition.");
            }
            UnityEngine.Random.InitState(49273);
            using (var f = new Fixture(2, 2, 2))
            {
                Check(f.Weapons.GetAvailableLockedWeapons().Count == 2, "Weapon prerequisites leaked into pool.");
                Check(f.Modules.GetAvailableUnlocks().Count == 2, "Module prerequisites leaked into pool.");
                Check(f.Turrets.GetAvailableBlockedTurrets().Count == 2, "Tier requirements leaked into pool.");
                Check(!f.Research.GenerateOpportunity() && !f.Research.HasPendingOpportunity, "Insufficient funds changed state.");
                f.Economy.Add(1000);
                bool nestedPurchase = true;
                f.Economy.OnAvailableBalanceChanged += _ => nestedPurchase = f.Research.GenerateOpportunity();
                Check(f.Research.GenerateOpportunity(), "Purchase failed.");
                Check(!nestedPurchase && f.Economy.AvailableBalance == 750, "Reentrant purchase charged twice.");
                var choices = f.Research.CurrentOptions.ToArray();
                Check(choices.Length == 3 && choices.Select(x => x.Id).Distinct().Count() == 3, "Offer is not three unique choices.");
                Check(!f.Research.GenerateOpportunity() && f.Economy.AvailableBalance == 750, "Pending offer allowed another charge.");
                Check(!f.Research.SelectUnlock("foreign") && f.Research.CurrentOptions.SequenceEqual(choices), "Foreign selection consumed offer.");
                var originalUI = Object.FindAnyObjectByType<ResearchConsoleUI>(FindObjectsInactive.Include);
                Check(originalUI != null, "Scene UI was not authored.");
                var clone = Object.Instantiate(originalUI.gameObject, f.Host.transform);
                var ui = clone.GetComponent<ResearchConsoleUI>(); Set(ui, "unlockManager", f.Research);
                ui.TryOpenUI(); ui.TryCloseUI(); ui.TryOpenUI();
                Check(f.Research.CurrentOptions.SequenceEqual(choices), "Close/reopen replaced paid choices or their order.");
                Check(f.Research.SelectUnlock(choices[0].Id), "Valid choice failed.");
                Check(!f.Research.HasPendingOpportunity && f.Research.CurrentOptions.Count == 0, "Selection did not discard alternatives.");
                Check(!f.Research.SelectUnlock(choices[0].Id), "Double selection was accepted.");
                Check(f.CountUnlocked() == 1, "Selection unlocked more than one item.");
                ui.TryCloseUI();
            }

            // Prove that each category can fill all slots, and that partial/empty pools are safe.
            for (int category = 0; category < 3; category++)
            {
                using var f = new Fixture(category == 0 ? 3 : 0, category == 1 ? 3 : 0, category == 2 ? 3 : 0);
                f.Economy.Add(10000);
                Check(f.Research.GenerateOpportunity(), "Single-category purchase failed.");
                Check(f.Research.CurrentOptions.Count == 3 && f.Research.CurrentOptions.All(x => (int)x.Type == category), "Category quota was imposed.");
                int count = 0;
                do
                {
                    Check(f.Research.SelectUnlock(f.Research.CurrentOptions[0].Id), "Exhaustion selection failed.");
                    Check(++count < 20, "Unlock exhaustion did not terminate.");
                } while (f.Research.GenerateOpportunity());
                int balance = f.Economy.AvailableBalance;
                Check(!f.Research.HasAvailableUnlocks && !f.Research.CanPurchase && !f.Research.GenerateOpportunity(), "Empty pool is purchasable.");
                Check(f.Economy.AvailableBalance == balance, "Empty pool charged funds.");
            }
            for (int available = 1; available <= 2; available++)
            {
                using var f = new Fixture(available, 0, 0);
                f.Economy.Add(250);
                Check(f.Research.GenerateOpportunity() && f.Research.CurrentOptions.Count == available, "Partial pool size incorrect.");
                var ids = f.Research.CurrentOptions.Select(x => x.Id).ToArray();
                foreach (var item in f.Weapons.GetAvailableLockedWeapons()) f.Weapons.Unlock(item);
                Check(!f.Research.SelectUnlock(ids[0]) && f.Research.CurrentOptions.Select(x => x.Id).SequenceEqual(ids), "Stale selection consumed or rerolled the offer.");
            }
            using (var f = new Fixture(0, 0, 2))
            {
                var tierOne = f.Turrets.GetAvailableBlockedTurrets();
                var snapshot = tierOne.Select(t => t.GetTurretStatus()).ToArray();
                for (int i = 0; i < 50; i++) f.Turrets.GetRandomBlockedTurret();
                Check(tierOne.Select(t => t.GetTurretStatus()).SequenceEqual(snapshot), "Candidate queries modified turret state.");
                foreach (var turret in tierOne) Check(f.Turrets.TryUnlockTurret(turret), "Tier one unlock failed.");
                var tierTwo = f.Turrets.GetAvailableBlockedTurrets();
                Check(tierTwo.Count == 1 && tierTwo[0].Tier == 2, "Tier two gate did not open.");
                Check(f.Turrets.TryUnlockTurret(tierTwo[0]), "Tier two unlock failed.");
                Check(f.Turrets.GetAvailableBlockedTurrets().Single().Tier == 3, "Tier three gate did not open.");
            }
            using (var f = new Fixture(0, 0, 1))
            {
                Set(f.Turrets, "tier2RequiredTier1Unlocked", 0); Set(f.Turrets, "tier3RequiredTier2Unlocked", 0);
                Set(f.Turrets, "tier1Weight", 0f); Set(f.Turrets, "tier2Weight", 100f); Set(f.Turrets, "tier3Weight", 0f);
                for (int i = 0; i < 50; i++) Check(f.Turrets.GetRandomBlockedTurret().Tier == 2, "Internal tier weights were ignored.");
                Set(f.Turrets, "tier2Weight", 0f);
                Check(f.Turrets.GetRandomBlockedTurret() != null, "All-zero tier weights failed.");
            }
            RunPresentation();
            Debug.Log("PASS: research payment, reentrancy, unique mixed offers, all category-only offers, partial/empty pools, UI reopen, single unlock, stale selections and turret tier gates/weights.");
        }
        finally { UnityEngine.Random.state = random; }
    }

    private static void RunPresentation()
    {
        var source = Object.FindAnyObjectByType<ResearchConsoleUI>(FindObjectsInactive.Include);
        var scene = EditorSceneManager.NewPreviewScene();
        using var f = new Fixture(2, 2, 2);
        SceneManager.MoveGameObjectToScene(f.Host, scene);
        try
        {
            GameObject Make(string name, params Type[] components)
            {
                var go = new GameObject(name, components); SceneManager.MoveGameObjectToScene(go, scene); return go;
            }
            var canvas = Make("Research preview canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
            var camera = Make("Research preview camera", typeof(Camera)).GetComponent<Camera>();
            camera.transform.position = new Vector3(0, 0, -100); camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.045f, .065f, .078f); camera.orthographic = true;
            camera.orthographicSize = 540; camera.nearClipPlane = .1f; camera.farClipPlane = 1000; camera.scene = scene;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 100;
            var scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            var clone = Object.Instantiate(source.gameObject, canvas.transform, false);
            var ui = clone.GetComponent<ResearchConsoleUI>(); Set(ui, "unlockManager", f.Research);
            Call(ui, "Awake"); Call(ui, "OnEnable");
            foreach (var card in clone.GetComponentsInChildren<ResearchUnlockCard>(true)) Call(card, "Awake");
            ui.TryOpenUI();
            var buy = Get<Button>(ui, "purchaseButton");
            Check(!buy.interactable, "Unaffordable UI button enabled.");
            f.Economy.Add(1000);
            Check(buy.interactable, "Economy event did not enable the purchase button.");
            Capture(camera, ui, 1920, 1080, "purchase-1920x1080");
            buy.onClick.Invoke();
            Check(f.Research.HasPendingOpportunity && !Get<GameObject>(ui, "purchasePanel").activeSelf, "Purchase button did not open selection.");
            var ids = f.Research.CurrentOptions.Select(x => x.Id).ToArray();
            ui.TryCloseUI(); ui.TryOpenUI();
            Check(ids.SequenceEqual(f.Research.CurrentOptions.Select(x => x.Id)), "Actual UI callbacks rerolled choices.");
            Capture(camera, ui, 1920, 1080, "selection-1920x1080");
            Capture(camera, ui, 1280, 720, "selection-1280x720");
            Capture(camera, ui, 1280, 1024, "selection-1280x1024");
            var first = clone.GetComponentsInChildren<ResearchUnlockCard>(true)[0];
            Get<Button>(first, "selectButton").onClick.Invoke();
            Check(!f.Research.HasPendingOpportunity && Get<GameObject>(ui, "purchasePanel").activeSelf, "Card click did not complete research and restore purchase state.");
            Check(f.CountUnlocked() == 1 && f.Economy.AvailableBalance == 750, "UI click charged again or unlocked multiple items.");
            ui.TryCloseUI(); Call(ui, "OnDisable");
            Debug.Log("PASS: research UI button callbacks, balance events, close/reopen and rendering at 1920x1080, 1280x720, 1280x1024.");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    private static void Capture(Camera camera, ResearchConsoleUI ui, int width, int height, string name)
    {
        Directory.CreateDirectory("Docs/ResearchConsole");
        var target = new RenderTexture(width, height, 24); var previous = RenderTexture.active;
        try
        {
            camera.targetTexture = target; camera.Render();
            for (int i = 0; i < 3; i++)
            {
                Canvas.ForceUpdateCanvases();
                foreach (var fit in ui.GetComponentsInChildren<WorkbenchTerminalFit>(true)) Call(fit, "Fit");
                foreach (var rect in ui.GetComponentsInChildren<RectTransform>(true).Reverse()) LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                camera.Render();
            }
            var corners = new Vector3[4];
            ui.transform.Find("Layout/ResearchTerminal").GetComponent<RectTransform>().GetWorldCorners(corners);
            var min = camera.WorldToScreenPoint(corners[0]); var max = camera.WorldToScreenPoint(corners[2]);
            Check(min.x >= 0 && min.y >= 0 && max.x <= width && max.y <= height, "Research terminal clipped.");
            foreach (var label in ui.GetComponentsInChildren<TMP_Text>())
            {
                label.ForceMeshUpdate();
                Check(!label.isTextOverflowing, "Research text overflow: " + label.name);
            }
            RenderTexture.active = target;
            var png = new Texture2D(width, height, TextureFormat.RGB24, false);
            png.ReadPixels(new Rect(0, 0, width, height), 0, 0); png.Apply();
            File.WriteAllBytes("Docs/ResearchConsole/" + name + ".png", png.EncodeToPNG()); Object.DestroyImmediate(png);
        }
        finally { camera.targetTexture = null; RenderTexture.active = previous; Object.DestroyImmediate(target); }
    }

    private static T Get<T>(object target, string field) => (T)target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    private static void Call(object target, string method) => target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);

    private sealed class Fixture : IDisposable
    {
        public readonly GameObject Host;
        public readonly PlayerEconomy Economy;
        public readonly WeaponTechTreeManager Weapons;
        public readonly TechTreeManager Modules;
        public readonly TurretManager Turrets;
        public readonly ResearchUnlockManager Research;
        private readonly List<Object> assets = new();
        private readonly List<WeaponTechTreeItemDefinition> weaponItems = new();
        private readonly List<TechTreeItemDefinition> moduleItems = new();
        private readonly List<Turret> slots = new();

        public Fixture(int weapons, int modules, int turrets)
        {
            Host = new GameObject("Isolated research validation"); Host.SetActive(false);
            Economy = Host.AddComponent<PlayerEconomy>(); Weapons = Host.AddComponent<WeaponTechTreeManager>();
            Modules = Host.AddComponent<TechTreeManager>(); Turrets = Host.AddComponent<TurretManager>();
            Research = Host.AddComponent<ResearchUnlockManager>();
            for (int i = 0; i < weapons + (weapons > 0 ? 1 : 0); i++)
            {
                var item = Asset<WeaponTechTreeItemDefinition>(); var weapon = Asset<HandWeaponDefinition>();
                weapon.weaponName = "Test weapon " + i; Set(item, "weapon", weapon);
                if (i == weapons) Set(item, "requiredItems", new List<WeaponTechTreeItemDefinition> { weaponItems[0] });
                weaponItems.Add(item);
            }
            var weaponTree = Asset<WeaponTechTreeDefinition>(); Set(weaponTree, "items", weaponItems);
            Check(Weapons.Configure(weaponTree), "Fixture weapon tree invalid.");
            for (int i = 0; i < modules + (modules > 0 ? 1 : 0); i++)
            {
                var item = Asset<TechTreeItemDefinition>(); var module = Asset<ModuleDefinition>();
                module.moduleName = "Test module " + i; Set(item, "module", module);
                if (i == modules) Set(item, "prerequisites", new List<TechTreeItemDefinition> { moduleItems[0] });
                moduleItems.Add(item);
            }
            var moduleTree = Asset<TechTreeDefinition>(); Set(moduleTree, "items", moduleItems);
            Set(Modules, "techTreeDefinition", moduleTree); Modules.Initialize().GetAwaiter().GetResult();
            Set(Turrets, "tier2RequiredTier1Unlocked", Math.Max(1, turrets)); Set(Turrets, "tier3RequiredTier2Unlocked", 1);
            for (int i = 0; i < turrets + (turrets > 0 ? 2 : 0); i++)
            {
                var slot = new GameObject("Test slot " + i); slot.transform.SetParent(Host.transform);
                var turret = slot.AddComponent<Turret>(); var definition = Asset<TurretDefinition>();
                definition.turretFloor = i < turrets ? TurretFloor.Floor1 : i == turrets ? TurretFloor.Floor2 : TurretFloor.Floor3;
                turret.turretDefinition = definition; Turrets.RegisterTurret(turret); slots.Add(turret);
                turret.GetSpawnDirections().AddRange(new[] { SpawnDirection.North, SpawnDirection.East, SpawnDirection.South, SpawnDirection.West });
                Turrets.RegisterTurret(turret); // Duplicate registration must not duplicate a choice.
            }
            Set(Research, "economy", Economy); Set(Research, "weaponTechTree", Weapons);
            Set(Research, "moduleTechTree", Modules); Set(Research, "turretManager", Turrets);
        }
        private T Asset<T>() where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>(); assets.Add(asset); return asset;
        }
        public int CountUnlocked() => weaponItems.Count(Weapons.IsUnlocked) +
            moduleItems.Count(x => Modules.GetItemState(x) == TechTreeItemState.Unlocked) + slots.Count(x => x.IsUnlocked);
        public void Dispose()
        {
            Object.DestroyImmediate(Host);
            foreach (var asset in assets) Object.DestroyImmediate(asset);
        }
    }

    private static void Set(object target, string field, object value) =>
        target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
