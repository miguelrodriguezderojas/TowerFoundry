using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Migrates the authored terminal without changing its tab targets or commerce definitions.</summary>
public static class WorkbenchTechTreeDesigner
{
    const string PrefabPath = "Assets/Prefabs/UI/Workbench/ModuleCard.prefab";

    [MenuItem("Tools/Tower Foundry/Apply horizontal workbench tech tree")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Exit Play Mode first.");
        var w = Object.FindFirstObjectByType<WorkBenchUI>(FindObjectsInactive.Include);
        Undo.RegisterFullObjectHierarchyUndo(w.gameObject, "Apply horizontal technology tree");
        Configure(w);
        var progress = new TechTreeProgress();
        foreach (var item in w.moduleCards.Select(c => c.moduleTechTreeDefinition).Distinct()) if (item.DefaultUnlocked) progress.UnlockItem(item);
        foreach (var card in w.moduleCards)
        {
            switch (progress.GetState(card.moduleTechTreeDefinition))
            {
                case TechTreeItemState.Unlocked: card.SetUnlockedCard(); break;
                case TechTreeItemState.Available: card.SetAvailableCard(); break;
                default: card.SetLockedCard(); break;
            }
            card.SetBalance(0);
        }
        foreach (var component in w.GetComponentsInChildren<Component>(true))
            if (PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        Canvas.ForceUpdateCanvases();
        EditorSceneManager.MarkSceneDirty(w.gameObject.scene);
        EditorSceneManager.SaveScene(w.gameObject.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Horizontal workbench tree saved. Tiers, nodes, dependencies and scrolling are automatic.");
    }

    public static void Configure(WorkBenchUI w)
    {
        var prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
        try { CompactCard(prefabRoot.GetComponent<ModuleCard>()); PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath); }
        finally { PrefabUtility.UnloadPrefabContents(prefabRoot); }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).GetComponent<ModuleCard>();
        var font = prefab.GetComponentInChildren<TextMeshProUGUI>(true).font;
        var scrolls = w.GetComponentsInChildren<ScrollRect>(true);
        foreach (var scroll in scrolls)
        {
            var branch = scroll.GetComponent<TechTreeBranchUI>();
            bool isNew = branch == null;
            if (isNew) branch = scroll.gameObject.AddComponent<TechTreeBranchUI>();
            var originalCards = scroll.GetComponentsInChildren<ModuleCard>(true);
            var content = scroll.content;
            content.name = "TechTreeContent";
            foreach (var layout in content.GetComponents<LayoutGroup>()) Object.DestroyImmediate(layout);
            var fitter = content.GetComponent<ContentSizeFitter>(); if (fitter != null) Object.DestroyImmediate(fitter);
            var oldMask = scroll.GetComponent<RectMask2D>(); if (oldMask != null) Object.DestroyImmediate(oldMask);
            var viewport = Rect(scroll.transform, "TreeViewport"); Stretch(viewport, 0, 0, 18, 18);
            var background = viewport.GetComponent<Image>() ?? viewport.gameObject.AddComponent<Image>();
            background.color = Color.clear; background.raycastTarget = true;
            if (!viewport.GetComponent<RectMask2D>()) viewport.gameObject.AddComponent<RectMask2D>();
            content.SetParent(viewport, false);
            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 40;
            scroll.horizontalScrollbar = Bar(scroll.transform, "HorizontalNavigation", false);
            scroll.verticalScrollbar = Bar(scroll.transform, "VerticalNavigation", true);
            scroll.horizontalScrollbarVisibility = scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            var lines = Rect(content, "DependencyConnections"); lines.pivot = new Vector2(0, 1); Stretch(lines, 0, 0, 0, 0);
            if (!lines.GetComponent<CanvasRenderer>()) lines.gameObject.AddComponent<CanvasRenderer>();
            var graphic = lines.GetComponent<TechTreeConnectionUI>() ?? lines.gameObject.AddComponent<TechTreeConnectionUI>();
            graphic.raycastTarget = false;
            var error = Rect(scroll.transform, "TreeError"); Stretch(error, 24, 24, 24, 24);
            var text = error.GetComponent<TextMeshProUGUI>() ?? error.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font; text.fontSize = 24; text.color = new Color32(255, 184, 89, 255); text.raycastTarget = false;
            var so = new SerializedObject(branch);
            so.FindProperty("scroll").objectReferenceValue = scroll;
            so.FindProperty("content").objectReferenceValue = content;
            so.FindProperty("connections").objectReferenceValue = graphic;
            so.FindProperty("errorLabel").objectReferenceValue = text;
            if (isNew)
            {
                so.FindProperty("slot").enumValueIndex = (int)originalCards[0].moduleTechTreeDefinition.Module.slot;
                var seeds = so.FindProperty("categorySeeds"); seeds.arraySize = originalCards.Length;
                for (int i = 0; i < originalCards.Length; i++) seeds.GetArrayElementAtIndex(i).objectReferenceValue = originalCards[i].moduleTechTreeDefinition;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            foreach (var card in originalCards) CompactCard(card);
        }
        var tree = w.GetComponent<TechTreeUI>() ?? w.gameObject.AddComponent<TechTreeUI>();
        var config = new SerializedObject(tree);
        config.FindProperty("workbench").objectReferenceValue = w;
        var manager = Object.FindFirstObjectByType<TechTreeManager>(FindObjectsInactive.Include);
        config.FindProperty("definition").objectReferenceValue = manager.Definition;
        config.FindProperty("cardPrefab").objectReferenceValue = prefab;
        var branches = config.FindProperty("branches"); branches.arraySize = scrolls.Length;
        for (int i = 0; i < scrolls.Length; i++) branches.GetArrayElementAtIndex(i).objectReferenceValue = scrolls[i].GetComponent<TechTreeBranchUI>();
        config.ApplyModifiedPropertiesWithoutUndo();
        var workbench = new SerializedObject(w); workbench.FindProperty("techTreeUI").objectReferenceValue = tree; workbench.ApplyModifiedPropertiesWithoutUndo();
        if (!tree.Rebuild()) throw new System.InvalidOperationException(tree.LastError);
        var hint = w.GetComponentsInChildren<TextMeshProUGUI>(true).First(t => t.name == "WorkflowHint");
        hint.text = "LEFT TO RIGHT / TECHNOLOGY TIERS     //     DRAG TO EXPLORE / USE SCROLLBARS";
    }

    private static void CompactCard(ModuleCard card)
    {
        foreach (var layout in card.GetComponentsInChildren<LayoutGroup>(true)) layout.enabled = false;
        var root = (RectTransform)card.transform; root.sizeDelta = new Vector2(580, 120);
        var header = (RectTransform)root.Find("ModuleHeader"); Stretch(header, 14, 10, 14, 42);
        var well = (RectTransform)header.Find("IconWell"); Place(well, 0, 0, 60, 60);
        var so = new SerializedObject(card);
        var icon = (Image)so.FindProperty("moduleIcon").objectReferenceValue; Place(icon.rectTransform, 6, 6, 48, 48);
        var name = (TextMeshProUGUI)so.FindProperty("moduleName").objectReferenceValue;
        Stretch(name.rectTransform, 78, 0, 8, 34); name.enableAutoSizing = true; name.fontSizeMin = 17; name.fontSizeMax = 22; name.fontSize = 22;
        var state = (TextMeshProUGUI)so.FindProperty("statusLabel").objectReferenceValue;
        Stretch(state.rectTransform, 92, 42, 18, 40); state.fontSize = 14; state.enableAutoSizing = true; state.fontSizeMin = 12; state.fontSizeMax = 14;
        foreach (string field in new[] { "produceSection", "researchSection", "lockedSection" })
        {
            var section = ((GameObject)so.FindProperty(field).objectReferenceValue).GetComponent<RectTransform>();
            section.anchorMin = Vector2.zero; section.anchorMax = new Vector2(1, 0); section.pivot = new Vector2(.5f, 0);
            section.offsetMin = new Vector2(12, 10); section.offsetMax = new Vector2(-12, 38);
            foreach (var label in section.GetComponentsInChildren<TextMeshProUGUI>(true)) label.fontSize = label.name == "Price" || label.name == "Amount" ? 20 : 14;
        }
        foreach (string field in new[] { "moduleBuyPrice", "moduleUnlockPrice" })
        {
            var price = (TextMeshProUGUI)so.FindProperty(field).objectReferenceValue; price.rectTransform.sizeDelta = new Vector2(140, 28);
        }
    }

    private static Scrollbar Bar(Transform parent, string name, bool vertical)
    {
        var rect = Rect(parent, name);
        if (vertical)
        {
            rect.anchorMin = new Vector2(1, 0); rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-12, 18); rect.offsetMax = Vector2.zero;
        }
        else
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = new Vector2(1, 0);
            rect.offsetMin = Vector2.zero; rect.offsetMax = new Vector2(-18, 12);
        }
        var background = rect.GetComponent<Image>() ?? rect.gameObject.AddComponent<Image>(); background.color = new Color32(25, 40, 49, 255);
        var area = Rect(rect, "SlidingArea"); Stretch(area, 2, 2, 2, 2);
        var handle = Rect(area, "Handle"); Stretch(handle, 0, 0, 0, 0);
        var image = handle.GetComponent<Image>() ?? handle.gameObject.AddComponent<Image>(); image.color = new Color32(97, 224, 194, 255);
        var bar = rect.GetComponent<Scrollbar>() ?? rect.gameObject.AddComponent<Scrollbar>(); bar.handleRect = handle; bar.targetGraphic = image;
        bar.direction = vertical ? Scrollbar.Direction.BottomToTop : Scrollbar.Direction.LeftToRight;
        return bar;
    }
    private static RectTransform Rect(Transform parent, string name)
    {
        var found = parent.Find(name);
        if (found != null) return (RectTransform)found;
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); rect.SetParent(parent, false); return rect;
    }
    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1); rect.anchoredPosition = new Vector2(x, -y); rect.sizeDelta = new Vector2(width, height);
    }
    private static void Stretch(RectTransform rect, float left, float top, float right, float bottom)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(-right, -top);
    }
}
