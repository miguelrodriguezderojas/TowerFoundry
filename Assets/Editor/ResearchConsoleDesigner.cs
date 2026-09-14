using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Authors the research terminal and its reusable card prefab in the open scene.</summary>
public static class ResearchConsoleDesigner
{
    public const string CardPath = "Assets/Prefabs/UI/Research/ResearchUnlockCard.prefab";
    private static readonly Color Shell = new Color32(39, 49, 58, 255);
    private static readonly Color Screen = new Color32(10, 20, 27, 248);
    private static readonly Color Panel = new Color32(25, 40, 49, 255);
    private static readonly Color Ink = new Color32(228, 239, 241, 255);
    private static readonly Color Muted = new Color32(155, 177, 188, 255);
    private static readonly Color Mint = new Color32(97, 224, 194, 255);
    private static TMP_FontAsset font;
    private static Sprite panel;

    [MenuItem("Tools/Tower Foundry/Create research console UI")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var console = GameObject.Find("ResearchConsole");
        if (console == null) throw new InvalidOperationException("Open the scene containing ResearchConsole.");
        var existingUI = Object.FindAnyObjectByType<ResearchConsoleUI>(FindObjectsInactive.Include);
        if (existingUI != null && new SerializedObject(existingUI).FindProperty("uiRoot").objectReferenceValue != null)
            throw new InvalidOperationException("Research UI already exists; edit its serialized components directly.");
        var canvas = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)
            .First(c => c.renderMode == RenderMode.ScreenSpaceOverlay);
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include)
            .GetComponentInChildren<TextMeshProUGUI>(true).font;
        panel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/UI/Research"))
            AssetDatabase.CreateFolder("Assets/Prefabs/UI", "Research");
        var template = CreateCard();
        var prefab = PrefabUtility.SaveAsPrefabAsset(template.gameObject, CardPath);
        Object.DestroyImmediate(template.gameObject);

        var managerObject = new GameObject("ResearchUnlockManager");
        Undo.RegisterCreatedObjectUndo(managerObject, "Create research manager");
        var manager = managerObject.AddComponent<ResearchUnlockManager>();
        var managerConfig = new SerializedObject(manager);
        Set(managerConfig, "economy", Object.FindAnyObjectByType<PlayerEconomy>());
        Set(managerConfig, "weaponTechTree", Object.FindAnyObjectByType<WeaponTechTreeManager>());
        Set(managerConfig, "moduleTechTree", Object.FindAnyObjectByType<TechTreeManager>());
        Set(managerConfig, "turretManager", Object.FindAnyObjectByType<TurretManager>());
        managerConfig.ApplyModifiedPropertiesWithoutUndo();

        var host = existingUI != null ? (RectTransform)existingUI.transform : Rect(canvas.transform, "ResearchConsoleUI");
        Stretch(host);
        if (existingUI == null) Undo.RegisterCreatedObjectUndo(host.gameObject, "Create research UI");
        else Undo.RegisterFullObjectHierarchyUndo(host.gameObject, "Configure research UI");
        var root = Box(host, "Layout", new Color(.015f, .024f, .032f, .90f));
        Stretch(root);
        var monitor = Box(root, "ResearchTerminal", Shell);
        monitor.anchorMin = monitor.anchorMax = monitor.pivot = new Vector2(.5f, .5f);
        monitor.sizeDelta = new Vector2(1680, 900);
        monitor.gameObject.AddComponent<WorkbenchTerminalFit>();
        Label(monitor, "HardwareName", "TOWER FOUNDRY   /   INDUSTRIAL SYSTEMS", 16, Muted, 32, 14, 1100, 28);
        Label(monitor, "Serial", "RC-03   /   RESEARCH", 14, Muted, 1350, 14, 280, 28);
        var screen = Box(monitor, "Screen", Screen); Place(screen, 28, 62, 1624, 790);
        var header = Box(screen, "Header", Panel); Place(header, 0, 0, 1624, 110);
        Label(header, "SystemLabel", "RESEARCH CONSOLE / TECHNOLOGY DEVELOPMENT", 15, Mint, 24, 12, 1000, 26);
        Label(header, "Title", "Expand your capabilities", 34, Ink, 24, 43, 1000, 48);
        var balance = Label(header, "Balance", "AVAILABLE BALANCE  /  0", 18, Mint, 1040, 42, 480, 40);
        var close = Button(header, "Close", "X", 1536, 20, 64, 68);
        var status = Label(screen, "Status", "Unlock new technology.", 19, Muted, 28, 724, 1560, 42);

        var purchase = Rect(screen, "PurchasePanel"); Place(purchase, 28, 140, 1568, 560);
        Label(purchase, "Eyebrow", "01 / NEW RESEARCH OPPORTUNITY", 17, Mint, 200, 64, 1168, 30);
        Label(purchase, "Title", "Discover your next upgrade", 48, Ink, 200, 120, 1168, 70);
        Label(purchase, "Description", "Research weapon technology, turret modules and new turret slots.\nChoose one of up to three discoveries to unlock.", 25, Muted, 200, 215, 1168, 90);
        var price = Label(purchase, "Price", "RESEARCH COST  /  250", 28, Ink, 200, 340, 700, 52);
        var buy = Button(purchase, "PurchaseButton", "START RESEARCH  >", 200, 416, 570, 76);

        var selection = Rect(screen, "SelectionPanel"); Place(selection, 28, 136, 1568, 580);
        Label(selection, "Title", "SELECT RESEARCH", 24, Mint, 0, 0, 1568, 40);
        var row = Rect(selection, "Cards"); Place(row, 0, 60, 1568, 510);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 22; layout.childControlWidth = true; layout.childControlHeight = true;
        layout.childForceExpandWidth = false; layout.childForceExpandHeight = true;
        layout.childAlignment = TextAnchor.MiddleCenter;
        var cards = new ResearchUnlockCard[3];
        for (int i = 0; i < 3; i++)
        {
            var card = (GameObject)PrefabUtility.InstantiatePrefab(prefab, row);
            card.name = "ResearchOption" + (i + 1);
            cards[i] = card.GetComponent<ResearchUnlockCard>();
        }
        Label(monitor, "Footer", "BASE LOGISTICS   //   RESEARCH DIVISION                                      ESC / CLOSE     -     PENDING CHOICES ARE KEPT", 15, Muted, 32, 864, 1600, 24);
        var ui = existingUI != null ? existingUI : host.gameObject.AddComponent<ResearchConsoleUI>();
        var config = new SerializedObject(ui);
        Set(config, "uiRoot", root.gameObject); Set(config, "unlockManager", manager);
        Set(config, "purchasePanel", purchase.gameObject); Set(config, "selectionPanel", selection.gameObject);
        Set(config, "priceText", price); Set(config, "balanceText", balance); Set(config, "statusText", status);
        Set(config, "purchaseButton", buy); Set(config, "closeButton", close);
        var array = config.FindProperty("cards"); array.arraySize = cards.Length;
        for (int i = 0; i < cards.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = cards[i];
        config.ApplyModifiedPropertiesWithoutUndo();
        var interactable = console.GetComponent<ResearchConsole>() ?? Undo.AddComponent<ResearchConsole>(console);
        var interactionConfig = new SerializedObject(interactable);
        Set(interactionConfig, "researchConsoleUI", ui); interactionConfig.ApplyModifiedProperties();
        selection.gameObject.SetActive(false);
        root.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(console.scene);
        EditorSceneManager.SaveScene(console.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Research console, independent manager and reusable card prefab created and wired.");
    }

    private static ResearchUnlockCard CreateCard()
    {
        var root = Box(null, "ResearchUnlockCard", Panel); root.sizeDelta = new Vector2(508, 510);
        var element = root.gameObject.AddComponent<LayoutElement>(); element.preferredWidth = 508;
        var rail = Box(root, "Accent", Mint); Place(rail, 0, 0, 508, 3);
        var category = Label(root, "Category", "FPS WEAPON", 16, Mint, 24, 16, 460, 28);
        var well = Box(root, "IconWell", Screen); Place(well, 24, 60, 110, 106);
        var icon = Box(well, "Icon", Color.white).GetComponent<Image>();
        Place(icon.rectTransform, 8, 8, 94, 90); icon.preserveAspect = true; icon.raycastTarget = false;
        var fallback = Label(well, "IconFallback", "[ T ]", 34, Mint, 0, 0, 110, 106);
        fallback.alignment = TextAlignmentOptions.Center;
        var name = Label(root, "Name", "Technology name", 28, Ink, 154, 60, 330, 106);
        var description = Label(root, "Description", "Technology description", 23, Muted, 24, 194, 460, 110);
        var details = Label(root, "Details", "Technology details", 18, Mint, 24, 322, 460, 74);
        var select = Button(root, "UnlockButton", "UNLOCK  >", 24, 426, 460, 60);
        var card = root.gameObject.AddComponent<ResearchUnlockCard>();
        var config = new SerializedObject(card);
        Set(config, "icon", icon); Set(config, "iconFallback", fallback); Set(config, "displayName", name);
        Set(config, "category", category); Set(config, "description", description); Set(config, "details", details);
        Set(config, "selectButton", select); config.ApplyModifiedPropertiesWithoutUndo();
        return card;
    }

    private static RectTransform Rect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.layer = LayerMask.NameToLayer("UI");
        var rect = (RectTransform)go.transform; rect.SetParent(parent, false); return rect;
    }
    private static RectTransform Box(Transform parent, string name, Color color)
    {
        var rect = Rect(parent, name); var image = rect.gameObject.AddComponent<Image>();
        image.sprite = panel; image.type = Image.Type.Sliced; image.color = color; return rect;
    }
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y); rect.sizeDelta = new Vector2(width, height);
    }
    private static TextMeshProUGUI Label(Transform parent, string name, string text, float size, Color color,
        float x, float y, float width, float height)
    {
        var rect = Rect(parent, name); Place(rect, x, y, width, height);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>(); label.font = font;
        label.text = text; label.fontSize = size; label.color = color; label.raycastTarget = false;
        label.enableAutoSizing = true; label.fontSizeMin = size * .75f; label.fontSizeMax = size;
        label.alignment = TextAlignmentOptions.MidlineLeft; return label;
    }
    private static Button Button(Transform parent, string name, string text, float x, float y, float width, float height)
    {
        var rect = Box(parent, name, Shell); Place(rect, x, y, width, height);
        var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = rect.GetComponent<Image>();
        var colors = button.colors; colors.highlightedColor = new Color(.65f, 1f, .89f); colors.pressedColor = new Color(.45f, .8f, .7f);
        colors.disabledColor = new Color(.35f, .4f, .43f, .65f); button.colors = colors;
        Label(rect, "Label", text, 22, Mint, 12, 0, width - 24, height).alignment = TextAlignmentOptions.Center;
        return button;
    }
    private static void Set(SerializedObject target, string property, Object value) => target.FindProperty(property).objectReferenceValue = value;
}
