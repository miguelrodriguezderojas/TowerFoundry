using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Authors emergency-screen visuals without changing GameOverUI or its bindings.</summary>
public static class GameOverTerminalDesigner
{
    static readonly Color Ink = new Color32(228, 239, 241, 255);
    static readonly Color Muted = new Color32(155, 177, 188, 255);
    static readonly Color Alert = new Color32(255, 137, 104, 255);
    static readonly Color Edge = new Color32(65, 88, 99, 255);
    static TMP_FontAsset font;

    [MenuItem("Tools/Tower Foundry/Apply game over terminal")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<GameOverUI>(FindObjectsInactive.Include);
        if (!ui) throw new InvalidOperationException("Open GameScene first.");
        var data = new SerializedObject(ui);
        var root = ((GameObject)data.FindProperty("parent").objectReferenceValue).GetComponent<RectTransform>();
        var button = (Button)data.FindProperty("exitButton").objectReferenceValue;
        var panel = (RectTransform)root.Find("Background");
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include).GetComponentInChildren<TextMeshProUGUI>(true).font;
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Style game over terminal");
        Stretch((RectTransform)ui.transform);
        Stretch(root);
        var backdrop = Box(root, "EmergencyDimmer", 0, 0, 0, 0, new Color(.012f, .025f, .035f, .66f));
        Stretch(backdrop); backdrop.SetAsFirstSibling(); backdrop.GetComponent<Image>().raycastTarget = true;
        Place(panel, 0, 0, 920, 650);
        var surface = panel.GetComponent<Image>();
        surface.sprite = sprite; surface.type = Image.Type.Sliced;
        surface.color = new Color32(10, 20, 27, 240); surface.raycastTarget = true;
        var fit = panel.GetComponent<WorkbenchTerminalFit>() ?? panel.gameObject.AddComponent<WorkbenchTerminalFit>();
        var fitData = new SerializedObject(fit);
        fitData.FindProperty("referenceSize").vector2Value = new Vector2(1300, 850);
        fitData.FindProperty("margin").floatValue = 24;
        fitData.ApplyModifiedPropertiesWithoutUndo();
        if (!root.GetComponent<CanvasGroup>()) root.gameObject.AddComponent<CanvasGroup>();
        if (!root.GetComponent<HologramReveal>()) root.gameObject.AddComponent<HologramReveal>();

        var grid = Box(panel, "SignalGrid", 0, 0, 900, 630, new Color(.3f, .65f, .7f, .025f));
        grid.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalGrid.png");
        grid.GetComponent<Image>().type = Image.Type.Tiled; grid.SetAsFirstSibling();
        Box(panel, "TopRail", 0, 323, 864, 2, Alert);
        Box(panel, "BottomRail", 0, -323, 864, 1, Edge);
        Box(panel, "StatusLight", -401, 278, 6, 6, Alert);
        Label(panel, "SystemLabel", "TOWER FOUNDRY  /  DEFENSE NETWORK", -100, 278, 570, 24, 13, Muted, TextAlignmentOptions.MidlineLeft);
        Label(panel, "SystemCode", "SYS / OFFLINE", 313, 278, 182, 24, 13, Alert, TextAlignmentOptions.MidlineRight);
        Box(panel, "HeaderRule", 0, 248, 808, 1, Edge);
        Label(panel, "FailureLabel", "//  CRITICAL FAILURE", 0, 204, 700, 28, 17, Alert);
        var title = panel.Find("GameOver").GetComponent<TextMeshProUGUI>();
        Style(title, "GAME OVER", 94, Ink); Place(title.rectTransform, 0, 125, 820, 120);
        title.characterSpacing = 3;
        Label(panel, "CoreStatus", "BASE CORE DESTROYED", 0, 39, 780, 40, 27, Alert);
        Box(panel, "SignalLeft", -246, -9, 316, 1, Edge);
        Box(panel, "SignalBreak", 0, -9, 40, 3, Alert);
        Box(panel, "SignalRight", 246, -9, 316, 1, Edge);
        var info = panel.Find("InfoText").GetComponent<TextMeshProUGUI>();
        Style(info, "The base core has been destroyed.\nDefensive systems are no longer operational.", 21, Muted);
        Place(info.rectTransform, 0, -65, 780, 74);
        Label(panel, "TerminalStatus", "CORE SIGNAL LOST   /   DEFENSE SYSTEMS OFFLINE", 0, -132, 790, 26, 13, Muted);

        Place((RectTransform)button.transform, 0, -215, 568, 68);
        var image = button.GetComponent<Image>();
        image.sprite = sprite; image.type = Image.Type.Sliced; image.color = Color.white;
        button.targetGraphic = image; button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = new Color32(49, 40, 39, 255);
        colors.highlightedColor = new Color32(114, 64, 47, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(66, 33, 27, 255);
        colors.disabledColor = new Color32(32, 37, 40, 130);
        colors.colorMultiplier = 1; colors.fadeDuration = .08f; button.colors = colors;
        var caption = button.GetComponentInChildren<TextMeshProUGUI>(true);
        Style(caption, "RETURN TO MAIN MENU", 21, Ink);
        Stretch(caption.rectTransform);
        caption.rectTransform.offsetMin = new Vector2(28, 0); caption.rectTransform.offsetMax = new Vector2(-58, 0);
        caption.alignment = TextAlignmentOptions.MidlineLeft;
        Box(button.transform, "ActionAccent", -283, 0, 2, 44, Alert);
        Box(button.transform, "ActionRail", 0, 33, 536, 1, new Color(1, .54f, .41f, .45f));
        Label(button.transform, "ActionArrow", ">", 249, 0, 28, 40, 25, Alert);
        Label(panel, "Footer", "CONNECTION TERMINATED", 0, -285, 780, 24, 12, Muted);
        for (int i = 0; i < 4; i++)
        {
            float x = i % 2 == 0 ? -459 : 459;
            float y = i / 2 == 0 ? -310 : 310;
            Box(panel, "Corner" + i, x, y, 2, 26, Alert);
        }
        data.Update();
        if (data.FindProperty("parent").objectReferenceValue != root.gameObject || data.FindProperty("exitButton").objectReferenceValue != button)
            throw new InvalidOperationException("GameOver bindings changed.");
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
    }

    static void Style(TextMeshProUGUI text, string value, float size, Color color)
    {
        text.font = font; text.text = value; text.fontSize = size; text.color = color;
        text.fontStyle = FontStyles.Normal; text.enableAutoSizing = false;
        text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.NoWrap;
        text.margin = Vector4.zero; text.raycastTarget = false;
    }
    static TextMeshProUGUI Label(Transform parent, string name, string value, float x, float y, float w, float h, float size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var rect = Rect(parent, name); Place(rect, x, y, w, h);
        var text = rect.GetComponent<TextMeshProUGUI>() ?? rect.gameObject.AddComponent<TextMeshProUGUI>();
        Style(text, value, size, color); text.alignment = alignment; return text;
    }
    static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var rect = Rect(parent, name); Place(rect, x, y, w, h);
        var image = rect.GetComponent<Image>() ?? rect.gameObject.AddComponent<Image>();
        image.color = color; image.raycastTarget = false; return rect;
    }
    static RectTransform Rect(Transform parent, string name)
    {
        var rect = parent.Find(name) as RectTransform;
        if (!rect)
        {
            rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); Undo.RegisterCreatedObjectUndo(rect.gameObject, "Create emergency screen detail");
        }
        rect.gameObject.layer = parent.gameObject.layer; return rect;
    }
    static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition3D = new Vector3(x, y, 0); rect.sizeDelta = new Vector2(w, h);
        rect.localScale = Vector3.one; rect.localRotation = Quaternion.identity;
    }
    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero; rect.localScale = Vector3.one;
    }
}
