using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class RoundRewardValidation
{
    private static IEnumerator running;
    [MenuItem("Tools/Tower Foundry/Validate wave rewards in Play Mode")]
    public static void RunPlayMode()
    {
        Check(Application.isPlaying, "Enter Play Mode first.");
        Check(running == null, "Validation already running.");
        running = ValidateFlow();
        EditorApplication.update += Tick;
    }
    private static void Tick()
    {
        try { if (Application.isPlaying && running.MoveNext()) return; }
        catch (Exception ex) { Debug.LogException(ex); }
        (running as IDisposable)?.Dispose();
        running = null;
        EditorApplication.update -= Tick;
    }

    private static IEnumerator ValidateFlow()
    {
        bool previousBackground = Application.runInBackground;
        Application.runInBackground = true;
        try
        {
            var horde = HordeManager.Instance;
            var rewards = horde.Rewards;
            var ui = Object.FindAnyObjectByType<BaseConsoleUI>();
            // Limit this Play Mode run to two waves so the last-wave boundary is exercised too.
            Set(horde, "hordes", Get<List<HordeDefinition>>(horde, "hordes").Take(2).ToList());
            Check(rewards.CurrentRewards.Count == 3 && ui.State == BaseConsoleState.WavePreparation, "Preparation offer/UI missing.");
            for (int round = 0; round < 2 && horde.CurrentHorde != null; round++)
            {
                var original = rewards.CurrentRewards.ToArray();
                Check(original.Select(x => x.Identity).Distinct().Count() == 3, "Duplicate generated result.");
                Check(!rewards.SelectReward(original[0].Id), "Preview allowed an early claim.");
                Player.Instance.OpenUI(ui); Player.Instance.CloseUI(); Player.Instance.OpenUI(ui);
                Check(rewards.CurrentRewards.SequenceEqual(original), "Reopening rerolled the preview.");
                Check(horde.TryStartHorde() && !horde.TryStartHorde(), "Active wave could restart.");
                Check(ui.State == BaseConsoleState.WaveActive, "Active UI state missing.");
                Player.Instance.CloseUI();
                double deadline = EditorApplication.timeSinceStartup + 60;
                while (!rewards.HasPendingReward)
                {
                    Check(EditorApplication.timeSinceStartup < deadline, "Wave completion timed out.");
                    var enemies = EnemyManager.Instance.GetEnemies().ToArray();
                    // Keep one tracked enemy alive and prove other deaths cannot end the wave.
                    for (int i = 1; i < enemies.Length; i++) enemies[i].TakeDamage(float.MaxValue);
                    if (enemies.Length > 0)
                    {
                        Check(!rewards.HasPendingReward, "Completed with a surviving wave enemy.");
                        enemies[0].TakeDamage(float.MaxValue);
                    }
                    if (!Get<bool>(horde, "spawningFinished")) Check(!rewards.HasPendingReward, "A spawn gap ended the wave.");
                    yield return null;
                }
                Check(rewards.CurrentRewards.SequenceEqual(original), "Selection rerolled the rewards.");
                Check(ui.State == BaseConsoleState.RewardSelection, "Wave completion did not update the reward state.");
                Check(!Get<GameObject>(ui, "layout").activeSelf, "Wave completion opened the console automatically.");
                Check(!horde.TryStartHorde(), "Pending reward allowed a new wave.");
                horde.StartHorde(horde.CurrentHorde);
                Check(!horde.IsWaveActive, "Direct StartHorde bypassed pending reward.");
                Object.FindAnyObjectByType<BaseConsole>().Interact(Player.Instance);
                Check(Get<GameObject>(ui, "layout").activeSelf, "Interacting with the console did not open reward selection.");
                Player.Instance.CloseUI(); Player.Instance.OpenUI(ui);
                Check(rewards.CurrentRewards.SequenceEqual(original), "Reopening rerolled pending cards.");
                var cards = Get<RewardCardUI[]>(ui, "rewardCards");
                Check(cards.Select(x => x.Reward).SequenceEqual(original), "Cards don't use original instances.");
                int index = horde.CurrentHordeIndex;
                Get<Button>(cards[0], "selectButton").onClick.Invoke();
                Check(!rewards.HasPendingReward && horde.CurrentHordeIndex == index + 1, "Claim did not advance exactly once.");
                Check(!rewards.SelectReward(original[0].Id), "Double claim succeeded.");
                Check(ui.State == BaseConsoleState.WavePreparation, "UI did not return to preparation.");
                Check(cards.All(x => x.Reward == null), "Discarded cards kept callbacks/results.");
            }
            ValidateRewardTypes();
            Check(horde.CurrentHorde == null && !horde.TryStartHorde(), "Final wave advanced beyond the campaign.");
            Debug.Log("PASS WAVE REWARDS: two real waves, spawn gaps, last enemy, original instances, UI reopening, gating, button claim, five reward types, overflow, repair exclusions and free research.");
            }
        finally { Application.runInBackground = previousBackground; }
    }

    private static void ValidateRewardTypes()
    {
        var host = new GameObject("Reward validation fixture");
        var manager = host.AddComponent<RoundRewardManager>();
        var research = Object.FindAnyObjectByType<ResearchUnlockManager>();
        var completed = new HashSet<RoundRewardType>();
        var economy = PlayerEconomy.Instance;
        var temporaryTargets = new List<GameObject>();
        try
        {
            for (int i = 0; i < 300 && completed.Count < 5; i++)
            {
                Check(manager.PrepareWave(i), "Fixture generation failed.");
                var selected = manager.CurrentRewards.FirstOrDefault(x => !completed.Contains(x.Type));
                if (selected == null) continue;
                var original = manager.CurrentRewards.ToArray();
                Check(!manager.PrepareWave(i) && manager.CurrentRewards.SequenceEqual(original), "Same wave rerolled.");
                Check(manager.CompleteWave(i), "Fixture completion failed.");
                Check(!manager.PrepareWave(i + 1) && !manager.SelectReward("foreign"), "Pending/foreign guard failed.");
                int balance = economy.GlobalBalance;
                int free = research.FreeOpportunities;
                var oldItems = Object.FindObjectsByType<Holdable>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToHashSet();
                var weaponStates = WeaponTechTreeManager.Instance.Definition.Items.Select(WeaponTechTreeManager.Instance.GetItemState).ToArray();
                var moduleStates = TechTreeManager.Instance.Definition.Items.Select(TechTreeManager.Instance.GetItemState).ToArray();
                AttackableTarget alive = null, dead = null, foreign = null;
                if (selected.Type == RoundRewardType.BaseRepair)
                {
                    AttackableTarget Make(string name, bool belongs)
                    {
                        var go = new GameObject(name); temporaryTargets.Add(go);
                        var target = go.AddComponent<AttackableTarget>();
                        Set(target, "belongsToBase", belongs);
                        Set(target, "destroyableTargets", new List<DestroyableTarget>());
                        AttackableTargetManager.Instance.Register(target);
                        return target;
                    }
                    alive = Make("Repairable base", true); alive.TakeDamage(10);
                    dead = Make("Destroyed base", true);
                    var shield = dead.gameObject.AddComponent<EnergyShield>();
                    var shieldVisual = new GameObject("Shield visual");
                    shieldVisual.transform.SetParent(dead.transform);
                    Set(shield, "energyShield", shieldVisual);
                    Set(dead, "destroyableTargets", new List<DestroyableTarget> { shield });
                    dead.TakeDamage(100);
                    Check(!shieldVisual.activeSelf, "Destroyed structure did not disable its shield.");
                    dead.gameObject.SetActive(false);
                    foreign = Make("Non-base target", false); foreign.TakeDamage(10);
                }
                bool nested = true;
                void Reenter(int _) => nested = manager.SelectReward(selected.Id);
                economy.OnGlobalBalanceChanged += Reenter;
                try { Check(manager.SelectReward(selected.Id), "Delivery failed: " + selected.Type); }
                finally { economy.OnGlobalBalanceChanged -= Reenter; }
                Check(!manager.HasPendingReward && manager.CurrentRewards.Count == 0 && !manager.SelectReward(selected.Id), "Claim/discard failed.");
                if (selected.Type == RoundRewardType.Coins)
                    Check(!nested && economy.GlobalBalance == balance + int.Parse(selected.Identity.Split(':')[1]), "Wrong/reentrant coin payment.");
                else Check(economy.GlobalBalance == balance, "Non-coin reward charged coins.");
                if (selected.Type == RoundRewardType.Research) Check(research.FreeOpportunities == free + 1, "Free research was not saved.");
                if (selected.Type == RoundRewardType.BaseRepair)
                {
                    Check(alive.CurrentHealth == alive.MaxHealth && dead.CurrentHealth == dead.MaxHealth && foreign.CurrentHealth == 20, "Repair scope or destroyed structure health incorrect.");
                    Check(dead.transform.Find("Shield visual").gameObject.activeSelf, "Destroyed structure did not repair its DestroyableTargets.");
                }
                if (selected.Type == RoundRewardType.Weapon || selected.Type == RoundRewardType.TurretModule)
                {
                    var added = Object.FindObjectsByType<Holdable>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(x => !oldItems.Contains(x)).ToArray();
                    Check(added.Length == 1, "Item reward did not deliver exactly one instance.");
                    string identity = added[0] is HandWeapon weapon ? "weapon:" + weapon.GetHandWeaponDefinition().GetEntityId() :
                        "module:" + ((WorldModule)added[0]).Instance.Definition.GetEntityId();
                    Check(identity == selected.Identity, "Delivered a different definition.");
                    Check(WeaponTechTreeManager.Instance.Definition.Items.Select(WeaponTechTreeManager.Instance.GetItemState).SequenceEqual(weaponStates), "Item reward unlocked a weapon.");
                    Check(TechTreeManager.Instance.Definition.Items.Select(TechTreeManager.Instance.GetItemState).SequenceEqual(moduleStates), "Item reward unlocked a module.");
                }
                completed.Add(selected.Type);
            }
            Check(completed.Count == 5, "A reward type never appeared.");
            if (research.HasPendingOpportunity) research.SelectUnlock(research.CurrentOptions[0].Id);
            int balanceBefore = economy.AvailableBalance;
            int credits = research.FreeOpportunities;
            Check(credits > 0 && research.GenerateOpportunity(), "Free research could not generate existing unlock choices.");
            Check(research.FreeOpportunities == credits - 1 && economy.AvailableBalance == balanceBefore, "Free research charged coins or wrong credits.");
            Check(!research.GenerateOpportunity(), "Pending research consumed another credit.");
            Check(research.SelectUnlock(research.CurrentOptions[0].Id), "Free research could not unlock a technology.");
            economy.TrySpend(economy.AvailableBalance);
            research.GrantFreeOpportunity();
            Check(research.CanPurchase && research.GenerateOpportunity() && economy.AvailableBalance == 0, "Zero-balance free research failed.");
            host.SetActive(false);
            var emptyResearch = host.AddComponent<ResearchUnlockManager>();
            Set(emptyResearch, "weaponTechTree", null); Set(emptyResearch, "moduleTechTree", null); Set(emptyResearch, "turretManager", null);
            emptyResearch.GrantFreeOpportunity();
            Check(!emptyResearch.GenerateOpportunity() && emptyResearch.FreeOpportunities == 1, "Empty research pool consumed a free opportunity.");
            var prefab = WeaponTechTreeManager.Instance.Definition.Items.First(x => x.Weapon != null && x.Weapon.prefab != null).Weapon.prefab;
            for (int i = 0; i < 9 && !PlayerInventory.Instance.IsInventoryFull(); i++) Check(PlayerInventory.Instance.TryGrantItem(prefab), "Inventory fill failed.");
            var beforeOverflow = Object.FindObjectsByType<Holdable>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToHashSet();
            Check(PlayerInventory.Instance.TryGrantItem(prefab), "Full inventory lost reward.");
            var overflow = Object.FindObjectsByType<Holdable>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single(x => !beforeOverflow.Contains(x));
            Check(overflow.inventorySlotIndex == -1 && overflow.gameObject.activeInHierarchy && !overflow.isHeld, "Overflow wasn't left recoverable in world.");
        }
        finally
        {
            Object.Destroy(host);
            foreach (var target in temporaryTargets) Object.Destroy(target);
        }
    }

    [MenuItem("Tools/Tower Foundry/Render wave reward interface validation")]
    public static void Render()
    {
        Check(!Application.isPlaying, "Render outside Play Mode.");
        ValidateSparseOffers();
        var source = Object.FindAnyObjectByType<BaseConsoleUI>(FindObjectsInactive.Include);
        var scene = EditorSceneManager.NewPreviewScene();
        GameObject Make(string name, params Type[] types)
        { var go = new GameObject(name, types); SceneManager.MoveGameObjectToScene(go, scene); return go; }
        try
        {
            var camera = Make("Camera", typeof(Camera)).GetComponent<Camera>();
            camera.scene = scene; camera.transform.position = new Vector3(0, 0, -100);
            camera.orthographic = true; camera.orthographicSize = 540; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.045f, .065f, .078f); camera.farClipPlane = 1000;
            var canvas = Make("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 100;
            var scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            var ui = Object.Instantiate(source, canvas.transform);
            ui.TryOpenUI();
            foreach (var reveal in ui.GetComponentsInChildren<HologramReveal>(true))
            { reveal.enabled = false; reveal.GetComponent<CanvasGroup>().alpha = 1; }
            var weapon = AssetDatabase.FindAssets("t:HandWeaponDefinition").Select(x => AssetDatabase.LoadAssetAtPath<HandWeaponDefinition>(AssetDatabase.GUIDToAssetPath(x))).First(x => x.icon != null && x.prefab != null);
            var module = AssetDatabase.FindAssets("t:ModuleDefinition").Select(x => AssetDatabase.LoadAssetAtPath<ModuleDefinition>(AssetDatabase.GUIDToAssetPath(x))).First(x => x.moduleIcon != null && x.modulePrefab != null);
            var samples = new[]
            {
                new RoundReward("coins:350", RoundRewardType.Coins, "350 TUERCAS", "Se añaden directamente a tu saldo global.", null, "SUMINISTROS", "+350", "Recibirás exactamente 350 tuercas.", "+", () => true),
                new RoundReward("weapon", RoundRewardType.Weapon, weapon.weaponName, "Recibe esta arma con su munición inicial. No requiere desbloqueo.", weapon.icon, "ARMA FPS", weapon.weaponName, $"{weapon.fireMode} / Cargador: {weapon.magazineSize}\nInventario lleno: se entrega junto a ti.", "W", () => true),
                new RoundReward("module", RoundRewardType.TurretModule, module.moduleName, "Recibe una unidad de este módulo, lista para instalar. No requiere desbloqueo.", module.moduleIcon, "MÓDULO DE TORRETA", module.moduleName, $"Slot: {module.slot}\nCantidad: 1\nInventario lleno: se entrega junto a ti.", "M", () => true)
            };
            var previews = Get<RewardPreviewUI[]>(ui, "rewardPreviews"); var cards = Get<RewardCardUI[]>(ui, "rewardCards");
            for (int i = 0; i < 3; i++) { previews[i].Setup(samples[i]); cards[i].Setup(samples[i], _ => { }); }
            Get<TMP_Text>(ui, "currentRound").text = "3";
            foreach (bool selection in new[] { false, true })
            {
                Get<GameObject>(ui, "normalPanel").SetActive(!selection);
                Get<GameObject>(ui, "previewPanel").SetActive(!selection);
                Get<GameObject>(ui, "rewardSelectionPanel").SetActive(selection);
                Capture(camera, ui, 1920, 1080, selection ? "selection" : "preview");
                Capture(camera, ui, 1280, 720, selection ? "selection-small" : "preview-small");
                Capture(camera, ui, 1024, 768, selection ? "selection-4x3" : "preview-4x3");
            }
            ui.TryCloseUI();
            Debug.Log("PASS WAVE REWARD VISUALS: preview and selection at 1920x1080, 1280x720 and 1024x768. See Temp/WaveRewardValidation.");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    private static void ValidateSparseOffers()
    {
        var host = new GameObject("Sparse reward validation"); host.SetActive(false);
        try
        {
            var manager = host.AddComponent<RoundRewardManager>();
            Set(manager, "sourcesConfigured", true);
            Set(manager, "minimumCoins", 300); Set(manager, "maximumCoins", 300);
            Check(manager.PrepareWave(0), "Empty catalog generation failed.");
            Check(manager.CurrentRewards.Count == 3 && manager.CurrentRewards.All(x => x.Identity == "coins:300"), "Empty catalog/fixed range fallback is invalid.");
            Check(manager.CurrentRewards.Select(x => x.Id).Distinct().Count() == 3, "Fallback reused a claim identifier.");
            var retry = host.AddComponent<RoundRewardManager>();
            Set(retry, "sourcesConfigured", true);
            retry.RegisterSource(new FailingSource());
            retry.PrepareWave(0); var original = retry.CurrentRewards.ToArray(); retry.CompleteWave(0);
            Check(!retry.SelectReward(original[0].Id) && retry.HasPendingReward && retry.CurrentRewards.SequenceEqual(original), "Failed delivery lost or regenerated the offer.");
        }
        finally { Object.DestroyImmediate(host); }
    }

    private sealed class FailingSource : IRoundRewardSource
    {
        public float Weight => 1;
        public IEnumerable<RoundReward> Generate(int waveIndex)
        {
            for (int i = 0; i < 3; i++)
                yield return new RoundReward("test:" + i, RoundRewardType.Coins, "Test", "", null, "", "", "", "+", () => false);
        }
    }

    private static void Capture(Camera camera, BaseConsoleUI ui, int width, int height, string name)
    {
        Directory.CreateDirectory("Temp/WaveRewardValidation");
        var target = new RenderTexture(width, height, 24); var previous = RenderTexture.active;
        try
        {
            camera.targetTexture = target;
            for (int i = 0; i < 3; i++)
            {
                camera.Render(); Canvas.ForceUpdateCanvases();
                foreach (var fit in ui.GetComponentsInChildren<WorkbenchTerminalFit>(true)) Call(fit, "Fit");
                foreach (var rect in ui.GetComponentsInChildren<RectTransform>(true).Reverse()) LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
            }
            camera.Render();
            foreach (var label in ui.GetComponentsInChildren<TMP_Text>())
            { label.ForceMeshUpdate(); Check(!label.isTextOverflowing, "Text overflow: " + label.name); }
            RenderTexture.active = target;
            var png = new Texture2D(width, height, TextureFormat.RGB24, false);
            png.ReadPixels(new Rect(0, 0, width, height), 0, 0); png.Apply();
            File.WriteAllBytes("Temp/WaveRewardValidation/" + name + ".png", png.EncodeToPNG()); Object.DestroyImmediate(png);
        }
        finally { camera.targetTexture = null; RenderTexture.active = previous; Object.DestroyImmediate(target); }
    }
    private static T Get<T>(object obj, string name) => (T)obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(obj);
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);
    private static void Call(object obj, string name) => obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, null);
    private static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
