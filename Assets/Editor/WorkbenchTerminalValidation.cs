using System;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using RainbowArt.CleanFlatUI;

public static class WorkbenchTerminalValidation
{
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static void Set(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
    static T Get<T>(object target,string field)=>(T)target.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(target);
    static void Call(object target,string method,params object[] args)=>target.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(target,args);

    [MenuItem("Tools/Tower Foundry/Validate workbench terminal")]
    public static void Run() => RunValidation(true);

    public static void RunBehavior() => RunValidation(false);

    private static void RunValidation(bool capture)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode first.");
        var source=UnityEngine.Object.FindAnyObjectByType<WorkBenchUI>(FindObjectsInactive.Include);
        Check(source!=null,"Open SampleScene first");
        var scene=EditorSceneManager.NewPreviewScene();
        var originalModules=Resources.FindObjectsOfTypeAll<WorldModule>();
        var oldManager=TechTreeManager.Instance;
        var oldEconomy=PlayerEconomy.Instance;
        var economySingleton=typeof(PlayerEconomy).GetProperty("Instance",BindingFlags.Public|BindingFlags.Static);
        var oldPlayer=Player.Instance;
        var singleton=typeof(TechTreeManager).GetProperty("Instance",BindingFlags.Public|BindingFlags.Static);
        GameObject Make(string name,params Type[] components){var go=new GameObject(name,components);SceneManager.MoveGameObjectToScene(go,scene);return go;}
        try
        {
            var manager=Make("Validation tech tree").AddComponent<TechTreeManager>();singleton.SetValue(null,manager);
            Set(manager,"techTreeDefinition",UnityEngine.Object.FindObjectsByType<TechTreeManager>(FindObjectsInactive.Include).First(m=>m!=manager).Definition);manager.Initialize().GetAwaiter().GetResult();
            Set(manager,"progress",new TechTreeProgress()); // Exercise a fresh prerequisite chain, including normally default-unlocked roots.
            var canvas=Make("Preview canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            var camera=Make("Preview camera",typeof(Camera)).GetComponent<Camera>();camera.transform.position=new Vector3(0,0,-100);camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.065f,.078f);camera.orthographic=true;camera.orthographicSize=540;camera.nearClipPlane=.1f;camera.farClipPlane=1000;camera.scene=scene;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=100;
            var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var clone=UnityEngine.Object.Instantiate(source.gameObject,canvas.transform,false);clone.SetActive(true);
            var w=clone.GetComponent<WorkBenchUI>();w.InitializeWorld().GetAwaiter().GetResult();w.TryOpenUI();
            foreach(var c in w.moduleCards) Call(c,"LoadContent");
            Check(w.moduleCards.Select(c=>c.moduleTechTreeDefinition).Distinct().Count()==manager.Definition.Items.Count,"Missing connected module cards");
            foreach(var component in clone.GetComponentsInChildren<Component>(true))
            {
                Check(component!=null,"Missing script");
                var iterator=new SerializedObject(component).GetIterator();
                while(iterator.Next(true))if(iterator.propertyType==SerializedPropertyType.ObjectReference)
                    Check(iterator.objectReferenceValue!=null||iterator.objectReferenceEntityIdValue==default,"Broken reference: "+component.name+"/"+iterator.propertyPath);
            }
            var economy=Make("Validation funds").AddComponent<PlayerEconomy>();economySingleton.SetValue(null,economy);economy.Add(10000);
            var bench=Make("Validation workbench").AddComponent<WorkBench>();Set(bench,"workBenchUI",w);Set(bench,"spawnPoint",Make("Spawn point").transform);Call(bench,"OnEnable");Call(bench,"Start");
            var player=Make("Validation player").AddComponent<Player>();Player.Instance=player;
            w.SetCurrentBalanceUI(economy.AvailableBalance);
            var locked=w.moduleCards.First(c=>manager.GetItemState(c.moduleTechTreeDefinition)==TechTreeItemState.Locked);
            Check(!locked.GetComponent<Button>().interactable,"Locked card must reject clicks");
            var available=w.moduleCards.First(c=>manager.GetItemState(c.moduleTechTreeDefinition)==TechTreeItemState.Available);
            var item=available.moduleTechTreeDefinition;int before=economy.AvailableBalance;
            Check(!available.GetComponent<Button>().interactable,"Unresearched module must not be purchasable");
            Check(!Get<GameObject>(available,"researchSection").activeSelf,"Legacy paid research panel visible");
            Call(available,"ClickBuyModule");
            Call(bench,"HandleModuleCardClick",item); // Bypass the disabled card to test the commerce guard.
            Check(manager.GetItemState(item)==TechTreeItemState.Available && economy.AvailableBalance==before,"Workbench unlocked or charged for an unresearched module");
            Check(manager.TryUnlockAvailableItem(item),"Research source unlock failed");
            Check(Get<GameObject>(available,"produceSection").activeSelf && available.GetComponent<Button>().interactable,"Research unlock did not enable fabrication");
            foreach(var card in w.moduleCards)
            {
                var state=manager.GetItemState(card.moduleTechTreeDefinition);
                Check(!Get<GameObject>(card,"researchSection").activeSelf,"Legacy research section reappeared");
                Check(Get<GameObject>(card,"produceSection").activeSelf==(state==TechTreeItemState.Unlocked),"Dependent card stale: "+card.name);
            }
            var dependent=w.moduleCards.First(c=>c.moduleTechTreeDefinition.Prerequisites.Contains(item));
            before=economy.AvailableBalance;Call(dependent,"ClickBuyModule");
            Check(economy.AvailableBalance==before,"Unresearched dependent charged funds");
            Check(manager.GetItemState(dependent.moduleTechTreeDefinition)!=TechTreeItemState.Unlocked,"Workbench unlocked a dependent module");
            economy.TrySpend(economy.AvailableBalance);
            Check(!available.GetComponent<Button>().interactable,"Insufficient funds must disable action");
            Check(Get<TextMeshProUGUI>(available,"statusLabel").text.Contains("Insufficient funds"),"Missing funds feedback");
            int count=scene.GetRootGameObjects().Length;Call(available,"ClickBuyModule");Check(count==scene.GetRootGameObjects().Length,"Unaffordable purchase spawned a module");
            economy.Add(10000);before=economy.AvailableBalance;Call(available,"ClickBuyModule");
            foreach(var spawned in Resources.FindObjectsOfTypeAll<WorldModule>().Except(originalModules).Where(m=>m.gameObject.scene.IsValid())) SceneManager.MoveGameObjectToScene(spawned.gameObject,scene);
            Check(economy.AvailableBalance==before-item.Module.price,"Purchase debit mismatch");
            Check(scene.GetRootGameObjects().Any(g=>g.GetComponent<WorldModule>()!=null),"Purchase did not spawn WorldModule in preview scene");
            Check(Get<TextMeshProUGUI>(w,"currentBalance").text==economy.AvailableBalance.ToString(),"Balance label stale");
            var main=w.GetComponentInChildren<TabView>(true);var sub=w.GetComponentInChildren<TabViewSimple>(true);
            for(int i=0;i<4;i++){main.CurrentIndex=i;Check(main.transform.Find("ViewGroup").GetChild(i).gameObject.activeSelf,"Main tab failed");}
            main.CurrentIndex=2;
            for(int i=0;i<3;i++){sub.CurrentIndex=i;var cg=sub.transform.Find("ViewGroup").GetChild(i).GetComponent<CanvasGroup>();Check(cg.alpha==1&&cg.interactable&&cg.blocksRaycasts,"Weapon subtab failed");}
            sub.CurrentIndex=0;manager.Initialize().GetAwaiter().GetResult();Call(w,"InitializeModuleCards");w.TryOpenUI();w.SetCurrentBalanceUI(180);
            if(capture)
            {
                Directory.CreateDirectory("Docs/WorkbenchTerminal");
                Capture(camera,w,1920,1080,"Docs/WorkbenchTerminal/terminal-1920x1080.png");
                Capture(camera,w,1280,1024,"Docs/WorkbenchTerminal/terminal-1280x1024.png");
            }
            // Exercise the existing close event without touching the live player.
            Set(player,"currentUI",w);w.closeButton.onClick.Invoke();Check(!Get<GameObject>(w,"layout").activeSelf,"Close button failed");
            w.TryOpenUI();Set(player,"currentUI",w);Get<Button>(w,"backdropCloseButton").onClick.Invoke();Check(!Get<GameObject>(w,"layout").activeSelf,"Backdrop close failed");
            Call(bench,"OnDisable");
            Debug.Log("PASS: workbench rejects unresearched modules without debit, refreshes after research, preserves fabrication/spending, funds, tabs and close." + (capture ? " Two aspect ratios verified." : ""));
        }
        finally
        {
            foreach(var spawned in Resources.FindObjectsOfTypeAll<WorldModule>().Except(originalModules).Where(m=>m.gameObject.scene.IsValid()).ToArray())
                UnityEngine.Object.DestroyImmediate(spawned.gameObject);
            EditorSceneManager.ClosePreviewScene(scene);singleton.SetValue(null,oldManager);economySingleton.SetValue(null,oldEconomy);Player.Instance=oldPlayer;
        }
    }
    public static void Capture(Camera camera,WorkBenchUI w,int width,int height,string path)
    {
        var target=new RenderTexture(width,height,24);var previous=RenderTexture.active;
        try
        {
            camera.targetTexture=target;
            // Camera rendering settles the new screen-space canvas dimensions before fitting.
            camera.Render();
            Canvas.ForceUpdateCanvases();
            foreach(var fit in w.GetComponentsInChildren<WorkbenchTerminalFit>(true))Call(fit,"Fit");
            foreach(var rt in w.GetComponentsInChildren<RectTransform>(true).Reverse())LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            foreach(var fit in w.GetComponentsInChildren<WorkbenchTerminalFit>(true))Call(fit,"Fit");
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
            foreach(var scroll in w.GetComponentsInChildren<ScrollRect>(true))
                if (scroll.gameObject.activeInHierarchy) Call(scroll,"LateUpdate");
            Canvas.ForceUpdateCanvases();camera.Render();
            var corners=new Vector3[4];w.GetComponentInChildren<WorkbenchTerminalFit>(true).GetComponent<RectTransform>().GetWorldCorners(corners);
            Check(w.closeButton.GetComponentInChildren<TextMeshProUGUI>().text=="X","Close label hidden");
            var min=camera.WorldToScreenPoint(corners[0]);var max=camera.WorldToScreenPoint(corners[2]);
            Check(min.x>=0 && min.y>=0 && max.x<=width && max.y<=height,"Monitor clipped at "+width+"x"+height);
            Check(max.x-min.x>width*.75f,"Monitor unexpectedly small at "+width+"x"+height);
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
        }
        finally{camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(target);}
    }
}


