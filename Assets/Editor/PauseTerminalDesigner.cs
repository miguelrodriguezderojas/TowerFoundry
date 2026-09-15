using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Styles the existing pause hierarchy, retaining its button and root bindings.</summary>
public static class PauseTerminalDesigner
{
    static readonly Color Ink = new Color32(228, 239, 241, 255);
    static readonly Color Muted = new Color32(155, 177, 188, 255);
    static readonly Color Mint = new Color32(97, 224, 194, 255);
    static TMP_FontAsset font;

    [MenuItem("Tools/Tower Foundry/Apply pause terminal")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<PauseUI>(FindObjectsInactive.Include);
        if (!ui) throw new InvalidOperationException("Open GameScene first.");
        var data = new SerializedObject(ui);
        var root = ((GameObject)data.FindProperty("parent").objectReferenceValue).GetComponent<RectTransform>();
        var resume = (Button)data.FindProperty("resumeButton").objectReferenceValue;
        var exit = (Button)data.FindProperty("exitButton").objectReferenceValue;
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include).GetComponentInChildren<TextMeshProUGUI>(true).font;
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Style pause terminal");
        Stretch(root);
        var backdrop = root.Find("Background").GetComponent<Image>();
        Stretch(backdrop.rectTransform);
        backdrop.sprite = null; backdrop.color = new Color(.012f, .025f, .035f, .68f); backdrop.raycastTarget = true;
        var blocker = root.Find("RayCastBlocker") as RectTransform;
        Stretch(blocker);
        var panel = blocker.Find("Pause") as RectTransform;
        Place(panel, 0, 0, 640, 500);
        var surface = panel.GetComponent<Image>();
        surface.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        surface.type = Image.Type.Sliced; surface.color = new Color32(10, 20, 27, 247); surface.raycastTarget = true;
        var fit = panel.GetComponent<WorkbenchTerminalFit>();
        if (!fit) fit = panel.gameObject.AddComponent<WorkbenchTerminalFit>();
        var fitData = new SerializedObject(fit);
        fitData.FindProperty("referenceSize").vector2Value = new Vector2(1100, 850);
        fitData.FindProperty("margin").floatValue = 24;
        fitData.ApplyModifiedPropertiesWithoutUndo();
        if (!root.GetComponent<CanvasGroup>()) root.gameObject.AddComponent<CanvasGroup>();
        if (!root.GetComponent<HologramReveal>()) root.gameObject.AddComponent<HologramReveal>();

        Box(panel, "TopRail", 0, 248, 592, 2, new Color(.38f, .88f, .76f, .7f));
        Box(panel, "BottomRail", 0, -248, 592, 1, new Color(.41f, .8f, .85f, .35f));
        Box(panel, "StatusLight", -270, 209, 6, 6, Mint);
        Label(panel, "SystemLabel", "TOWER FOUNDRY  /  SESSION CONTROL", -112, 209, 290, 24, 12, Muted);
        Label(panel, "SystemCode", "SYS / 01", 240, 209, 72, 24, 12, Mint);
        Label(panel, "Title", "PAUSED", 0, 128, 552, 80, 60, Ink);
        Label(panel, "Subtitle", "// SYSTEM PAUSED", 0, 70, 552, 28, 14, Mint);
        Box(panel, "HeaderDivider", 0, 33, 552, 1, new Color(.41f, .8f, .85f, .24f));
        StyleButton(resume, panel, "RESUME", -26, true);
        StyleButton(exit, panel, "RETURN TO MAIN MENU", -112, false);
        var navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = exit, selectOnDown = exit };
        resume.navigation = navigation;
        navigation.selectOnUp = resume; navigation.selectOnDown = resume; exit.navigation = navigation;
        Box(panel, "FooterDivider", 0, -176, 552, 1, new Color(.41f, .8f, .85f, .24f));
        Label(panel, "Footer", "BASE OPERATIONS", -140, -211, 272, 24, 12, Muted);
        var hint = Label(panel, "EscapeHint", "ESC / RESUME", 140, -211, 272, 24, 12, Muted);
        hint.alignment = TextAlignmentOptions.MidlineRight;
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
    }

    static void StyleButton(Button button, Transform panel, string title, float y, bool primary)
    {
        button.transform.SetParent(panel, false);
        Place((RectTransform)button.transform, 0, y, 552, 66);
        var image = button.GetComponent<Image>();
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        image.type = Image.Type.Sliced; image.color = Color.white; image.raycastTarget = true;
        button.targetGraphic = image; button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = primary ? new Color32(35, 98, 94, 255) : new Color32(25, 40, 49, 255);
        colors.highlightedColor = primary ? new Color32(48, 137, 124, 255) : new Color32(47, 78, 91, 255);
        colors.selectedColor = primary ? new Color32(48, 137, 124, 255) : new Color32(47, 78, 91, 255);
        colors.pressedColor = new Color32(20, 59, 68, 255);
        colors.disabledColor = new Color32(32, 37, 40, 130);
        colors.colorMultiplier = 1; colors.fadeDuration = .08f; button.colors = colors;
        var text = button.GetComponentInChildren<TextMeshProUGUI>(true);
        Stretch(text.rectTransform); text.rectTransform.offsetMin = new Vector2(24, 0); text.rectTransform.offsetMax = new Vector2(-52, 0);
        text.font = font; text.text = title; text.fontSize = primary ? 23 : 19;
        text.fontStyle = FontStyles.Normal; text.color = Ink; text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableAutoSizing = false; text.textWrappingMode = TextWrappingModes.NoWrap; text.raycastTarget = false;
        Box(button.transform, "Accent", -275, 0, 2, 44, primary ? Mint : new Color(.41f, .8f, .85f, .45f));
        Label(button.transform, "Arrow", ">", 246, 0, 22, 32, 22, primary ? Mint : Muted);
    }

    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = parent.Find(name) as RectTransform;
        if (!rect) { rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); rect.SetParent(parent, false); }
        rect.gameObject.layer = parent.gameObject.layer; Place(rect, x, y, w, h); return rect;
    }
    static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition3D = new Vector3(x, y, 0); rect.sizeDelta = new Vector2(w, h);
        rect.localScale = Vector3.one; rect.localRotation = Quaternion.identity;
    }
    static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; rect.localScale = Vector3.one; }
    static void Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var rect = Rect(parent, name, x, y, w, h); var image = rect.GetComponent<Image>();
        if (!image) image = rect.gameObject.AddComponent<Image>(); image.color = color; image.raycastTarget = false;
    }
    static TextMeshProUGUI Label(Transform parent, string name, string value, float x, float y, float w, float h, float size, Color color)
    {
        var rect = Rect(parent, name, x, y, w, h); var text = rect.GetComponent<TextMeshProUGUI>();
        if (!text) text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font; text.text = value; text.fontSize = size; text.color = color;
        text.alignment = TextAlignmentOptions.MidlineLeft; text.textWrappingMode = TextWrappingModes.NoWrap; text.raycastTarget = false; return text;
    }
}
