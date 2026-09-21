using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Restyles the existing compass in place, preserving its controller and warning identities.</summary>
public static class CompassTacticalDesigner
{
    static readonly Color Cyan = new Color32(105, 204, 218, 255);
    static readonly Color Ink = new Color32(224, 248, 250, 255);
    static TMP_FontAsset font;

    [MenuItem("Tools/Tower Foundry/Apply tactical compass")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<CompassUI>(FindObjectsInactive.Include);
        if (!ui) throw new System.InvalidOperationException("Open the scene containing CompassUI first.");
        var binding = new SerializedObject(ui);
        var rotor = (RectTransform)binding.FindProperty("compassParent").objectReferenceValue;
        if (!rotor) throw new System.InvalidOperationException("CompassParent is not assigned.");
        var warnings = rotor.GetComponentsInChildren<CompassWarning>(true);
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include)?.GetComponentInChildren<TMP_Text>(true)?.font;
        if (!font) font = TMP_Settings.defaultFontAsset;
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Design tactical compass");
        var root = (RectTransform)ui.transform;
        root.anchorMin = root.anchorMax = root.pivot = new Vector2(0, 1);
        root.anchoredPosition = new Vector2(24, -24); root.sizeDelta = new Vector2(248, 282);

        Backing(root, "HeaderBacking", 0, 130, 240, 21);
        Backing(root, "FooterBacking", 0, -131, 232, 18);

        var housing = Graphic(root, "TacticalHousing", 0, 0, 240, CompassTacticalGraphic.Shape.Housing);
        housing.transform.SetAsFirstSibling();
        var scan = Graphic(root, "PerimeterGlint", 0, 0, 240, CompassTacticalGraphic.Shape.Sweep);
        scan.transform.SetSiblingIndex(1);
        Place(rotor, 0, 0, 240, 240);
        // Keep the original Image component available for existing references; only retire its artwork.
        var dial = rotor.Find("Compass") as RectTransform;
        if (dial) { Place(dial, 0, 0, 240, 240); DisableImage(dial); }
        Graphic(rotor, "PrecisionDial", 0, 0, 240, CompassTacticalGraphic.Shape.Dial).transform.SetAsFirstSibling();
        string[] names = { "N", "E", "S", "W" };
        var labels = new RectTransform[4];
        for (int i = 0; i < 4; i++)
        {
            float angle = i * Mathf.PI / 2;
            var label = Label(rotor, "Cardinal" + names[i], names[i], Mathf.Sin(angle) * 64, Mathf.Cos(angle) * 64, 24, 24, 17, i == 0 ? Ink : Cyan);
            label.fontStyle = FontStyles.Bold; labels[i] = label.rectTransform;
        }
        var groups = new CanvasGroup[warnings.Length];
        for (int i = 0; i < warnings.Length; i++)
        {
            var warning = (RectTransform)warnings[i].transform;
            Vector2 direction = warning.anchoredPosition.normalized;
            Place(warning, direction.x * 102, direction.y * 102, 28, 28);
            warning.rotation = Quaternion.identity;
            DisableImage(warning);
            var icon = Graphic(warning, "ThreatGlyph", 0, 0, 28, CompassTacticalGraphic.Shape.Threat);
            groups[i] = icon.GetComponent<CanvasGroup>();
            if (!groups[i]) groups[i] = Undo.AddComponent<CanvasGroup>(icon.gameObject);
            groups[i].alpha = .92f; groups[i].interactable = false; groups[i].blocksRaycasts = false;
        }
        var arrow = root.Find("FixedArrow") as RectTransform;
        if (!arrow) arrow = Rect(root, "FixedArrow", 0, 3, 40, 40);
        Place(arrow, 0, 3, 40, 40); DisableImage(arrow);
        Graphic(arrow, "HeadingPointer", 0, 0, 40, CompassTacticalGraphic.Shape.Pointer);
        Label(root, "HeadingCaption", "HDG", 0, -37, 46, 16, 9, Cyan);
        var heading = Label(root, "HeadingDegrees", "000°", 0, -20, 56, 22, 14, Ink);
        heading.fontStyle = FontStyles.Bold;
        var title = Label(root, "DeviceLabel", "VECTOR / NAV", -28, 130, 180, 18, 11, Ink);
        title.alignment = TextAlignmentOptions.MidlineLeft; title.characterSpacing = 2;
        Label(root, "DeviceIndex", "01", 108, 130, 24, 18, 10, Cyan);
        Rail(root, "TitleRail", 0, 117, 232, 1, .3f);
        Rail(root, "TitleAccent", -105, 117, 22, 2, .95f);
        Label(root, "Footer", "DIRECTIONAL THREATS", 0, -131, 224, 16, 9, Cyan).characterSpacing = 1.5f;
        Rail(root, "FooterRail", 0, -119, 232, 1, .22f);
        var fx = ui.GetComponent<CompassPresentation>();
        if (!fx) fx = Undo.AddComponent<CompassPresentation>(ui.gameObject);
        var data = new SerializedObject(fx);
        data.FindProperty("compass").objectReferenceValue = rotor;
        data.FindProperty("glint").objectReferenceValue = scan.rectTransform;
        data.FindProperty("heading").objectReferenceValue = heading;
        SetArray(data, "cardinalLabels", labels); SetArray(data, "warningGlows", groups);
        data.ApplyModifiedProperties();
        foreach (var graphic in root.GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
        Debug.Log("Tactical CompassUI applied. Original compassParent, warnings and FixedArrow retained.");
    }

    static void SetArray(SerializedObject data, string name, Object[] values)
    {
        var array = data.FindProperty(name); array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }
    static void DisableImage(RectTransform rect) { var image = rect.GetComponent<Image>(); if (image) image.enabled = false; }
    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = parent.Find(name) as RectTransform;
        if (!rect)
        {
            rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            Undo.RegisterCreatedObjectUndo(rect.gameObject, "Create compass detail"); rect.SetParent(parent, false);
        }
        rect.gameObject.layer = parent.gameObject.layer;
        Place(rect, x, y, w, h); return rect;
    }
    static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition3D = new Vector3(x, y, 0); rect.sizeDelta = new Vector2(w, h);
        rect.localScale = Vector3.one; rect.localRotation = Quaternion.identity;
    }
    static CompassTacticalGraphic Graphic(Transform parent, string name, float x, float y, float size, CompassTacticalGraphic.Shape shape)
    {
        var rect = Rect(parent, name, x, y, size, size);
        var g = rect.GetComponent<CompassTacticalGraphic>();
        if (!g) g = Undo.AddComponent<CompassTacticalGraphic>(rect.gameObject);
        g.Design = shape; g.color = Color.white; g.raycastTarget = false; return g;
    }
    static TextMeshProUGUI Label(Transform parent, string name, string value, float x, float y, float w, float h, float size, Color color)
    {
        var rect = Rect(parent, name, x, y, w, h);
        var text = rect.GetComponent<TextMeshProUGUI>();
        if (!text) text = Undo.AddComponent<TextMeshProUGUI>(rect.gameObject);
        text.font = font; text.text = value; text.fontSize = size; text.fontStyle = FontStyles.Normal;
        text.color = color; text.alignment = TextAlignmentOptions.Center; text.margin = Vector4.zero;
        text.textWrappingMode = TextWrappingModes.NoWrap; text.raycastTarget = false;
        return text;
    }
    static void Rail(Transform parent, string name, float x, float y, float w, float h, float alpha)
    {
        var rect = Rect(parent, name, x, y, w, h);
        var image = rect.GetComponent<Image>();
        if (!image) image = Undo.AddComponent<Image>(rect.gameObject);
        image.color = new Color(Cyan.r, Cyan.g, Cyan.b, alpha); image.raycastTarget = false;
    }
    static void Backing(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = Rect(parent, name, x, y, w, h);
        var image = rect.GetComponent<Image>();
        if (!image) image = Undo.AddComponent<Image>(rect.gameObject);
        image.color = new Color(.025f, .055f, .072f, .68f); image.raycastTarget = false;
        rect.SetAsFirstSibling();
    }
}
