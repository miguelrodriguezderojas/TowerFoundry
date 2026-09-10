using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class TurretTerminalDesigner
{
    static readonly Color Screen = new Color32(10,20,27,242), Panel = new Color32(25,40,49,255), Edge = new Color32(65,88,99,255), Ink = new Color32(228,239,241,255), Mint = new Color32(97,224,194,255), Muted = new Color32(155,177,188,255);
    static TMP_FontAsset font;
    [MenuItem("Tools/Tower Foundry/Apply turret terminal design")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<TurretUI>(FindObjectsInactive.Include);
        // Release editors before removing layout components or unpacking prefab children.
        // Otherwise an Inspector can retain targets that disappear during the rebuild.
        Selection.objects = new Object[0];
        ActiveEditorTracker.sharedTracker.ForceRebuild();
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Design turret terminal");
        var host = (RectTransform)ui.transform;
        host.anchorMin = Vector2.zero; host.anchorMax = Vector2.one;
        host.offsetMin = host.offsetMax = Vector2.zero; host.localScale = Vector3.one;
        var so = new SerializedObject(ui);
        font = ((TextMeshProUGUI)so.FindProperty("turretName").objectReferenceValue).font;
        var root = (GameObject)so.FindProperty("layout").objectReferenceValue;
        foreach (var g in root.GetComponents<LayoutGroup>()) Object.DestroyImmediate(g);
        foreach (Transform child in root.transform) child.gameObject.SetActive(false);
        var rootImage = root.GetComponent<Image>(); rootImage.color = Color.clear; rootImage.raycastTarget = false;
        Place((RectTransform)root.transform, 20, 0, 1040, 680);
        var r = (RectTransform)root.transform; r.anchorMin = r.anchorMax = new Vector2(0,.5f); r.pivot = new Vector2(0,.5f);
        var view = Ensure<TurretInspectionView>(root);
        var quick = Box(root.transform,"QuickStatus",Screen,0,0,320,452);
        view.previewGroup = Ensure<CanvasGroup>(quick.gameObject);
        Box(quick,"Accent",Mint,0,0,3,452);
        Label(quick,"Serial","TF / FIELD TURRET",14,Mint,20,18,280,22);
        MoveText(so,"turretName",quick,20,48,280,58,27);
        var identity=(TextMeshProUGUI)so.FindProperty("turretName").objectReferenceValue;
        identity.enableAutoSizing=true;identity.fontSizeMin=18;identity.fontSizeMax=27;
        MoveText(so,"statusText",quick,20,110,280,24,15);
        Box(quick,"Divider",Edge,20,146,280,1);
        view.combat = Label(quick,"Combat","0  RANGE\n0  SHOTS / MIN",19,Ink,20,158,280,92);
        Label(quick,"DamageLabel","DAMAGE SYSTEM",12,Muted,20,256,280,18);
        view.damage = Label(quick,"Damage","NO DAMAGE SYSTEM",17,Ink,20,278,280,24);
        view.effects = Label(quick,"Effects","NO ADDITIONAL EFFECTS",14,Mint,20,310,280,25);
        view.condition = Label(quick,"Condition","CONDITION  100% / WEAR  0%",13,Ink,20,352,280,22);
        view.conditionFill = Bar(quick,"ConditionBar",20,382,280);
        Label(quick,"RepairLabel","TOTAL REPAIR COST",12,Muted,20,408,204,24);
        view.previewRepairCost = Label(quick,"RepairCost","0",18,Ink,228,404,72,28);
        view.previewRepairCost.alignment = TextAlignmentOptions.Right;
        view.hint = Label(quick,"Hint","INTERACT / INSPECT & CONTROL",12,Muted,12,466,308,24);
        var moduleCard = Box(root.transform,"ModulePreview",Screen,336,0,280,208);
        var modulePreview = Ensure<TurretModulePreviewUI>(moduleCard.gameObject);
        modulePreview.group = Ensure<CanvasGroup>(moduleCard.gameObject);
        Box(moduleCard,"Accent",Mint,0,0,280,2);
        Label(moduleCard,"Label","INSTALL PREVIEW / MODULE EFFECTS",11,Mint,16,16,248,20);
        modulePreview.iconPlate = Box(moduleCard,"IconPlate",Muted,16,46,34,34).gameObject;
        modulePreview.icon = Box(modulePreview.iconPlate.transform,"Icon",Color.white,0,0,34,34).GetComponent<Image>();
        modulePreview.icon.preserveAspect = true;
        modulePreview.moduleName = Label(moduleCard,"ModuleName","",18,Ink,62,44,202,44);
        modulePreview.moduleName.enableAutoSizing=true;modulePreview.moduleName.fontSizeMin=13;modulePreview.moduleName.fontSizeMax=18;
        Box(moduleCard,"Divider",Edge,16,92,248,1);
        modulePreview.changes = Label(moduleCard,"Changes","",16,Ink,16,104,248,92);
        modulePreview.changes.textWrappingMode=TextWrappingModes.NoWrap;
        modulePreview.changes.enableAutoSizing=true;modulePreview.changes.fontSizeMin=10;modulePreview.changes.fontSizeMax=16;
        view.modulePreview = modulePreview;
        var detail = Box(root.transform,"Inspection",Screen,336,0,704,680);
        if (!detail.GetComponent<RectMask2D>()) detail.gameObject.AddComponent<RectMask2D>();
        view.detail = detail;
        view.detailGroup = Ensure<CanvasGroup>(detail.gameObject);
        var content = Box(detail,"Content",Color.clear,0,0,704,680);
        Label(content,"Eyebrow","ENGINEERING / DIAGNOSTIC ACCESS",14,Mint,24,18,590,22);
        Label(content,"Title","Turret inspection",28,Ink,24,48,600,42);
        Box(content,"Line",Edge,24,106,656,1);
        Label(content,"StatLabel","LIVE STATISTICS",14,Muted,24,120,320,24);
        Label(content,"ModuleLabel","MODULE CONDITION",14,Muted,378,120,300,24);
        Box(content,"ColumnLine",Edge,354,120,1,454);
        var viewport = Box(content,"StatisticsViewport",Color.clear,24,158,318,406);
        viewport.GetComponent<Image>().raycastTarget = true;
        if (!viewport.GetComponent<RectMask2D>()) viewport.gameObject.AddComponent<RectMask2D>();
        view.statistics = Label(viewport,"Statistics","",17,Ink,0,0,314,900);
        view.statistics.textWrappingMode = TextWrappingModes.NoWrap;
        view.statisticsScroll = Ensure<ScrollRect>(viewport.gameObject);
        view.statisticsScroll.viewport = viewport; view.statisticsScroll.content = view.statistics.rectTransform;
        view.statisticsScroll.horizontal = false; view.statisticsScroll.vertical = true; view.statisticsScroll.scrollSensitivity = 28;
        view.statisticsScroll.movementType = ScrollRect.MovementType.Clamped;
        Label(content,"ScrollHint","SCROLL / MORE STATISTICS",12,Muted,24,570,318,20);
        var modules = so.FindProperty("moduleStatus");
        for(int i=0;i<modules.arraySize;i++) StyleModule((ModuleStatus)modules.GetArrayElementAtIndex(i).objectReferenceValue, content, i);
        Label(content,"RepairLabel","REPAIR COST",12,Muted,378,570,150,24);
        MoveText(so,"repairCost",content,550,570,128,24,16);
        Box(content,"Footer",Panel,0,610,704,70);
        Label(content,"Orientation","ORIENTATION / 15 DEG",13,Muted,24,626,210,34);
        MoveButton((Button)so.FindProperty("rotateLeftButton").objectReferenceValue,content,"ROTATE LEFT",244,626,174,36);
        MoveButton((Button)so.FindProperty("rotateRightButton").objectReferenceValue,content,"ROTATE RIGHT",430,626,174,36);
        var close = Box(content,"Close",Panel,638,24,42,42);
        var button = Ensure<Button>(close.gameObject); button.targetGraphic = close.GetComponent<Image>();
        close.GetComponent<Image>().raycastTarget = true;
        Label(close,"Label","X",20,Ink,0,0,42,42).alignment = TextAlignmentOptions.Center;
        so.FindProperty("inspectionView").objectReferenceValue = view; so.ApplyModifiedPropertiesWithoutUndo();
        view.closeButton = button;
        view.SetState(TurretUI.ViewState.Hidden);
        root.SetActive(false);
        EditorUtility.SetDirty(ui); EditorUtility.SetDirty(view);
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene); EditorSceneManager.SaveScene(ui.gameObject.scene);
        Selection.activeGameObject = ui.gameObject;
        ActiveEditorTracker.sharedTracker.ForceRebuild();
        Debug.Log("Turret terminal authored and saved.");
    }
    static void StyleModule(ModuleStatus status, Transform parent, int index)
    {
        if (PrefabUtility.IsPartOfPrefabInstance(status.gameObject)) PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(status.gameObject), PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        status.transform.SetParent(parent,false); status.gameObject.SetActive(true);
        foreach(var g in status.GetComponentsInChildren<LayoutGroup>(true)) Object.DestroyImmediate(g);
        Place((RectTransform)status.transform,378,158+index*100,300,92);
        foreach(Transform child in status.transform) child.gameObject.SetActive(false);
        var so = new SerializedObject(status);
        var icon = (Image)so.FindProperty("icon").objectReferenceValue;
        var iconPlate=Box(status.transform,"IconPlate",Muted,0,0,40,40);iconPlate.SetAsFirstSibling();
        icon.transform.SetParent(status.transform,false); icon.gameObject.SetActive(true); Place(icon.rectTransform,0,0,40,40); icon.preserveAspect=true;
        so.FindProperty("moduleName").objectReferenceValue=Label(status.transform,"ModuleName",status.GetModuleSlot().ToString(),16,Ink,50,0,245,24);
        so.FindProperty("conditionText").objectReferenceValue=Label(status.transform,"ConditionText","NO MODULE INSTALLED",12,Muted,50,28,245,20);
        so.FindProperty("conditionFill").objectReferenceValue=Bar(status.transform,"ConditionBar",0,58,206);
        MoveButton((Button)so.FindProperty("dismantleButton").objectReferenceValue,status.transform,"REMOVE",218,53,82,26);
        Box(status.transform,"Separator",Edge,0,90,300,1);
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void MoveText(SerializedObject so,string field,Transform parent,float x,float y,float w,float h,int size)
    {
        var text=(TextMeshProUGUI)so.FindProperty(field).objectReferenceValue;
        text.transform.SetParent(parent,false);text.gameObject.SetActive(true);Place(text.rectTransform,x,y,w,h);Style(text,size,Ink);
    }
    static void MoveButton(Button button,Transform parent,string title,float x,float y,float w,float h)
    {
        button.transform.SetParent(parent,false);button.gameObject.SetActive(true);Place((RectTransform)button.transform,x,y,w,h);
        button.GetComponent<Image>().color=Edge;
        button.GetComponent<Image>().raycastTarget=true;
        foreach(Transform child in button.transform) child.gameObject.SetActive(false);
        Label(button.transform,"TerminalLabel",title,12,Ink,0,0,w,h).alignment=TextAlignmentOptions.Center;
    }
    static Image Bar(Transform parent,string name,float x,float y,float width)
    {
        var back=Box(parent,name,Edge,x,y,width,6); var fill=Box(back,"Fill",Mint,0,0,width,6);
        fill.anchorMin=Vector2.zero;fill.anchorMax=Vector2.one;fill.offsetMin=fill.offsetMax=Vector2.zero;
        return fill.GetComponent<Image>();
    }
    static RectTransform Box(Transform parent,string name,Color color,float x,float y,float w,float h)
    {
        var existing=parent.Find(name);
        var rect=existing!=null ? (RectTransform)existing : (RectTransform)new GameObject(name,typeof(RectTransform),typeof(Image)).transform;
        rect.SetParent(parent,false);rect.gameObject.SetActive(true);Place(rect,x,y,w,h);
        var img=rect.GetComponent<Image>();img.color=color;img.raycastTarget=false;
        return rect;
    }
    static TextMeshProUGUI Label(Transform parent,string name,string value,int size,Color color,float x,float y,float w,float h)
    {
        var existing=parent.Find(name);
        var t=existing!=null ? existing.GetComponent<TextMeshProUGUI>() : new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        t.transform.SetParent(parent,false);t.gameObject.SetActive(true);Place(t.rectTransform,x,y,w,h);Style(t,size,color);t.text=value;return t;
    }
    static void Style(TextMeshProUGUI t,int size,Color color)
    {
        t.font=font;t.fontSize=size;t.color=color;t.enableAutoSizing=false;t.alignment=TextAlignmentOptions.TopLeft;t.raycastTarget=false;t.overflowMode=TextOverflowModes.Ellipsis;t.textWrappingMode=TextWrappingModes.Normal;
    }
    static T Ensure<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c != null ? c : go.AddComponent<T>(); }
    static void Place(RectTransform r,float x,float y,float w,float h)
    {
        r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;
    }
}

