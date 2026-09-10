using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Authoring only: restyles the existing slots without replacing their bindings.</summary>
public static class InventoryTerminalDesigner
{
    const string SlotPrefab = "Assets/Prefabs/UI/Inventory/InventorySlot.prefab";
    static readonly Color Idle = new Color32(65, 88, 99, 105);
    static readonly Color Active = new Color32(97, 224, 194, 255);
    static readonly Color Muted = new Color32(155, 177, 188, 255);
    static Sprite panel;
    static TMP_FontAsset font;

    [MenuItem("Tools/Tower Foundry/Apply inventory terminal design")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<InventoryUI>(FindObjectsInactive.Include);
        if (ui == null) throw new InvalidOperationException("Open the gameplay scene first.");
        var data = new SerializedObject(ui);
        var bindings = data.FindProperty("inventorySlotsUI");
        if (bindings.arraySize != 9) throw new InvalidOperationException("Expected nine existing slots.");
        var slots = Enumerable.Range(0, 9).Select(i =>
            bindings.GetArrayElementAtIndex(i).objectReferenceValue as InventorySlotUI).ToArray();
        if (slots.Any(s => s == null)) throw new InvalidOperationException("Missing inventory slot binding.");
        panel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include)
            ?.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault()?.font;
        if (font == null) font = TMP_Settings.defaultFontAsset;
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Design inventory terminal");
        var prefab = PrefabUtility.LoadPrefabContents(SlotPrefab);
        try
        {
            StyleSlot(prefab.GetComponent<InventorySlotUI>(), 1);
            PrefabUtility.SaveAsPrefabAsset(prefab, SlotPrefab);
        }
        finally { PrefabUtility.UnloadPrefabContents(prefab); }

        var root = (RectTransform)ui.transform;
        Place(root, .5f, 0, 0, 24, 776, 112, new Vector2(.5f, 0));
        var shell = Box(root, "InventoryChassis", new Color32(39, 49, 58, 225), true);
        Stretch(shell, 0, 0, 0, 0); shell.SetAsFirstSibling();
        Stretch(Box(shell, "ScreenInset", new Color32(10, 20, 27, 210), true), 5, 5, 5, 5);
        Label(shell, "DeviceLabel", "FIELD KIT / 09", 10, Muted, 20, 3, 170, 16);
        var rail = Box(shell, "SignalRail", new Color32(65, 88, 99, 150));
        Place(rail, 0, 1, 130, -11, 615, 1, new Vector2(0, .5f));
        for (int i = 0; i < 3; i++)
            Place(Box(shell, "Signal" + i, i == 0 ? Active : Idle), 1, 1,
                -16 - i * 7, -10, 4, 3, new Vector2(1, .5f));
        for (int i = 0; i < 2; i++)
            Place(Box(shell, "Fastener" + i, Muted * new Color(1, 1, 1, .45f)), i, 0,
                i == 0 ? 8 : -8, 9, 3, 3, new Vector2(.5f, .5f));

        var row = (RectTransform)slots[0].transform.parent;
        Stretch(row, 16, 23, 16, 12);
        var layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(); layout.spacing = 3;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
        for (int i = 0; i < slots.Length; i++) StyleSlot(slots[i], i + 1);
        data.Update();
        data.FindProperty("defaultColor").colorValue = Idle;
        data.FindProperty("selectedColor").colorValue = Active;
        data.ApplyModifiedProperties();
        // The existing inventory starts at index zero; subsequent events retain control.
        slots[0].SetFrameColor(Active);
        foreach (var c in ui.GetComponentsInChildren<Component>(true))
        {
            EditorUtility.SetDirty(c);
            if (PrefabUtility.IsPartOfPrefabInstance(c)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }
        Canvas.ForceUpdateCanvases();
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
        EditorSceneManager.SaveScene(ui.gameObject.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Inventory terminal applied: nine original bindings preserved.");
    }

    static void StyleSlot(InventorySlotUI slot, int number)
    {
        var data = new SerializedObject(slot);
        var frame = (Image)data.FindProperty("frame").objectReferenceValue;
        var icon = (Image)data.FindProperty("slotIcon").objectReferenceValue;
        var background = frame.transform.Find("InventoryBackground").GetComponent<Image>();
        var root = (RectTransform)slot.transform;
        var layout = slot.GetComponent<LayoutElement>();
        layout.minWidth = 48; layout.preferredWidth = 80; layout.preferredHeight = 77;
        layout.flexibleWidth = 1;
        Paint(frame, Idle, true); Stretch(frame.rectTransform, 0, 0, 0, 0);
        Paint(background, new Color32(10, 20, 27, 205), true);
        Stretch(background.rectTransform, 2, 2, 2, 2);
        Stretch(icon.rectTransform, 11, 8, 11, 20);
        icon.color = Color.white; icon.preserveAspect = true; icon.raycastTarget = false;
        icon.enabled = icon.sprite != null;
        var marker = Box(background.transform, "EmptyMarker", new Color32(65, 88, 99, 110));
        Place(marker, .5f, .5f, 0, 4, 12, 1, new Vector2(.5f, .5f));
        marker.GetComponent<Image>().enabled = icon.sprite == null;
        var key = Box(root, "KeyPlate", new Color32(39, 49, 58, 245), true);
        Place(key, 0, 0, 5, 4, 21, 18, Vector2.zero);
        var label = Label(key, "SlotNumber", number.ToString(), 13, Muted, 0, 0, 21, 18);
        label.alignment = TextAlignmentOptions.Center;
        var strip = Box(root, "SelectionStrip", Idle);
        Place(strip, .5f, 1, 0, -1, 32, 3, new Vector2(.5f, 1));
        var led = Box(root, "SelectionIndicator", Idle);
        Place(led, 1, 0, -8, 10, 14, 3, new Vector2(1, .5f));
        data.FindProperty("background").objectReferenceValue = background;
        data.FindProperty("emptyMarker").objectReferenceValue = marker.GetComponent<Image>();
        var accents = data.FindProperty("selectionAccents"); accents.arraySize = 2;
        accents.GetArrayElementAtIndex(0).objectReferenceValue = strip.GetComponent<Image>();
        accents.GetArrayElementAtIndex(1).objectReferenceValue = led.GetComponent<Image>();
        data.ApplyModifiedPropertiesWithoutUndo();
        slot.SetFrameColor(Idle);
    }

    static RectTransform Box(Transform parent, string name, Color color, bool sliced = false)
    {
        var found = parent.Find(name);
        var r = found != null ? (RectTransform)found :
            new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        if (found == null) r.SetParent(parent, false);
        r.gameObject.layer = parent.gameObject.layer;
        Paint(r.GetComponent<Image>(), color, sliced); return r;
    }
    static void Paint(Image image, Color color, bool sliced)
    {
        image.color = color; image.sprite = sliced ? panel : null;
        image.type = sliced ? Image.Type.Sliced : Image.Type.Simple; image.raycastTarget = false;
    }
    static TextMeshProUGUI Label(Transform parent, string name, string text, int size,
        Color color, float x, float y, float w, float h)
    {
        var found = parent.Find(name);
        var t = found != null ? found.GetComponent<TextMeshProUGUI>() :
            new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        if (found == null) t.transform.SetParent(parent, false);
        t.gameObject.layer = parent.gameObject.layer;
        t.font = font; t.fontSize = size; t.text = text; t.color = color; t.raycastTarget = false;
        Place(t.rectTransform, 0, 1, x, -y, w, h, new Vector2(0, 1)); return t;
    }
    static void Place(RectTransform r, float ax, float ay, float x, float y, float w, float h, Vector2 pivot)
    {
        r.anchorMin = r.anchorMax = new Vector2(ax, ay); r.pivot = pivot;
        r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h); r.localScale = Vector3.one;
    }
    static void Stretch(RectTransform r, float left, float top, float right, float bottom)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(.5f, .5f);
        r.offsetMin = new Vector2(left, bottom); r.offsetMax = new Vector2(-right, -top); r.localScale = Vector3.one;
    }
}
