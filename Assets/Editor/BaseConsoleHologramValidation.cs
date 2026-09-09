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
using UnityEngine.EventSystems;

/// <summary>Validates real data bindings on an isolated clone; never starts a gameplay horde.</summary>
public static class BaseConsoleHologramValidation
{
    static T Get<T>(object o,string field)=>(T)o.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o);
    static void Call(object o,string method,params object[] args)=>o.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,args);
    static void Check(bool condition,string message){if(!condition)throw new Exception(message);}
    [MenuItem("Tools/Tower Foundry/Validate base console hologram")]
    public static void Run()
    {
        var source=UnityEngine.Object.FindAnyObjectByType<BaseConsoleUI>(FindObjectsInactive.Include);
        var scene=EditorSceneManager.NewPreviewScene();
        GameObject Make(string name,params Type[] types){var go=new GameObject(name,types);SceneManager.MoveGameObjectToScene(go,scene);return go;}
        HordeDefinition definition=null;
        var samples=new System.Collections.Generic.List<EnemyDefinition>();
        try
        {
            var canvas=Make("Validation canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            var camera=Make("Validation camera",typeof(Camera)).GetComponent<Camera>();camera.scene=scene;camera.transform.position=new Vector3(0,0,-100);camera.orthographic=true;camera.orthographicSize=540;camera.nearClipPlane=.1f;camera.farClipPlane=1000;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.065f,.078f);
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=100;
            var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var clone=UnityEngine.Object.Instantiate(source.gameObject,canvas.transform,false);clone.SetActive(true);var ui=clone.GetComponent<BaseConsoleUI>();
            foreach(var c in clone.GetComponentsInChildren<Component>(true))
            {
                Check(c!=null,"Missing script");var p=new SerializedObject(c).GetIterator();
                while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference)Check(p.objectReferenceValue!=null||p.objectReferenceEntityIdValue==default,"Broken reference: "+c.name+"/"+p.propertyPath);
            }
            ui.TryCloseUI();Check(!Get<GameObject>(ui,"layout").activeSelf,"Close failed");ui.TryOpenUI();Check(Get<GameObject>(ui,"layout").activeSelf,"Open failed");
            foreach(var reveal in clone.GetComponentsInChildren<HologramReveal>(true)){reveal.enabled=false;reveal.GetComponent<CanvasGroup>().alpha=1;}
            definition=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<HordeDefinition>("Assets/Scripts/Hordes/Definitions/TestHorde/Test1/TestHorde.asset"));definition.entryDatas.Clear();
            Call(ui,"LoadHordeData",definition,6);Check(Get<TextMeshProUGUI>(ui,"currentRound").text=="7","Wrong real horde index");
            foreach(var entry in ui.GetComponentsInChildren<EntryDataUI>(true))
            {
                var data=definition.entryDatas.First(d=>d.direction==entry.GetSpawnDirection());
                var rows=Get<Transform>(entry,"enemiesLayout").GetComponentsInChildren<EnemyData>();
                Check(rows.Length==data.EnemiesDictionary.Count,"Wrong number of rows in "+entry.GetSpawnDirection());
                int i=0;foreach(var pair in data.EnemiesDictionary){Check(Get<Image>(rows[i],"icon").sprite==pair.Key.icon,"Wrong enemy icon");Check(Get<TextMeshProUGUI>(rows[i],"amount").text==pair.Value.ToString(),"Wrong quantity");i++;}
            }
            Call(ui,"DisableStartButton");Check(!Get<Button>(ui,"startButton").interactable,"Incoming horde button should be disabled");Check(Get<TextMeshProUGUI>(ui,"startButtonText").text=="HORDE IN PROGRESS","Wrong disabled label");
            Call(ui,"EnableStartButton");Check(Get<Button>(ui,"startButton").interactable,"Start should be enabled");
            var start=Get<Button>(ui,"startButton");
            Check(ExecuteEvents.GetEventHandler<IPointerClickHandler>(Get<TextMeshProUGUI>(ui,"startButtonText").gameObject)==start.gameObject,"Start click routing changed");
            var surface=ui.transform.Find("ExteriorClose/Background").gameObject;
            Check(ExecuteEvents.GetEventHandler<IPointerClickHandler>(surface)==surface,"Blank map closes the console");
            Check(ExecuteEvents.GetEventHandler<IPointerClickHandler>(Get<GameObject>(ui,"layout"))==ui.closeButton.gameObject,"Exterior close routing changed");
            Check(start.colors.highlightedColor!=start.colors.normalColor&&start.colors.pressedColor!=start.colors.highlightedColor,"Button states indistinguishable");
            Directory.CreateDirectory("Temp/BaseConsoleValidation");
            Capture(camera,ui,1920,1080,"actual-data-1920.png");
            // Isolated visual stress sample: existing EnemyData prefab, eight types per panel.
            var existingEnemies=AssetDatabase.FindAssets("t:EnemyDefinition").Select(g=>AssetDatabase.LoadAssetAtPath<EnemyDefinition>(AssetDatabase.GUIDToAssetPath(g))).Where(e=>e.icon!=null).ToArray();
            Check(existingEnemies.Length>0,"No enemy icons available");
            for(int i=0;i<8;i++)samples.Add(UnityEngine.Object.Instantiate(existingEnemies[i%existingEnemies.Length]));
            var enemies=samples.ToArray();
            foreach(var entry in ui.GetComponentsInChildren<EntryDataUI>(true))
            {
                var content=Get<Transform>(entry,"enemiesLayout");foreach(Transform child in content.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
                var data=new EntryData{direction=entry.GetSpawnDirection()};for(int i=0;i<enemies.Length;i++)data.RegisterEnemies(enemies[i],i==0?30:i==1?5:i==2?2:1200+i);
                entry.LoadEntryData(data);
            }
            Capture(camera,ui,1920,1080,"stress-1920.png");Capture(camera,ui,1280,720,"stress-1280.png");Capture(camera,ui,1024,768,"stress-1024.png");Capture(camera,ui,2560,1080,"stress-ultrawide.png");
            foreach(var s in ui.GetComponentsInChildren<ScrollRect>())s.verticalNormalizedPosition=0;
            Capture(camera,ui,1920,1080,"stress-scrolled.png");
            foreach(var s in ui.GetComponentsInChildren<ScrollRect>())Check(s.content.anchoredPosition.y>100,"Overflow cannot scroll");
            Debug.Log("PASS: serialized references, real horde index, direction mapping, enemy icons/counts, open/close, enabled/disabled button, 4 aspect ratios and overflowing manifests. Previews: Temp/BaseConsoleValidation. No gameplay horde started.");
        }
        finally{if(definition)UnityEngine.Object.DestroyImmediate(definition);foreach(var sample in samples)UnityEngine.Object.DestroyImmediate(sample);EditorSceneManager.ClosePreviewScene(scene);}
    }
    static void Capture(Camera camera,BaseConsoleUI ui,int width,int height,string name)
    {
        var target=new RenderTexture(width,height,24);var previous=RenderTexture.active;
        try
        {
            camera.targetTexture=target;camera.Render();Canvas.ForceUpdateCanvases();
            foreach(var fit in ui.GetComponentsInChildren<WorkbenchTerminalFit>(true))Call(fit,"Fit");
            foreach(var rt in ui.GetComponentsInChildren<RectTransform>(true).Reverse())LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            Canvas.ForceUpdateCanvases();camera.Render();
            var surface=(RectTransform)ui.transform.Find("ExteriorClose/Background");var corners=new Vector3[4];surface.GetWorldCorners(corners);var min=camera.WorldToScreenPoint(corners[0]);var max=camera.WorldToScreenPoint(corners[2]);
            Check(min.x>=0&&min.y>=0&&max.x<=width+1&&max.y<=height+1,"Surface clipped at "+width+"x"+height);
            foreach(var entry in ui.GetComponentsInChildren<EntryDataUI>())
            {
                var rows=Get<Transform>(entry,"enemiesLayout").GetComponentsInChildren<EnemyData>();
                foreach(var row in rows)Check(((RectTransform)row.transform).rect.height>=33,"Enemy row collapsed");
            }
            RenderTexture.active=target;var tex=new Texture2D(width,height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();File.WriteAllBytes("Temp/BaseConsoleValidation/"+name,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
        }
        finally{camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(target);}
    }
}
