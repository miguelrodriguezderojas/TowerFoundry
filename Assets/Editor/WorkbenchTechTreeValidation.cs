using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class WorkbenchTechTreeValidation
{
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static void Set(object target, string field, object value) => target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    static void Call(object target, string method, params object[] args) => target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, args);

    [MenuItem("Tools/Tower Foundry/Validate horizontal workbench tech tree")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var temporary = new List<UnityEngine.Object>();
        var oldManager = TechTreeManager.Instance;
        var scene = EditorSceneManager.NewPreviewScene();
        var singleton = typeof(TechTreeManager).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
        var source = UnityEngine.Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include);
        var template = source.moduleCards.First(c => c.moduleTechTreeDefinition.Module.slot == ModuleSlot.Weapon).moduleTechTreeDefinition;
        TechTreeItemDefinition Item(string name, params TechTreeItemDefinition[] prerequisites)
        {
            var module = UnityEngine.Object.Instantiate(template.Module); temporary.Add(module); module.moduleName = name;
            var item = ScriptableObject.CreateInstance<TechTreeItemDefinition>(); temporary.Add(item); item.name = name;
            Set(item, "module", module); Set(item, "prerequisites", prerequisites.ToList()); Set(item, "unlockCost", 25);
            return item;
        }
        try
        {
            var a = Item("A"); var b = Item("B", a); var c = Item("C", a); var d = Item("D", b); var e = Item("E", b, c); var f = Item("F", a, d);
            var items = new List<TechTreeItemDefinition> { f, e, d, c, b, a }; // Shuffled asset order must not affect tiers.
            Check(TechTreeGraph.TryBuild(items, out var graph, out var error), error);
            foreach (var pair in new[] { (a, 0), (b, 1), (c, 1), (d, 2), (e, 2), (f, 3) }) Check(graph.Tiers[pair.Item1] == pair.Item2, "Wrong tier for " + pair.Item1.name);
            var settings = new TechTreeLayout.Settings();
            var layout = TechTreeLayout.Calculate(graph, graph.WithAncestors(items), settings);
            foreach (var first in items) foreach (var second in items)
                if (first != second) Check(!new Rect(layout.Positions[first], settings.nodeSize).Overlaps(new Rect(layout.Positions[second], settings.nodeSize)), "Node overlap");
            float initialWidth = layout.Size.x;
            settings.columnGap += 100; settings.rowGap += 30;
            var expanded = TechTreeLayout.Calculate(graph, graph.WithAncestors(items), settings);
            Check(expanded.Size.x > initialWidth && expanded.Size.y > layout.Size.y, "Content size ignores spacing");
            Set(a, "prerequisites", new List<TechTreeItemDefinition> { f });
            Check(!TechTreeGraph.TryBuild(items, out _, out error) && error.Contains("cycle") && error.Contains("A"), "Cycle not diagnosed");
            Set(a, "prerequisites", new List<TechTreeItemDefinition> { a });
            Check(!TechTreeGraph.TryBuild(items, out _, out error) && error.Contains("itself"), "Self dependency not diagnosed");
            Set(a, "prerequisites", new List<TechTreeItemDefinition> { null });
            Check(!TechTreeGraph.TryBuild(items, out _, out error) && error.Contains("missing"), "Null prerequisite not diagnosed");
            var absent = Item("Absent"); Set(a, "prerequisites", new List<TechTreeItemDefinition> { absent });
            Check(!TechTreeGraph.TryBuild(items, out _, out error) && error.Contains("absent"), "Out-of-definition prerequisite not diagnosed");
            Set(a, "prerequisites", new List<TechTreeItemDefinition>());
            Check(!TechTreeGraph.TryBuild(new TechTreeItemDefinition[] { a, null }, out _, out error), "Missing definition entry not diagnosed");

            var definition = ScriptableObject.CreateInstance<TechTreeDefinition>(); temporary.Add(definition); Set(definition, "items", items);
            var host = new GameObject("Temporary tech tree validation", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler)); SceneManager.MoveGameObjectToScene(host, scene);
            var cameraObject = new GameObject("Temporary tree camera", typeof(Camera)); SceneManager.MoveGameObjectToScene(cameraObject, scene);
            var camera = cameraObject.GetComponent<Camera>(); camera.scene = scene; camera.transform.position = new Vector3(0,0,-100);
            camera.orthographic = true; camera.orthographicSize = 540; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            var canvas = host.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 100;
            var scaler = host.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920,1080);
            var manager = host.AddComponent<TechTreeManager>(); singleton.SetValue(null, manager); Set(manager, "techTreeDefinition", definition); manager.Initialize().GetAwaiter().GetResult();
            var clone = UnityEngine.Object.Instantiate(source.gameObject, host.transform, false); clone.SetActive(true);
            var w = clone.GetComponent<WorkBenchUI>(); var ui = clone.GetComponent<TechTreeUI>(); Set(ui, "definition", definition);
            var economy = host.AddComponent<PlayerEconomy>(); economy.Add(1000);
            var bench = host.AddComponent<WorkBench>(); Set(bench, "workBenchUI", w); Set(bench, "spawnPoint", host.transform);
            // Subscribe before InitializeWorld creates new nodes, as happens with scene OnEnable.
            Call(bench, "OnEnable"); w.InitializeWorld().GetAwaiter().GetResult(); w.TryOpenUI(); w.SetCurrentBalanceUI(economy.AvailableBalance);
            Check(w.moduleCards.Count == 6, "Not all definition items generated automatically");
            var branch = ui.Branches.First(view => view.Connections.Edges.Count > 0);
            Check(branch.Connections.Edges.Count == 7, "Expected one edge for every prerequisite");
            Check(branch.Connections.transform.GetSiblingIndex() == 0 && !branch.Connections.raycastTarget, "Connections must be behind cards and ignore input");
            Check(branch.Scroll.horizontal && branch.Scroll.vertical && branch.Scroll.horizontalScrollbar != null, "Missing scroll navigation");
            Check(!branch.Content.GetComponent<GridLayoutGroup>() && !branch.Content.GetComponent<ContentSizeFitter>(), "Legacy layout still drives tree");
            Check(branch.Content.rect.width > branch.Scroll.viewport.rect.width, "Wide graph must overflow viewport");
            branch.Scroll.horizontalNormalizedPosition = 1; Check(branch.Scroll.horizontalNormalizedPosition > .99f, "Horizontal scrolling failed");
            var nodeA = w.moduleCards.First(card => card.moduleTechTreeDefinition == a);
            int before = economy.AvailableBalance; Call(nodeA, "ClickBuyModule");
            Check(economy.AvailableBalance == before && manager.GetItemState(a) == TechTreeItemState.Available && !nodeA.GetComponent<Button>().interactable, "Workbench generated node permitted paid research");
            Check(manager.TryUnlockAvailableItem(a), "Research source unlock failed");
            var edgeAB = branch.Connections.Edges.First(edge => edge.prerequisite == a && edge.dependent == b);
            Check(edgeAB.color.g > .5f && edgeAB.color.r > .9f, "Available path not highlighted after unlock");
            var oldEndpoint = branch.Connections.Endpoint(edgeAB.from, true);
            ((RectTransform)nodeA.transform).anchoredPosition += new Vector2(0, 20);
            Call(branch.Connections, "LateUpdate");
            Check(branch.Connections.Endpoint(edgeAB.from, true) != oldEndpoint, "Connection endpoint did not track moved node");
            var g = Item("G", f); items.Add(g);
            Check(ui.Rebuild() && w.moduleCards.Count == 7, "New definition item requires manual card creation");
            Check(ui.Rebuild() && w.moduleCards.Count == 7, "Rebuild created duplicate nodes");
            foreach (var prerequisite in new[] { b, c, d, e, f }) manager.UnlockItem(prerequisite);
            var nodeG = w.moduleCards.First(card => card.moduleTechTreeDefinition == g);
            before = economy.AvailableBalance; Call(nodeG, "ClickBuyModule");
            Check(economy.AvailableBalance == before && manager.GetItemState(g) == TechTreeItemState.Available && !nodeG.GetComponent<Button>().interactable, "Rebuilt node permitted paid research");
            // Cross-category dependencies must bring their ancestors, rather than dropping edges.
            e.Module.slot = ModuleSlot.Battery; Check(ui.Rebuild(), "Cross-category rebuild failed");
            var battery = ui.Branches.First(view => view.Slot == ModuleSlot.Battery);
            Check(battery.Content.GetComponentsInChildren<ModuleCard>().Any(card => card.moduleTechTreeDefinition == a), "External prerequisite hidden");
            Check(battery.Connections.Edges.Count == 4, "Cross-category prerequisites lost connections");
            w.GetComponentInChildren<RainbowArt.CleanFlatUI.TabView>(true).CurrentIndex = 2;
            w.GetComponentInChildren<RainbowArt.CleanFlatUI.TabViewSimple>(true).CurrentIndex = 0;
            System.IO.Directory.CreateDirectory("Docs/WorkbenchTerminal");
            WorkbenchTerminalValidation.Capture(camera, w, 1920, 1080, "Docs/WorkbenchTerminal/tech-tree-fixture-start.png");
            branch.Scroll.horizontalNormalizedPosition = 1;
            WorkbenchTerminalValidation.Capture(camera, w, 1920, 1080, "Docs/WorkbenchTerminal/tech-tree-fixture-end.png");
            Call(bench, "OnDisable");
            Debug.Log("PASS: tiers A-F, multiple parents, spacing/content, no overlap, cycles/self/null/missing refs, 7 edges, scroll, dynamic generation, early subscription, rebuild idempotence, research-only unlocks, connection states/motion, cross-category ancestors.");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene); singleton.SetValue(null, oldManager);
            foreach (var asset in temporary) UnityEngine.Object.DestroyImmediate(asset);
        }
    }
}
