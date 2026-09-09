using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using RainbowArt.CleanFlatUI;

/// <summary>Rebuildable, editor-only terminal art and layout. Leaves commerce and tab bindings intact.</summary>
public static class WorkbenchTerminalDesigner
{
    const string Art = "Assets/UI/WorkbenchTerminal";
    const string CardPrefab = "Assets/Prefabs/UI/Workbench/ModuleCard.prefab";
    static readonly Color Shell = new Color32(39, 49, 58, 255);
    static readonly Color Screen = new Color32(10, 20, 27, 255);
    static readonly Color Panel = new Color32(25, 40, 49, 255);
    static readonly Color Edge = new Color32(65, 88, 99, 255);
    static readonly Color Ink = new Color32(228, 239, 241, 255);
    static readonly Color Muted = new Color32(155, 177, 188, 255);
    static readonly Color Mint = new Color32(97, 224, 194, 255);
    static readonly Color Amber = new Color32(255, 184, 89, 255);
    static Sprite panelSprite;
    static TMP_FontAsset font;

    [MenuItem("Tools/Tower Foundry/Apply workbench terminal design")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException("Exit Play Mode first.");
        var w = Object.FindFirstObjectByType<WorkBenchUI>(FindObjectsInactive.Include);
        if (w == null) throw new System.InvalidOperationException("Open SampleScene with WorkbenchUI first.");
        Undo.RegisterFullObjectHierarchyUndo(w.gameObject, "Design workbench terminal");
        font = w.GetComponentsInChildren<TextMeshProUGUI>(true).First().font;
        GenerateArt();
        var prefab = PrefabUtility.LoadPrefabContents(CardPrefab);
        try { StyleCard(prefab.GetComponent<ModuleCard>()); PrefabUtility.SaveAsPrefabAsset(prefab, CardPrefab); }
        finally { PrefabUtility.UnloadPrefabContents(prefab); }

        var so = new SerializedObject(w);
        var backdrop = ((GameObject)so.FindProperty("layout").objectReferenceValue).transform;
        backdrop.gameObject.SetActive(true);
        Stretch((RectTransform)backdrop, 0, 0, 0, 0);
        var staleLabel = backdrop.Find("CloseLabel");
        if (staleLabel != null) Undo.DestroyObjectImmediate(staleLabel.gameObject);
        Paint(backdrop.GetComponent<Image>(), new Color(0.015f, 0.024f, 0.032f, 0.90f), false);
        var monitor = Box(backdrop, "TerminalMonitor", Shell);
        monitor.gameObject.SetActive(true);
        Place(monitor, 0.5f, 0.5f, 0, 0, 1680, 900, new Vector2(.5f,.5f));
        if (!monitor.GetComponent<WorkbenchTerminalFit>()) monitor.gameObject.AddComponent<WorkbenchTerminalFit>();
        var bezel = Box(monitor, "ScreenBezel", Color.black);
        Stretch(bezel, 22, 62, 22, 48);
        var screen = Box(bezel, "ScreenSurface", Screen);
        Stretch(screen, 6, 6, 6, 6);
        var grid = Box(screen, "ScreenGrid", new Color(0.3f, .65f, .7f, .035f));
        Stretch(grid, 0, 0, 0, 0);
        grid.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/TerminalGrid.png");
        grid.GetComponent<Image>().type = Image.Type.Tiled;
        Label(monitor, "HardwareName", "TOWER FOUNDRY   /   INDUSTRIAL SYSTEMS", 16, Muted, 32, 13, 820, 28);
        Label(monitor, "HardwareSerial", "WB-04   /   FABRICATION TERMINAL", 14, Muted, 1120, 13, 520, 28, TextAlignmentOptions.Right);
        Label(monitor, "HardwareFooter", "FIELD WORKSTATION     //     LOCAL ACCESS", 14, Muted, 32, 862, 900, 22);
        var led = Box(monitor, "PowerIndicator", Mint); Place(led, 0, 1, 1510, -869, 9, 9, new Vector2(0,1));
        Label(monitor, "PowerLabel", "ONLINE", 14, Mint, 1530, 862, 110, 22);
        for(int i=0;i<4;i++)
        {
            var screw = Box(monitor, "BezelFastener"+i, Edge);
            Place(screw, i%2, i/2, i%2==0?9:-9, i/2==0?9:-9, 7,7,new Vector2(.5f,.5f));
        }
        var header = Box(screen, "SystemHeader", Panel); Stretch(header, 0, 0, 0, 0); Top(header, 0, 92);
        Label(header, "SystemLabel", "WORKBENCH / MODULE FABRICATION", 14, Mint, 24, 12, 950, 22);
        Label(header, "SystemTitle", "Configure your defense", 32, Ink, 24, 37, 940, 42);
        var credit = Box(header, "CreditContainer", Screen); Place(credit,1,1,-88,-12,300,68,new Vector2(1,1));
        Label(credit, "CreditLabel", "AVAILABLE FUNDS", 12, Muted, 16, 8, 260, 18);
        var balance = (TextMeshProUGUI)so.FindProperty("currentBalance").objectReferenceValue;
        balance.transform.SetParent(credit,false); Place(balance.rectTransform,0,1,16,-26,264,34,new Vector2(0,1));
        TextStyle(balance, 28, Mint, TextAlignmentOptions.Left); balance.text = "0";
        // The old closeButton is the full-screen backdrop, not the inactive X control.
        var close = backdrop.Find("CloseButton") != null ? backdrop.Find("CloseButton").GetComponent<Button>() : w.closeButton;
        w.closeButton = close;
        so.Update();
        so.FindProperty("backdropCloseButton").objectReferenceValue = backdrop.GetComponent<Button>();
        so.ApplyModifiedPropertiesWithoutUndo();
        close.transform.SetParent(header,false); close.gameObject.SetActive(true);
        Place((RectTransform)close.transform,1,1,-16,-12,56,68,new Vector2(1,1));
        Paint(close.GetComponent<Image>(),Shell);
        foreach(Transform child in close.transform) child.gameObject.SetActive(false);
        Label(close.transform,"CloseLabel","X",24,Ink,0,0,56,68,TextAlignmentOptions.Center);
        ButtonStyle(close);
        var tabView = w.GetComponentInChildren<TabView>(true);
        tabView.gameObject.SetActive(true);
        tabView.transform.SetParent(screen,false);
        tabView.gameObject.name = "ModuleBrowser";
        Stretch((RectTransform)tabView.transform, 20, 108, 20, 46);
        Paint(tabView.GetComponent<Image>(),Color.clear,false);
        var mainTabs = tabView.transform.Find("TabGroup"); Top((RectTransform)mainTabs,0,64);
        Paint(mainTabs.GetComponent<Image>(),Screen,false);
        StyleTabs(mainTabs,24);
        var viewGroup=(RectTransform)tabView.transform.Find("ViewGroup"); Stretch(viewGroup,0,82,0,0);
        foreach(Transform view in viewGroup)
        {
            Stretch((RectTransform)view,0,0,0,0);
            Paint(view.GetComponent<Image>(),Color.clear,false);
        }
        var sub=w.GetComponentInChildren<TabViewSimple>(true);
        Stretch((RectTransform)sub.transform,0,0,0,0);
        Top((RectTransform)sub.transform.Find("TabGroup"),0,48);
        StyleTabs(sub.transform.Find("TabGroup"),19);
        Stretch((RectTransform)sub.transform.Find("ViewGroup"),0,64,0,0);
        foreach(Transform v in sub.transform.Find("ViewGroup")) Stretch((RectTransform)v,0,0,0,0);
        foreach(var card in w.moduleCards) StyleCard(card);
        // Preserve the automatic tree when reapplying terminal art.
        WorkbenchTechTreeDesigner.Configure(w);
        var footer=Box(screen,"SystemFooter",Panel); Bottom(footer,0,34);
        Label(footer,"WorkflowHint","LEFT TO RIGHT / TECHNOLOGY TIERS     //     DRAG TO EXPLORE / USE SCROLLBARS",13,Muted,20,0,1120,34);
        Label(footer,"SessionStatus","TECH TREE CONNECTED",13,Mint,1200,0,370,34,TextAlignmentOptions.Right);
        // A coherent authoring preview without modifying progress or the player's money.
        var tree=new TechTreeProgress();
        foreach(var c in w.moduleCards) if(c.moduleTechTreeDefinition.DefaultUnlocked) tree.UnlockItem(c.moduleTechTreeDefinition);
        foreach(var c in w.moduleCards)
        {
            switch(tree.GetState(c.moduleTechTreeDefinition))
            { case TechTreeItemState.Unlocked: c.SetUnlockedCard(); break; case TechTreeItemState.Available:c.SetAvailableCard();break;default:c.SetLockedCard();break; }
            c.SetBalance(0);
            foreach(var component in c.GetComponentsInChildren<Component>(true)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
        tabView.InitTabViews(); sub.InitTabViewSimples();
        Canvas.ForceUpdateCanvases();
        EditorSceneManager.MarkSceneDirty(w.gameObject.scene);
        EditorSceneManager.SaveScene(w.gameObject.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Workbench terminal applied: 20 cards, original tabs and commerce references preserved.");
    }

    static void StyleCard(ModuleCard card)
    {
        var root=(RectTransform)card.transform;
        foreach(var layout in card.GetComponentsInChildren<LayoutGroup>(true)) layout.enabled=false;
        Paint(card.GetComponent<Image>(),Panel);
        ButtonStyle(card.GetComponent<Button>());
        var so=new SerializedObject(card);
        var icon=(Image)so.FindProperty("moduleIcon").objectReferenceValue;
        var name=(TextMeshProUGUI)so.FindProperty("moduleName").objectReferenceValue;
        var header=(RectTransform)root.Find("ModuleHeader"); Stretch(header,16,16,16,66);Paint(header.GetComponent<Image>(),Color.clear,false);
        var iconWell=Box(header,"IconWell",new Color(.55f,.68f,.71f));
        Place(iconWell,0,1,4,-12,104,104,new Vector2(0,1));iconWell.SetAsFirstSibling();
        Place(icon.rectTransform,0,1,16,-24,80,80,new Vector2(0,1));icon.preserveAspect=true;icon.color=Color.white;icon.raycastTarget=false;
        Place(name.rectTransform,0,1,132,-9,568,52,new Vector2(0,1));TextStyle(name,26,Ink,TextAlignmentOptions.Left);
        name.enableAutoSizing=true;name.fontSizeMin=20;name.fontSizeMax=26;
        if(card.moduleTechTreeDefinition!=null){name.text=card.moduleTechTreeDefinition.Module.moduleName;icon.sprite=card.moduleTechTreeDefinition.Module.moduleIcon;}
        var state=Label(root,"TerminalState","AVAILABLE / Research required",16,Amber,148,88,578,54);
        var indicator=Box(root,"StateIndicator",Amber);Stretch(indicator,0,14,0,14);indicator.anchorMax=new Vector2(0,1);indicator.sizeDelta=new Vector2(4,indicator.sizeDelta.y);
        so.FindProperty("statusLabel").objectReferenceValue=state;so.FindProperty("stateIndicator").objectReferenceValue=indicator.GetComponent<Image>();so.ApplyModifiedPropertiesWithoutUndo();
        StyleAction((GameObject)so.FindProperty("produceSection").objectReferenceValue, "FABRICATE MODULE", Mint, "moduleBuyPrice",so);
        StyleAction((GameObject)so.FindProperty("researchSection").objectReferenceValue, "UNLOCK BLUEPRINT", Amber,"moduleUnlockPrice",so);
        var locked=(GameObject)so.FindProperty("lockedSection").objectReferenceValue;
        Bottom((RectTransform)locked.transform,14,44,16);Paint(locked.GetComponent<Image>(),Screen);
        var lockedText=locked.GetComponentInChildren<TextMeshProUGUI>(true);Stretch(lockedText.rectTransform,16,0,16,0);TextStyle(lockedText,16,Muted,TextAlignmentOptions.Left);lockedText.text="LOCKED  /  COMPLETE PREREQUISITES";
    }

    static void StyleAction(GameObject section,string label,Color color,string priceField,SerializedObject so)
    {
        Bottom((RectTransform)section.transform,14,44,16);Paint(section.GetComponent<Image>(),Screen);
        var data=(RectTransform)section.transform.Find("Data");Stretch(data,16,0,190,0);
        foreach(var img in data.GetComponentsInChildren<Image>(true))img.gameObject.SetActive(false);
        var text=data.GetComponentInChildren<TextMeshProUGUI>(true);Stretch(text.rectTransform,0,0,0,0);TextStyle(text,16,color,TextAlignmentOptions.Left);text.text=label;
        var price=(TextMeshProUGUI)so.FindProperty(priceField).objectReferenceValue;
        Place(price.rectTransform,1,.5f,-16,0,180,40,new Vector2(1,.5f));TextStyle(price,23,Ink,TextAlignmentOptions.Right);
        var card=(ModuleCard)so.targetObject;
        if(card.moduleTechTreeDefinition!=null) price.text=(priceField=="moduleBuyPrice"?card.moduleTechTreeDefinition.Module.price:card.moduleTechTreeDefinition.UnlockCost).ToString();
    }

    static void StyleTabs(Transform group,int size)
    {
        var layout=group.GetComponent<HorizontalLayoutGroup>(); layout.spacing=10;layout.padding=new RectOffset();layout.childControlWidth=true;layout.childControlHeight=true;layout.childForceExpandWidth=true;layout.childForceExpandHeight=true;
        foreach(Transform tab in group)
        {
            foreach(var img in tab.GetComponentsInChildren<Image>(true))
            {
                if(img.name=="Background")Paint(img,Panel);
                else if(img.name=="Checkmark") {Paint(img,Mint);Bottom(img.rectTransform,0,3,0);}
                else img.gameObject.SetActive(false);
            }
            foreach(var text in tab.GetComponentsInChildren<TextMeshProUGUI>(true)) {TextStyle(text,size,Ink,TextAlignmentOptions.Center);text.enableAutoSizing=true;text.fontSizeMin=size-2;text.fontSizeMax=size;text.text=(tab.GetSiblingIndex()+1).ToString("00")+" / "+System.Text.RegularExpressions.Regex.Replace(text.text,@"^\d\d / ","");}
            foreach(var row in tab.GetComponentsInChildren<HorizontalLayoutGroup>(true)){row.spacing=10;row.padding=new RectOffset(16,16,8,8);row.childAlignment=TextAnchor.MiddleCenter;row.childForceExpandWidth=false;row.childForceExpandHeight=false;}
        }
    }

    static void ButtonStyle(Button b)
    {
        var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1.22f,1.22f,1.22f);colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.7f,.9f,.85f);colors.disabledColor=new Color(.66f,.70f,.73f);colors.fadeDuration=.12f;b.colors=colors;b.transition=Selectable.Transition.ColorTint;
    }
    static RectTransform Box(Transform parent,string name,Color color)
    {
        var found=parent.Find(name);var rt=found!=null?(RectTransform)found:new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();
        if(found==null){Undo.RegisterCreatedObjectUndo(rt.gameObject,"Create terminal panel");rt.SetParent(parent,false);}
        Paint(rt.GetComponent<Image>(),color);rt.GetComponent<Image>().raycastTarget=false;return rt;
    }
    static TextMeshProUGUI Label(Transform parent,string name,string text,int size,Color color,float x,float y,float width,float height,TextAlignmentOptions align=TextAlignmentOptions.Left)
    {
        var existing=parent.Find(name);var t=existing!=null?existing.GetComponent<TextMeshProUGUI>():new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        if(existing==null){Undo.RegisterCreatedObjectUndo(t.gameObject,"Create terminal label");t.transform.SetParent(parent,false);}t.gameObject.SetActive(true);t.font=font;t.text=text;TextStyle(t,size,color,align);Place(t.rectTransform,0,1,x,-y,width,height,new Vector2(0,1));return t;
    }
    static void TextStyle(TextMeshProUGUI t,int size,Color color,TextAlignmentOptions align){t.fontSize=size;t.enableAutoSizing=false;t.color=color;t.alignment=align;t.raycastTarget=false;t.fontStyle=FontStyles.Normal;t.margin=Vector4.zero;}
    static void Paint(Image image,Color color,bool sliced=true){if(image==null)return;image.color=color;image.sprite=sliced?panelSprite:null;image.type=sliced?Image.Type.Sliced:Image.Type.Simple;}
    static void Place(RectTransform r,float ax,float ay,float x,float y,float w,float h,Vector2 pivot){r.anchorMin=r.anchorMax=new Vector2(ax,ay);r.pivot=pivot;r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;}
    static void Stretch(RectTransform r,float left,float top,float right,float bottom){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,.5f);r.offsetMin=new Vector2(left,bottom);r.offsetMax=new Vector2(-right,-top);r.localScale=Vector3.one;}
    static void Top(RectTransform r,float top,float height){r.anchorMin=new Vector2(0,1);r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,1);r.offsetMin=new Vector2(0,-top-height);r.offsetMax=new Vector2(0,-top);}
    static void Bottom(RectTransform r,float bottom,float height,float inset=0){r.anchorMin=Vector2.zero;r.anchorMax=new Vector2(1,0);r.pivot=new Vector2(.5f,0);r.offsetMin=new Vector2(inset,bottom);r.offsetMax=new Vector2(-inset,bottom+height);}
    static void GenerateArt()
    {
        Directory.CreateDirectory(Art);
        foreach(var name in new[]{"TerminalPanel","TerminalGrid"})
        {
            var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                Color c;
                if(name=="TerminalGrid")c=x==0||y==0?Color.white:Color.clear;
                else {int corner=Mathf.Min(x,63-x)+Mathf.Min(y,63-y);bool outside=corner<7;bool border=x<2||y<2||x>61||y>61||corner<10;c=outside?Color.clear:border?new Color(.65f,.73f,.77f):Color.white;}
                tex.SetPixel(x,y,c);
            }
            tex.Apply();string path=Art+"/"+name+".png";File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spriteBorder=name=="TerminalPanel"?new Vector4(12,12,12,12):Vector4.zero;importer.spritePixelsPerUnit=100;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        }
        panelSprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"/TerminalPanel.png");
    }
}
