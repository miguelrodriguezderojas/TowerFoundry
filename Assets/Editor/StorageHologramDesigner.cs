using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authors compact world-space readings without changing storage bindings or world poses.</summary>
public static class StorageHologramDesigner
{
    public static readonly string[] PrefabPaths = {
        "Assets/Prefabs/ScrewStorage.prefab", "Assets/Prefabs/TurretPlacement.prefab", "Assets/Prefabs/MultiTool.prefab"
    };
    static readonly Color Cyan = new Color32(105, 204, 218, 255);

    [MenuItem("Tools/Tower Foundry/Apply storage hologram")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Exit Play Mode first.");
        var coin = AssetDatabase.LoadAllAssetsAtPath("Assets/TextMesh Pro/Resources/Sprite Assets/InlineIcons.png")
            .OfType<Sprite>().First(s => s.name == "coins");
        foreach (var path in PrefabPaths)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                foreach (var ui in root.GetComponentsInChildren<StorageUI>(true)) Style(ui, coin);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Storage holograms applied to all three source prefabs; storage references and world poses preserved.");
    }

    static void Style(StorageUI ui, Sprite coin)
    {
        var data = new SerializedObject(ui);
        var text = (TextMeshProUGUI)data.FindProperty("amountText").objectReferenceValue;
        var canvas = (RectTransform)ui.transform;
        // Retain each device's original width and transform, including the much smaller tool display.
        float width = canvas.sizeDelta.x;
        canvas.sizeDelta = new Vector2(width, width * 100 / 360);
        var surface = Rect(canvas, "HolographicReadout", 0, 0, 360, 100);
        surface.localScale = Vector3.one * (width / 360);
        var decoration = Rect(surface, "ProjectionLines", 0, 0, 360, 100);
        var group = decoration.GetComponent<CanvasGroup>();
        if (!group) group = decoration.gameObject.AddComponent<CanvasGroup>();
        group.alpha = .72f; group.interactable = false; group.blocksRaycasts = false;
        Line(decoration, "UpperRail", 0, 42, 306, 1.4f, .55f);
        Line(decoration, "LowerRail", 0, -42, 306, 1.4f, .4f);
        Line(decoration, "UpperHalo", 0, 42, 306, 5, .065f);
        Line(decoration, "LowerHalo", 0, -42, 306, 5, .05f);
        for (int side = -1; side <= 1; side += 2)
        {
            Line(decoration, "Bracket" + side, side * 175, 0, 2, 30, .85f);
            Line(decoration, "BracketTop" + side, side * 169, 15, 12, 2, .85f);
            Line(decoration, "BracketBottom" + side, side * 169, -15, 12, 2, .65f);
        }
        for (int i = 0; i < 3; i++) Line(decoration, "Signal" + i, -8 + i * 8, -42, 4, 3, .9f - i * .2f);
        var icon = Rect(surface, "CurrencyIcon", -139, 0, 34, 34);
        var image = icon.GetComponent<Image>();
        if (!image) image = icon.gameObject.AddComponent<Image>();
        image.sprite = coin; image.preserveAspect = true; image.color = new Color(1, 1, 1, .88f); image.raycastTarget = false;
        text.transform.SetParent(surface, false);
        Place(text.rectTransform, 25, 0, 258, 78);
        text.fontSize = 62; text.enableAutoSizing = true; text.fontSizeMin = 30; text.fontSizeMax = 62;
        text.fontStyle = FontStyles.Normal; text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap; text.overflowMode = TextOverflowModes.Overflow;
        text.margin = Vector4.zero; text.characterSpacing = 0; text.raycastTarget = false;
        text.color = new Color32(180, 234, 240, 255); text.text = "0";
        var feedback = ui.GetComponent<StorageReadoutFeedback>();
        if (!feedback) feedback = ui.gameObject.AddComponent<StorageReadoutFeedback>();
        var fx = new SerializedObject(feedback);
        fx.FindProperty("decoration").objectReferenceValue = group;
        fx.FindProperty("amount").objectReferenceValue = text;
        fx.ApplyModifiedPropertiesWithoutUndo();
        data.FindProperty("feedback").objectReferenceValue = feedback;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = parent.Find(name) as RectTransform;
        if (!rect) { rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); rect.SetParent(parent, false); }
        rect.gameObject.layer = parent.gameObject.layer;
        Place(rect, x, y, w, h); return rect;
    }
    static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition3D = new Vector3(x, y, 0); rect.sizeDelta = new Vector2(w, h);
        rect.localScale = Vector3.one; rect.localRotation = Quaternion.identity;
    }
    static void Line(Transform parent, string name, float x, float y, float w, float h, float alpha)
    {
        var rect = Rect(parent, name, x, y, w, h);
        var image = rect.GetComponent<Image>();
        if (!image) image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(Cyan.r, Cyan.g, Cyan.b, alpha); image.raycastTarget = false;
    }
}
