using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Authors the existing console and prefabs, preserving all gameplay bindings.</summary>
public static class BaseConsoleHologramDesigner
{
    const string EntryPath = "Assets/Prefabs/UI/BaseConsole/EntryData.prefab";
    const string EnemyPath = "Assets/Prefabs/UI/BaseConsole/EnemyData.prefab";
    static readonly Color Ink = new Color32(228,239,241,255);
    static readonly Color Muted = new Color32(155,177,188,255);
    static readonly Color Cyan = new Color32(105,204,218,255);
    static readonly Color Panel = new Color32(25,40,49,205);
    static TMP_FontAsset font;
    static Sprite panel;

    [MenuItem("Tools/Tower Foundry/Apply base console hologram")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<BaseConsoleUI>(FindObjectsInactive.Include);
        if(!ui) throw new System.InvalidOperationException("Open SampleScene first.");
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include).GetComponentInChildren<TMP_Text>(true).font;
        panel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject,"Design base console hologram");
        ConfigureCloseButton(ui);
        var so = new SerializedObject(ui);
        var bindings = new[]{"layout","closeButton","startButton","startButtonText","currentRound"}.ToDictionary(n=>n,n=>so.FindProperty(n).objectReferenceValue);
        EditPrefab(EnemyPath,StyleEnemy);
        EditPrefab(EntryPath,go=>StyleEntry(go.GetComponent<EntryDataUI>()));
        var backdrop = ((GameObject)bindings["layout"]).GetComponent<RectTransform>();
        Paint(backdrop.GetComponent<Image>(),new Color(.015f,.024f,.032f,.56f),false);
        var surface = (RectTransform)backdrop.Find("Background");
        Place(surface,0,0,1440,960);
        Paint(surface.GetComponent<Image>(),new Color(10/255f,20/255f,27/255f,.88f));
        // Consume blank-panel clicks while retaining the existing exterior-close button.
        var blocker = surface.GetComponent<Button>() ?? surface.gameObject.AddComponent<Button>();
        blocker.transition = Selectable.Transition.None; blocker.targetGraphic=surface.GetComponent<Image>();
        var nav=blocker.navigation;nav.mode=Navigation.Mode.None;blocker.navigation=nav;
        var fit=surface.GetComponent<WorkbenchTerminalFit>() ?? surface.gameObject.AddComponent<WorkbenchTerminalFit>();
        var fs=new SerializedObject(fit);fs.FindProperty("referenceSize").vector2Value=new Vector2(1440,960);fs.FindProperty("margin").floatValue=32;fs.ApplyModifiedPropertiesWithoutUndo();
        var shell = surface;
        surface = surface.Find("WaveContent") as RectTransform ?? surface;
        var grid=Box(surface,"TacticalGrid",new Color(.3f,.65f,.7f,.028f));Stretch(grid,20,20,20,20);
        grid.GetComponent<Image>().sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalGrid.png");grid.GetComponent<Image>().type=Image.Type.Tiled;grid.SetAsFirstSibling();
        var radar=surface.Find("TacticalRadar") as RectTransform;
        if(!radar){radar=new GameObject("TacticalRadar",typeof(RectTransform),typeof(HordeRadarGraphic)).GetComponent<RectTransform>();radar.SetParent(surface,false);Undo.RegisterCreatedObjectUndo(radar.gameObject,"Create radar");}
        Place(radar,0,-5,1100,600);radar.GetComponent<HordeRadarGraphic>().color=Cyan;radar.GetComponent<HordeRadarGraphic>().raycastTarget=false;radar.SetSiblingIndex(1);
        var baseImage=(RectTransform)surface.Find("BaseImage");Place(baseImage,0,-5,68,68);Paint(baseImage.GetComponent<Image>(),new Color(.16f,.38f,.43f,.18f));baseImage.GetComponent<Image>().raycastTarget=false;
        Label(baseImage,"CoreLabel","BASE",18,Ink,0,0,68,28);
        Label(surface,"CoreCaption","DEFENSE CORE",12,Muted,0,-83,200,22);
        Label(surface,"SystemKicker","TOWER FOUNDRY   /   TACTICAL PROJECTION",14,Muted,-430,431,500,24,TextAlignmentOptions.Left);
        var title=surface.Find("CurrentHorde").GetComponent<TextMeshProUGUI>();StyleText(title,26,Ink);title.text="WAVE CONTROL  //";Place(title.rectTransform,-127,383,290,44);
        var round=(TextMeshProUGUI)bindings["currentRound"];StyleText(round,32,Cyan);Place(round.rectTransform,73,383,100,44);round.text="—";
        Label(surface,"NextWaveCaption","NEXT HORDE  /  DIRECTIONAL MANIFEST",13,Muted,0,343,540,24);
        Line(surface,"HeaderRule",0,318,1320,1,.26f);
        Label(surface,"ProjectionStatus","LOCAL UPLINK  /  BASE CONSOLE",13,Cyan,357,431,490,24,TextAlignmentOptions.Right);
        foreach(var entry in ui.GetComponentsInChildren<EntryDataUI>(true))
        {
            StyleEntry(entry);
            Vector2 p=entry.GetSpawnDirection()==SpawnDirection.North?new Vector2(0,214):entry.GetSpawnDirection()==SpawnDirection.South?new Vector2(0,-224):entry.GetSpawnDirection()==SpawnDirection.West?new Vector2(-508,-5):new Vector2(508,-5);
            Place((RectTransform)entry.transform,p.x,p.y,340,178);
            entry.GetComponentInChildren<TextMeshProUGUI>(true).text=entry.GetSpawnDirection().ToString().ToUpperInvariant()+" ENTRY";
        }
        var button=(Button)bindings["startButton"];
        Place((RectTransform)button.transform,0,-382,420,64);
        foreach(var animator in button.GetComponentsInChildren<Animator>(true))animator.enabled=false;
        var oldTransition=button.GetComponent<RainbowArt.CleanFlatUI.ButtonTransition>();if(oldTransition)oldTransition.enabled=false;
        foreach(var img in button.GetComponentsInChildren<Image>(true)) { img.enabled=false;img.raycastTarget=false; }
        foreach(var mask in button.GetComponentsInChildren<Mask>(true))mask.enabled=false;
        var target=button.GetComponent<Image>() ?? button.gameObject.AddComponent<Image>();target.enabled=true;Paint(target,Color.white);target.raycastTarget=true;button.targetGraphic=target;
        var colors=button.colors;colors.normalColor=new Color(.07f,.19f,.24f,.96f);colors.highlightedColor=new Color(.14f,.37f,.43f,1);colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.035f,.10f,.13f,1);colors.disabledColor=new Color(.08f,.105f,.12f,.55f);colors.colorMultiplier=1;colors.fadeDuration=.10f;button.colors=colors;button.transition=Selectable.Transition.ColorTint;
        var buttonText=(TextMeshProUGUI)bindings["startButtonText"];StyleText(buttonText,22,Ink);Stretch(buttonText.rectTransform,18,0,18,0);buttonText.text="INITIATE HORDE";
        Line(button.transform,"ActionTop",0,31,398,1,.9f);Line(button.transform,"ActionBottom",0,-31,398,1,.55f);
        Line(button.transform,"ActionLeft",-209,0,2,42,.8f);Line(button.transform,"ActionRight",209,0,2,42,.8f);
        Label(surface,"ActionHint","REVIEW ENTRY MANIFESTS BEFORE INITIATING",12,Muted,0,-438,650,24);
        Label(surface,"DismissHint","CLICK OUTSIDE TO CLOSE",12,Muted,-497,-438,340,24,TextAlignmentOptions.Left);
        Label(surface,"MapLegend","N / E / S / W   •   APPROACH VECTORS",12,Muted,470,-438,415,24,TextAlignmentOptions.Right);
        for(int i=0;i<4;i++)
        {
            float x=i%2==0?-701:701,y=i/2==0?-461:461;
            Line(surface,"CornerH"+i,x+(x<0?25:-25),y,50,2,.75f);
            Line(surface,"CornerV"+i,x,y+(y<0?19:-19),2,38,.75f);
        }
        surface = shell;
        if(!surface.GetComponent<CanvasGroup>())surface.gameObject.AddComponent<CanvasGroup>();
        if(!surface.GetComponent<HologramReveal>())surface.gameObject.AddComponent<HologramReveal>();
        so.Update();foreach(var b in bindings)if(so.FindProperty(b.Key).objectReferenceValue!=b.Value)throw new System.Exception("Binding changed: "+b.Key);
        foreach(var c in ui.GetComponentsInChildren<Component>(true)) { EditorUtility.SetDirty(c);if(PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c); }
        Canvas.ForceUpdateCanvases();EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);EditorSceneManager.SaveScene(ui.gameObject.scene);AssetDatabase.SaveAssets();
        Debug.Log("Console hologram applied. Existing console bindings, directions, enemy references and button events preserved.");
    }
    public static void ConfigureCloseButton(BaseConsoleUI ui)
    {
        var so = new SerializedObject(ui);
        var backdrop = ((GameObject)so.FindProperty("layout").objectReferenceValue).transform;
        var shell = backdrop.Find("Background");
        font = ((TMP_Text)so.FindProperty("currentRound").objectReferenceValue).font;
        panel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        var close = Box(shell, "CloseButton", new Color32(39,49,58,255));
        close.anchorMin = close.anchorMax = close.pivot = Vector2.one;
        close.anchoredPosition = new Vector2(-32,-24);
        close.sizeDelta = new Vector2(56,68);
        close.localScale = Vector3.one;
        close.gameObject.SetActive(true);
        close.SetAsLastSibling();
        var image = close.GetComponent<Image>();
        Paint(image, Color.white);
        image.raycastTarget = true;
        var button = close.GetComponent<Button>() ?? Undo.AddComponent<Button>(close.gameObject);
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = new Color32(39,49,58,255);
        colors.highlightedColor = new Color32(65,88,99,255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(10,20,27,255);
        colors.fadeDuration = .1f;
        button.colors = colors;
        var label = Label(close, "CloseLabel", "X", 24, Ink, 0, 0, 56, 68);
        Stretch(label.rectTransform, 0, 0, 0, 0);
        var status = shell.Find("WaveContent/ProjectionStatus") as RectTransform;
        if (status != null) Place(status,357,431,490,24);
        so.FindProperty("closeButton").objectReferenceValue = button;
        so.FindProperty("backdropCloseButton").objectReferenceValue = backdrop.GetComponent<Button>();
        so.ApplyModifiedProperties();
    }
    static void EditPrefab(string path,System.Action<GameObject> edit)
    {
        var go=PrefabUtility.LoadPrefabContents(path);
        try{edit(go);PrefabUtility.SaveAsPrefabAsset(go,path);}finally{PrefabUtility.UnloadPrefabContents(go);}
    }
    static void StyleEnemy(GameObject go)
    {
        foreach(var l in go.GetComponentsInChildren<LayoutGroup>(true))l.enabled=false;
        var so=new SerializedObject(go.GetComponent<EnemyData>());
        var icon=(Image)so.FindProperty("icon").objectReferenceValue;
        var amount=(TextMeshProUGUI)so.FindProperty("amount").objectReferenceValue;
        Place((RectTransform)go.transform,0,0,288,34);
        var le=go.GetComponent<LayoutElement>()??go.AddComponent<LayoutElement>();le.minHeight=34;le.preferredHeight=34;le.flexibleWidth=1;
        Place(icon.rectTransform,-119,0,30,30);icon.color=Color.white;icon.preserveAspect=true;icon.raycastTarget=false;
        StyleText(amount,23,Ink);Place(amount.rectTransform,24,0,225,34);amount.alignment=TextAlignmentOptions.Right;
    }
    static void StyleEntry(EntryDataUI entry)
    {
        var root=(RectTransform)entry.transform;
        foreach(var l in root.GetComponents<LayoutGroup>())l.enabled=false;
        var image=root.GetComponent<Image>()??root.gameObject.AddComponent<Image>();Paint(image,Panel);image.raycastTarget=false;
        var header=root.GetComponentInChildren<TextMeshProUGUI>(true);StyleText(header,17,Cyan);Place(header.rectTransform,0,64,300,28);header.alignment=TextAlignmentOptions.Left;
        Line(root,"ManifestRule",0,42,300,1,.3f);
        Line(root,"EntryAccent",-169,56,2,40,.85f);
        var so=new SerializedObject(entry);var content=(RectTransform)(Transform)so.FindProperty("enemiesLayout").objectReferenceValue;
        // Decorations live outside this transform: EntryDataUI clears all its children.
        var viewport=root.Find("ManifestViewport") as RectTransform;
        if(!viewport){viewport=new GameObject("ManifestViewport",typeof(RectTransform),typeof(Image),typeof(RectMask2D)).GetComponent<RectTransform>();viewport.SetParent(root,false);content.SetParent(viewport,false);}
        Place(viewport,0,-17,302,106);var vi=viewport.GetComponent<Image>();vi.color=Color.clear;vi.raycastTarget=true;
        var horizontal=content.GetComponent<HorizontalLayoutGroup>();if(horizontal)Object.DestroyImmediate(horizontal);
        var vertical=content.GetComponent<VerticalLayoutGroup>()??content.gameObject.AddComponent<VerticalLayoutGroup>();vertical.enabled=true;vertical.spacing=2;vertical.padding=new RectOffset(4,8,0,0);vertical.childAlignment=TextAnchor.UpperLeft;vertical.childControlWidth=true;vertical.childControlHeight=true;vertical.childForceExpandWidth=true;vertical.childForceExpandHeight=false;
        content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);content.anchoredPosition=Vector2.zero;content.sizeDelta=Vector2.zero;content.localScale=Vector3.one;
        var fitter=content.GetComponent<ContentSizeFitter>()??content.gameObject.AddComponent<ContentSizeFitter>();fitter.horizontalFit=ContentSizeFitter.FitMode.Unconstrained;fitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        var scroll=viewport.GetComponent<ScrollRect>()??viewport.gameObject.AddComponent<ScrollRect>();scroll.content=content;scroll.viewport=viewport;scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.inertia=false;scroll.scrollSensitivity=24;
        Label(root,"ScrollHint","MANIFEST  /  SCROLL TO INSPECT",10,Muted,0,-79,300,16,TextAlignmentOptions.Left);
    }
    static void StyleText(TextMeshProUGUI t,int size,Color c){t.font=font;t.fontSize=size;t.enableAutoSizing=false;t.color=c;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.fontStyle=FontStyles.Normal;t.margin=Vector4.zero;}
    static RectTransform Box(Transform p,string n,Color c){var r=p.Find(n) as RectTransform;if(!r){r=new GameObject(n,typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();r.SetParent(p,false);Undo.RegisterCreatedObjectUndo(r.gameObject,"Create hologram art");}Paint(r.GetComponent<Image>(),c,false);r.GetComponent<Image>().raycastTarget=false;return r;}
    static void Line(Transform p,string n,float x,float y,float w,float h,float a){var c=Cyan;c.a=a;Place(Box(p,n,c),x,y,w,h);}
    static TextMeshProUGUI Label(Transform p,string n,string text,int size,Color c,float x,float y,float w,float h,TextAlignmentOptions align=TextAlignmentOptions.Center){var t=p.Find(n)?.GetComponent<TextMeshProUGUI>();if(!t){t=new GameObject(n,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();t.transform.SetParent(p,false);Undo.RegisterCreatedObjectUndo(t.gameObject,"Create hologram label");}StyleText(t,size,c);t.text=text;t.alignment=align;Place(t.rectTransform,x,y,w,h);return t;}
    static void Paint(Image i,Color c,bool sliced=true){i.color=c;i.sprite=sliced?panel:null;i.type=sliced?Image.Type.Sliced:Image.Type.Simple;}
    static void Place(RectTransform r,float x,float y,float w,float h){r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;}
    static void Stretch(RectTransform r,float l,float t,float right,float b){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,.5f);r.offsetMin=new Vector2(l,b);r.offsetMax=new Vector2(-right,-t);r.localScale=Vector3.one;}
}
