using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Adds reward panels to the existing hologram without changing its gameplay bindings.</summary>
public static class RoundRewardDesigner
{
    private const string Folder = "Assets/Prefabs/UI/BaseConsole/";
    private static readonly Color Cyan = new Color32(105, 204, 218, 255);
    private static readonly Color Ink = new Color32(228, 239, 241, 255);
    private static readonly Color Muted = new Color32(155, 177, 188, 255);
    private static TMP_FontAsset font;
    private static Sprite panel;

    [MenuItem("Tools/Tower Foundry/Apply wave reward interface")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<BaseConsoleUI>(FindObjectsInactive.Include);
        var horde = Object.FindAnyObjectByType<HordeManager>(FindObjectsInactive.Include);
        if (ui == null || horde == null) throw new InvalidOperationException("Open the gameplay scene first.");
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Add wave rewards");
        var so = new SerializedObject(ui);
        font = ((TMP_Text)so.FindProperty("currentRound").objectReferenceValue).font;
        panel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        var layout = (GameObject)so.FindProperty("layout").objectReferenceValue;
        var surface = (RectTransform)layout.transform.Find("Background");
        var normal = surface.Find("WaveContent") as RectTransform;
        if (normal == null)
        {
            var existing = surface.Cast<Transform>().ToArray();
            normal = Rect(surface, "WaveContent", 0, 0, 1440, 960);
            Stretch(normal);
            foreach (var child in existing) child.SetParent(normal, false);
        }
        Replace(normal.Find("RewardPreview"));
        Replace(surface.Find("RewardSelection"));

        var preview = Box(normal, "RewardPreview", 496, -370, 380, 108, new Color32(16, 31, 40, 230));
        Label(preview, "Heading", "RECOMPENSAS DE LA OLEADA", 12, Cyan, 0, 36, 350, 20);
        var previews = new RewardPreviewUI[3];
        var previewTemplate = BuildPreview();
        var previewPrefab = PrefabUtility.SaveAsPrefabAsset(previewTemplate.gameObject, Folder + "RewardPreview.prefab");
        Object.DestroyImmediate(previewTemplate.gameObject);
        for (int i = 0; i < 3; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(previewPrefab, preview);
            Place((RectTransform)go.transform, (i - 1) * 122, -12, 114, 64);
            previews[i] = go.GetComponent<RewardPreviewUI>();
        }

        var selection = Box(surface, "RewardSelection", 0, 0, 1392, 912, new Color32(10, 20, 27, 252));
        Label(selection, "Kicker", "TOWER FOUNDRY  /  SUMINISTROS", 14, Muted, 0, 402, 1100, 28);
        Label(selection, "Title", "OLEADA COMPLETADA", 36, Ink, 0, 339, 1180, 60);
        Label(selection, "Subtitle", "SELECCIONA UNA RECOMPENSA", 18, Cyan, 0, 285, 1180, 32);
        Box(selection, "HeaderRule", 0, 248, 1260, 1, Cyan);
        var cards = new RewardCardUI[3];
        var cardTemplate = BuildCard();
        var cardPrefab = PrefabUtility.SaveAsPrefabAsset(cardTemplate.gameObject, Folder + "RewardCard.prefab");
        Object.DestroyImmediate(cardTemplate.gameObject);
        for (int i = 0; i < 3; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(cardPrefab, selection);
            Place((RectTransform)go.transform, (i - 1) * 420, -42, 396, 516);
            cards[i] = go.GetComponent<RewardCardUI>();
        }
        var status = Label(selection, "Status", "Elige una recompensa. Las otras dos se descartarán.", 17, Muted, 0, -350, 1200, 50);
        Label(selection, "CloseHint", "ESC / CLIC FUERA PARA CERRAR  •  TU ELECCIÓN SE CONSERVA", 12, Muted, 0, -410, 1240, 24);
        so.FindProperty("normalPanel").objectReferenceValue = normal.gameObject;
        so.FindProperty("previewPanel").objectReferenceValue = preview.gameObject;
        so.FindProperty("rewardSelectionPanel").objectReferenceValue = selection.gameObject;
        so.FindProperty("rewardStatus").objectReferenceValue = status;
        SetArray(so, "rewardCards", cards);
        SetArray(so, "rewardPreviews", previews);
        so.ApplyModifiedPropertiesWithoutUndo();
        var manager = horde.GetComponent<RoundRewardManager>() ?? Undo.AddComponent<RoundRewardManager>(horde.gameObject);
        var rewardSO = new SerializedObject(manager);
        rewardSO.FindProperty("research").objectReferenceValue = Object.FindAnyObjectByType<ResearchUnlockManager>(FindObjectsInactive.Include);
        rewardSO.ApplyModifiedPropertiesWithoutUndo();
        normal.gameObject.SetActive(true);
        preview.gameObject.SetActive(false);
        selection.gameObject.SetActive(false);
        EditorUtility.SetDirty(ui);
        EditorUtility.SetDirty(manager);
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
        EditorSceneManager.SaveScene(ui.gameObject.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Wave rewards authored: manager, preview and selection cards wired into BaseConsoleUI.");
    }

    private static RewardPreviewUI BuildPreview()
    {
        var root = Rect(null, "RewardPreview", 0, 0, 114, 64);
        var ui = root.gameObject.AddComponent<RewardPreviewUI>();
        var well = Box(root, "IconWell", 0, 16, 28, 26, Color.black);
        var icon = Box(well, "Icon", 0, 0, 22, 22, Color.white).GetComponent<Image>();
        icon.sprite = null; icon.type = Image.Type.Simple; icon.preserveAspect = true;
        var fallback = Label(well, "Fallback", "+", 22, Cyan, 0, 0, 26, 26);
        var summary = Label(root, "Summary", "RECOMPENSA", 12, Ink, 0, -17, 110, 33);
        summary.enableAutoSizing = true; summary.fontSizeMin = 9; summary.fontSizeMax = 12;
        Bind(ui, ("icon", icon), ("iconFallback", fallback), ("summary", summary));
        return ui;
    }

    private static RewardCardUI BuildCard()
    {
        var root = Box(null, "RewardCard", 0, 0, 396, 516, Color.white);
        root.GetComponent<Image>().raycastTarget = true;
        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();
        var colors = button.colors;
        colors.normalColor = new Color32(22, 43, 54, 255);
        colors.highlightedColor = new Color32(39, 84, 98, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(10, 29, 38, 255);
        colors.disabledColor = new Color32(25, 31, 36, 150);
        colors.fadeDuration = .1f;
        button.colors = colors;
        var category = Label(root, "Category", "SUMINISTROS", 14, Cyan, 0, 220, 348, 28);
        Box(root, "TopRule", 0, 254, 370, 2, Cyan);
        var well = Box(root, "IconWell", 0, 136, 104, 104, Color.black);
        var icon = Box(well, "Icon", 0, 0, 88, 88, Color.white).GetComponent<Image>();
        icon.sprite = null; icon.type = Image.Type.Simple; icon.preserveAspect = true;
        var fallback = Label(well, "Fallback", "+", 52, Cyan, 0, 0, 96, 96);
        var name = Label(root, "Name", "RECOMPENSA", 25, Ink, 0, 42, 348, 66);
        name.enableAutoSizing = true; name.fontSizeMin = 19; name.fontSizeMax = 25;
        var description = Label(root, "Description", "", 18, Ink, 0, -40, 340, 90);
        var details = Label(root, "Details", "", 16, Muted, 0, -148, 340, 106);
        details.enableAutoSizing = true; details.fontSizeMin = 13; details.fontSizeMax = 16;
        Box(root, "BottomRule", 0, -214, 340, 1, Cyan);
        Label(root, "Action", "RECLAMAR RECOMPENSA", 15, Cyan, 0, -237, 350, 28);
        var ui = root.gameObject.AddComponent<RewardCardUI>();
        Bind(ui, ("icon", icon), ("iconFallback", fallback), ("displayName", name), ("category", category),
            ("description", description), ("details", details), ("selectButton", button));
        return ui;
    }

    private static void Bind(Object target, params (string name, Object value)[] fields)
    {
        var so = new SerializedObject(target);
        foreach (var field in fields) so.FindProperty(field.name).objectReferenceValue = field.value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void SetArray<T>(SerializedObject so, string name, T[] values) where T : Object
    {
        var array = so.FindProperty(name); array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }
    private static void Replace(Transform old) { if (old != null) Undo.DestroyObjectImmediate(old.gameObject); }
    private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false); Place(rect, x, y, w, h); return rect;
    }
    private static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y); rect.sizeDelta = new Vector2(w, h);
    }
    private static void Stretch(RectTransform rect)
    { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
    private static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var rect = Rect(parent, name, x, y, w, h); var image = rect.gameObject.AddComponent<Image>();
        image.color = color; image.sprite = panel; image.type = Image.Type.Sliced; image.raycastTarget = false; return rect;
    }
    private static TMP_Text Label(Transform parent, string name, string text, int size, Color color, float x, float y, float w, float h)
    {
        var rect = Rect(parent, name, x, y, w, h); var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font; label.text = text; label.fontSize = size; label.color = color;
        label.alignment = TextAlignmentOptions.Center; label.raycastTarget = false; return label;
    }
}
