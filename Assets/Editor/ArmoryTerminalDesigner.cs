using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Editor authoring for the existing Armory scene and card prefabs.</summary>
public static class ArmoryTerminalDesigner
{
    const string MarketPrefab = "Assets/Prefabs/UI/Armory/WeaponCard.prefab";
    const string AmmoPrefab = "Assets/Prefabs/UI/Armory/EquippedWeaponCard.prefab";
    static readonly Color Shell = new Color32(39, 49, 58, 255);
    static readonly Color Screen = new Color32(10, 20, 27, 248);
    static readonly Color Panel = new Color32(25, 40, 49, 255);
    static readonly Color Edge = new Color32(65, 88, 99, 255);
    static readonly Color Ink = new Color32(228, 239, 241, 255);
    static readonly Color Muted = new Color32(155, 177, 188, 255);
    static readonly Color Mint = new Color32(97, 224, 194, 255);
    static Sprite panel;
    static TMP_FontAsset font;

    [MenuItem("Tools/Tower Foundry/Apply armory terminal design")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var ui = Object.FindAnyObjectByType<ArmoryUI>(FindObjectsInactive.Include);
        if (ui == null) throw new InvalidOperationException("Open SampleScene first.");
        panel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalPanel.png");
        font = Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include).GetComponentsInChildren<TextMeshProUGUI>(true).First().font;
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject, "Design armory terminal");
        StylePrefab(MarketPrefab, p => StyleMarket(p.GetComponent<HandWeaponCard>()));
        StylePrefab(AmmoPrefab, p => StyleAmmo(p.GetComponent<EquippedWeaponCard>()));

        var so = new SerializedObject(ui);
        var root = Get<GameObject>(so, "layout").transform;
        Stretch((RectTransform)ui.transform, 0, 0, 0, 0);
        Stretch((RectTransform)root, 0, 0, 0, 0);
        var backdrop = Get<Button>(so, "backdropCloseButton");
        Stretch((RectTransform)backdrop.transform, 0, 0, 0, 0);
        Paint(backdrop.GetComponent<Image>(), new Color(.015f, .024f, .032f, .90f));
        backdrop.GetComponent<Image>().raycastTarget = true;
        var blocker = (RectTransform)root.Find("RaycastBlocker");
        Stretch(blocker, 0, 0, 0, 0);
        var monitor = (RectTransform)blocker.Find("Armory");
        Place(monitor, .5f, .5f, 0, 0, 1680, 900, new Vector2(.5f,.5f));
        Paint(monitor.GetComponent<Image>(), Shell); monitor.GetComponent<Image>().raycastTarget = true;
        Ensure<WorkbenchTerminalFit>(monitor.gameObject);
        foreach (string old in new[] { "Title", "Title (1)" })
            if (monitor.Find(old) != null) monitor.Find(old).gameObject.SetActive(false);
        var screen = Box(monitor, "ScreenSurface", Screen); Stretch(screen, 28, 62, 28, 48);
        var grid = Box(screen, "ScreenGrid", new Color(.3f,.65f,.7f,.035f)); Stretch(grid,0,0,0,0);
        grid.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalGrid.png");
        grid.GetComponent<Image>().type = Image.Type.Tiled;
        Label(monitor,"HardwareName","TOWER FOUNDRY   /   INDUSTRIAL SYSTEMS",16,Muted,32,13,900,28);
        Label(monitor,"HardwareSerial","AR-02   /   ORDNANCE TERMINAL",14,Muted,1120,13,520,28,TextAlignmentOptions.Right);
        Label(monitor,"HardwareFooter","BASE LOGISTICS     //     AUTHORIZED PERSONNEL",14,Muted,32,862,1100,22);
        Label(monitor,"PowerLabel","ONLINE",14,Mint,1530,862,110,22);
        Place(Box(monitor,"PowerIndicator",Mint),0,1,1510,-869,9,9);
        for(int i=0;i<4;i++) Place(Box(monitor,"Fastener"+i,Edge),i%2,i/2,i%2==0?9:-9,i/2==0?9:-9,7,7,new Vector2(.5f,.5f));

        var header=Box(screen,"SystemHeader",Panel); Stretch(header,0,0,0,690);
        Label(header,"SystemLabel","ARMORY / WEAPONS & RESUPPLY",14,Mint,24,12,900,22);
        Label(header,"SystemTitle","Prepare your loadout",32,Ink,24,37,900,42);
        var credit=Box(header,"CreditContainer",Screen); Place(credit,1,1,-88,-12,300,68,new Vector2(1,1));
        Label(credit,"CreditLabel","AVAILABLE FUNDS",12,Muted,16,8,264,18);
        Set(so,"currentBalance",Label(credit,"Balance","0",28,Mint,16,26,264,34));
        var close=Box(header,"CloseButton",Shell); Place(close,1,1,-16,-12,56,68,new Vector2(1,1));
        var closeButton=Ensure<Button>(close.gameObject); StyleButton(closeButton); Set(so,"closeButton",closeButton);
        Label(close,"Label","X",24,Ink,0,0,56,68,TextAlignmentOptions.Center);

        var areas=Box(screen,"SupplyAreas",Color.clear); Stretch(areas,20,110,20,50);
        var row=Ensure<HorizontalLayoutGroup>(areas.gameObject); row.spacing=18; row.childControlWidth=true; row.childControlHeight=true; row.childForceExpandWidth=false; row.childForceExpandHeight=true;
        var market=Box(areas,"WeaponMarket",Screen); var marketSize=Ensure<LayoutElement>(market.gameObject); marketSize.preferredWidth=928; marketSize.flexibleWidth=1;
        var ammo=Box(areas,"EquippedWeapons",Screen); var ammoSize=Ensure<LayoutElement>(ammo.gameObject); ammoSize.preferredWidth=638; ammoSize.flexibleWidth=0;
        Label(market,"Eyebrow","01 / WEAPON MARKET",14,Mint,16,8,850,22);
        Label(market,"Title","Available arsenal",25,Ink,16,32,850,36);
        Label(market,"Description","Purchase a weapon to equip it immediately.",16,Muted,16,71,850,24);
        Label(ammo,"Eyebrow","02 / EQUIPPED WEAPONS",14,Mint,16,8,590,22);
        Label(ammo,"Title","Ammunition supply",25,Ink,16,32,590,36);
        Set(so,"equippedCount",Label(ammo,"ConnectedCount","00 WEAPONS CONNECTED",14,Muted,16,71,590,24));
        var marketContent=Scroll(market,"MarketScroll",null);
        var marketGrid=Ensure<GridLayoutGroup>(marketContent.gameObject); marketGrid.cellSize=new Vector2(436,234); marketGrid.spacing=new Vector2(12,12); marketGrid.constraint=GridLayoutGroup.Constraint.FixedColumnCount; marketGrid.constraintCount=2; marketGrid.padding=new RectOffset(0,0,0,10);
        var cards=so.FindProperty("weaponCards");
        for(int i=0;i<cards.arraySize;i++)
        {
            var card=(HandWeaponCard)cards.GetArrayElementAtIndex(i).objectReferenceValue;
            card.transform.SetParent(marketContent,false); StyleMarket(card);
            foreach(var c in card.GetComponentsInChildren<Component>(true)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }
        var ammoContent=Scroll(ammo,"AmmoScroll",(RectTransform)Get<Transform>(so,"equippedWeaponsParent"));
        var oldLayout=ammoContent.GetComponent<HorizontalLayoutGroup>(); if(oldLayout!=null) Object.DestroyImmediate(oldLayout);
        var ammoList=Ensure<VerticalLayoutGroup>(ammoContent.gameObject); ammoList.spacing=12; ammoList.childControlWidth=true;ammoList.childControlHeight=true;ammoList.childForceExpandWidth=true;ammoList.childForceExpandHeight=false;ammoList.padding=new RectOffset(0,0,0,10);
        var empty=Box(ammo,"EmptyState",Panel); Stretch(empty,16,120,32,240);
        Label(empty,"Title","NO WEAPONS EQUIPPED",20,Ink,24,24,520,34);
        Label(empty,"Hint","Acquire a weapon from the arsenal.\nIts ammunition will appear here.",18,Muted,24,70,520,80);
        Set(so,"emptyEquippedState",empty.gameObject); empty.gameObject.SetActive(true);
        var footer=Box(screen,"SystemFooter",Panel); Stretch(footer,0,756,0,0);
        Label(footer,"Hint","WEAPONS EQUIP ON PURCHASE   /   MAGAZINES ADD TO THE SELECTED WEAPON'S RESERVE",13,Muted,20,0,1450,34);
        so.ApplyModifiedPropertiesWithoutUndo();
        Canvas.ForceUpdateCanvases();
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
        EditorSceneManager.SaveScene(ui.gameObject.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Armory terminal applied; original scene, commerce and prefab bindings retained.");
    }

    static void StyleMarket(HandWeaponCard card)
    {
        var so=new SerializedObject(card); var root=(RectTransform)card.transform;root.sizeDelta=new Vector2(440,234);root.localScale=Vector3.one;
        var button=Get<Button>(so,"weaponButton");var bg=(RectTransform)button.transform; Stretch(bg,0,0,0,0);Paint(button.GetComponent<Image>(),Panel);StyleButton(button);
        var icon=Get<Image>(so,"weaponIcon"); Place(icon.rectTransform,0,1,26,-53,124,100); icon.preserveAspect=true;icon.raycastTarget=false;icon.color=Color.white;
        var well=Box(bg,"IconWell",new Color32(125,154,163,255));Place(well,0,1,16,-43,144,120);well.SetAsFirstSibling();
        StyleText(Get<TextMeshProUGUI>(so,"weaponName"),23,Ink,176,43,248,58);
        var price=Get<TextMeshProUGUI>(so,"weaponPrice"); StyleText(price,28,Ink,300,178,122,42);price.alignment=TextAlignmentOptions.Right;
        Set(so,"weaponDetails",Label(bg,"Details","",13,Muted,176,110,248,50));
        Label(bg,"IssueLabel","STANDARD ISSUE / FIELD EQUIPMENT",11,Muted,16,13,408,20);
        Place(Box(bg,"Divider",Edge),0,1,16,-172,408,1);
        Set(so,"purchaseStatus",Label(bg,"PurchaseStatus","BUY & EQUIP  >",15,Mint,16,180,278,40));
        var rail=Box(bg,"StateIndicator",Mint);Place(rail,0,1,0,-12,3,210);Set(so,"stateIndicator",rail.GetComponent<Image>());
        so.ApplyModifiedPropertiesWithoutUndo();card.RefreshAvailability(10000,false);
    }

    static void StyleAmmo(EquippedWeaponCard card)
    {
        var so=new SerializedObject(card);var root=(RectTransform)card.transform;root.sizeDelta=new Vector2(606,184);
        foreach(var layout in card.GetComponentsInChildren<LayoutGroup>(true)) Object.DestroyImmediate(layout);
        var image=Ensure<Image>(root.gameObject);Paint(image,Panel);image.raycastTarget=false;
        // Existing fields keep their objects; flatten only the prefab's presentation hierarchy.
        foreach(string field in new[]{"weaponIcon","weaponSlot","magazineSize","magazinePrice","buyButton"}) Get<Component>(so,field).transform.SetParent(root,false);
        foreach(Transform child in root) if(child.name=="Background") child.gameObject.SetActive(false);
        var size=Ensure<LayoutElement>(root.gameObject);size.preferredHeight=184;size.minHeight=184;
        var icon=Get<Image>(so,"weaponIcon");Place(icon.rectTransform,0,1,20,-46,80,72);icon.preserveAspect=true;icon.raycastTarget=false;icon.color=Color.white;
        var well=Box(root,"IconWell",new Color32(125,154,163,255));Place(well,0,1,12,-38,96,88);well.SetAsFirstSibling();
        StyleText(Get<TextMeshProUGUI>(so,"weaponSlot"),12,Muted,16,10,90,22);
        Set(so,"weaponName",Label(root,"WeaponName","Weapon name",20,Ink,124,10,462,30));
        Label(root,"MagazineLabel","IN MAGAZINE",10,Muted,124,46,180,18);
        Set(so,"currentAmmo",Label(root,"CurrentAmmo","0 <size=60%>/ 30</size>",32,Mint,124,62,210,42));
        Set(so,"reserveAmmo",Label(root,"ReserveAmmo","0 <size=70%>RESERVE</size>",26,Ink,350,62,236,42));
        Set(so,"ammoStatus",Label(root,"AmmoStatus","COMBAT READY",11,Mint,124,108,212,20));
        StyleText(Get<TextMeshProUGUI>(so,"magazineSize"),11,Muted,350,108,236,20);
        var button=Get<Button>(so,"buyButton");Place((RectTransform)button.transform,0,1,12,-136,582,38);Paint(button.GetComponent<Image>(),Screen);StyleButton(button);
        foreach(var text in button.GetComponentsInChildren<TextMeshProUGUI>(true))text.gameObject.SetActive(false);
        Set(so,"purchaseStatus",Label(button.transform,"PurchaseStatus","BUY MAGAZINE  >",13,Mint,12,0,350,38));
        var price=Get<TextMeshProUGUI>(so,"magazinePrice");price.transform.SetParent(button.transform,false);StyleText(price,23,Ink,390,0,180,38);price.alignment=TextAlignmentOptions.Right;
        var rail=Box(root,"StateIndicator",Mint);Place(rail,0,1,0,-12,3,160);Set(so,"stateIndicator",rail.GetComponent<Image>());
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static RectTransform Scroll(Transform parent,string name,RectTransform content)
    {
        var root=Box(parent,name,Color.clear);Stretch(root,16,110,12,8);root.GetComponent<Image>().raycastTarget=true;
        var scroll=Ensure<ScrollRect>(root.gameObject);scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=32;
        var viewport=Box(root,"Viewport",Color.clear);Stretch(viewport,0,0,16,0);Ensure<RectMask2D>(viewport.gameObject);
        if(content==null)content=Box(viewport,"Content",Color.clear);else content.SetParent(viewport,false);
        content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(0,1);content.anchoredPosition=Vector2.zero;content.sizeDelta=Vector2.zero;content.localScale=Vector3.one;
        var fitter=Ensure<ContentSizeFitter>(content.gameObject);fitter.horizontalFit=ContentSizeFitter.FitMode.Unconstrained;fitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        var track=Box(root,"Scrollbar",Panel);Stretch(track,0,0,0,0);track.anchorMin=new Vector2(1,0);track.offsetMin=new Vector2(-6,0);
        var handle=Box(track,"Handle",Edge);Stretch(handle,0,0,0,0);
        var bar=Ensure<Scrollbar>(track.gameObject);bar.handleRect=handle;bar.targetGraphic=handle.GetComponent<Image>();bar.direction=Scrollbar.Direction.BottomToTop;handle.GetComponent<Image>().raycastTarget=true;track.GetComponent<Image>().raycastTarget=true;
        scroll.content=content;scroll.viewport=viewport;scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
        return content;
    }
    static void StylePrefab(string path,Action<GameObject> style){var p=PrefabUtility.LoadPrefabContents(path);try{style(p);PrefabUtility.SaveAsPrefabAsset(p,path);}finally{PrefabUtility.UnloadPrefabContents(p);}}
    static T Get<T>(SerializedObject so,string field) where T:Object => (T)so.FindProperty(field).objectReferenceValue;
    static void Set(SerializedObject so,string field,Object value)=>so.FindProperty(field).objectReferenceValue=value;
    static T Ensure<T>(GameObject go) where T:Component => go.GetComponent<T>()??go.AddComponent<T>();
    static void StyleButton(Button button){button.targetGraphic=button.GetComponent<Image>();button.GetComponent<Image>().raycastTarget=true;button.transition=Selectable.Transition.ColorTint;var c=button.colors;c.normalColor=Color.white;c.highlightedColor=new Color(1.3f,1.3f,1.3f);c.selectedColor=c.highlightedColor;c.pressedColor=new Color(.65f,.9f,.82f);c.disabledColor=new Color(.6f,.65f,.68f);c.colorMultiplier=1;c.fadeDuration=.12f;button.colors=c;}
    static void Paint(Image image,Color color){image.sprite=panel;image.type=Image.Type.Sliced;image.color=color;}
    static RectTransform Box(Transform parent,string name,Color color){var t=parent.Find(name);var r=t!=null?(RectTransform)t:new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();if(t==null)r.SetParent(parent,false);Paint(Ensure<Image>(r.gameObject),color);r.GetComponent<Image>().raycastTarget=false;return r;}
    static TextMeshProUGUI Label(Transform parent,string name,string text,int size,Color color,float x,float y,float w,float h,TextAlignmentOptions align=TextAlignmentOptions.Left){var t=parent.Find(name);var label=t!=null?t.GetComponent<TextMeshProUGUI>():new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();if(t==null)label.transform.SetParent(parent,false);StyleText(label,size,color,x,y,w,h);label.text=text;label.alignment=align;return label;}
    static void StyleText(TextMeshProUGUI t,int size,Color color,float x,float y,float w,float h){t.gameObject.SetActive(true);t.font=font;t.fontSize=size;t.fontStyle=FontStyles.Normal;t.enableAutoSizing=true;t.fontSizeMin=size-2;t.fontSizeMax=size;t.color=color;t.alignment=TextAlignmentOptions.Left;t.raycastTarget=false;t.margin=Vector4.zero;Place(t.rectTransform,0,1,x,-y,w,h);}
    static void Place(RectTransform r,float ax,float ay,float x,float y,float w,float h,Vector2? pivot=null){r.anchorMin=r.anchorMax=new Vector2(ax,ay);r.pivot=pivot??new Vector2(0,1);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;}
    static void Stretch(RectTransform r,float l,float t,float right,float b){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,.5f);r.offsetMin=new Vector2(l,b);r.offsetMax=new Vector2(-right,-t);r.localScale=Vector3.one;}
}
