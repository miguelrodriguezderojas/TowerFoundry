using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class TurretTerminalValidation
{
    static void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
    static void Call(object o,string name,params object[] args) => o.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,args);
    static void Set(object o,string name,object value) => o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(o,value);
    [MenuItem("Tools/Tower Foundry/Validate turret terminal")]
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Exit Play Mode first.");
        var source=UnityEngine.Object.FindAnyObjectByType<TurretUI>(FindObjectsInactive.Include);
        var previousFinder = TurretFinder.Instance;
        var scene=EditorSceneManager.NewPreviewScene();
        GameObject Make(string name,params Type[] types) { var go=new GameObject(name,types);SceneManager.MoveGameObjectToScene(go,scene);return go; }
        try
        {
            var canvas=Make("Canvas",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
            var camera=Make("Camera",typeof(Camera)).GetComponent<Camera>();
            camera.transform.position=new Vector3(0,0,-100);camera.orthographic=true;camera.orthographicSize=540;camera.nearClipPlane=.1f;camera.farClipPlane=1000;camera.scene=scene;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.065f,.078f);
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=100;
            var clone=UnityEngine.Object.Instantiate(source.gameObject,canvas.transform,false);clone.SetActive(true);
            var ui=clone.GetComponent<TurretUI>();var view=clone.GetComponentInChildren<TurretInspectionView>(true);
            var finder=Make("Finder",typeof(TurretFinder)).GetComponent<TurretFinder>();TurretFinder.Instance=finder;
            Check(view!=null && view.closeButton!=null,"Missing authored view");
            var turret=Make("Test turret",typeof(Turret)).GetComponent<Turret>();Call(turret,"Awake");
            turret.turretDefinition=ScriptableObject.CreateInstance<TurretDefinition>();turret.turretDefinition.turretName="FIELD TURRET / 04";
            try
            {
                Call(ui,"HandleCurrentTurret",turret);Check(ui.State==TurretUI.ViewState.Preview,"Hover did not preview");
                Check(!view.detailGroup.blocksRaycasts && !view.previewGroup.blocksRaycasts,"Preview captures input");
                Call(ui,"OnRotateLeftClicked");Check(turret.transform.eulerAngles.y==0,"Preview rotates turret");
                Check(ui.TryOpenUI() && ui.State==TurretUI.ViewState.Inspect,"Inspect failed");
                Check(view.detailGroup.blocksRaycasts,"Inspect input disabled");
                Call(ui,"OnRotateRightClicked");Check(Mathf.Abs(Mathf.DeltaAngle(turret.transform.eulerAngles.y,15))<.01f,"Rotation failed");
                Call(ui,"HandleCurrentTurret",(object)null);Check(ui.State==TurretUI.ViewState.Inspect,"Inspect lost its selected turret");
                turret.InvokeTurretUpdatedEvent();
                Set(finder,"currentTurret",turret);ui.TryCloseUI();Check(ui.State==TurretUI.ViewState.Preview,"Close must return to pointed turret");
                Check(ui.TryOpenUI(),"Reopen failed");Set(finder,"currentTurret",null);ui.TryCloseUI();Check(ui.State==TurretUI.ViewState.Hidden,"Close without target must hide");
                Call(ui,"HandleCurrentTurret",turret);ui.TryOpenUI();
                var definitions=AssetDatabase.FindAssets("t:ModuleDefinition").Select(g=>AssetDatabase.LoadAssetAtPath<ModuleDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
                int moduleIndex=0;
                foreach(var row in clone.GetComponentsInChildren<ModuleStatus>(true))
                {
                    var definition=definitions.First(d=>d.slot==row.GetModuleSlot());
                    var module=Make("Module fixture",typeof(Rigidbody),typeof(ModuleInstance),typeof(FoundationBuiltModule)).GetComponent<FoundationBuiltModule>();
                    Set(module.Instance,"definition",definition);module.Instance.SetState(ModuleState.Mounted,turret);
                    module.SetModuleWear(new float[]{95,72,18,54}[moduleIndex++]);
                    turret.GetBuiltModules().Add(module);Call(turret,"ApplyModuleStats",module);
                }
                turret.CombatCapabilities.Rebuild(turret.GetBuiltModules());turret.InvokeTurretUpdatedEvent();
                Check(Mathf.Abs(turret.GetCurrentCondition()-59.75f)<.01f,"Global condition must use existing wear average");
                var rows=clone.GetComponentsInChildren<ModuleStatus>(true);
                Check(rows[2].GetComponentsInChildren<TextMeshProUGUI>().Any(t=>t.text.Contains("18%")),"Module condition label failed");
                var stats=new TurretStats();
                var direct=TurretInspectionView.FormatStatistics(stats,new HashSet<HitTypeType>{HitTypeType.Direct},new HashSet<HitEffectType>());
                Check(direct.Contains("Direct Damage") && !direct.Contains("EXPLOSIVE") && !direct.Contains("STUN"),"Capability filtering failed");
                var full=TurretInspectionView.FormatStatistics(stats,new HashSet<HitTypeType>{HitTypeType.Direct,HitTypeType.Explosive},new HashSet<HitEffectType>{HitEffectType.DoT,HitEffectType.Slow,HitEffectType.Stun});
                Check(full.Contains("Stun Duration") && full.Contains("Do TDamage")==false && full.Contains("Explosion Radius"),"Full stats failed");
                // Force every category for overflow coverage, using real module stat contributions.
                view.statistics.text=TurretInspectionView.FormatStatistics(turret.turretStats,new HashSet<HitTypeType>{HitTypeType.Direct,HitTypeType.Explosive},new HashSet<HitEffectType>{HitEffectType.DoT,HitEffectType.Slow,HitEffectType.Stun});
                view.statistics.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,view.statistics.preferredHeight+16);
                Directory.CreateDirectory("Docs/TurretTerminal");
                Set(view,"expansion",1f);Call(view,"ApplyExpansion");
                Capture(camera,view,1920,1080,"inspect-1920x1080");Capture(camera,view,1280,720,"inspect-1280x720");
                Check(view.statistics.rectTransform.rect.height>view.statisticsScroll.viewport.rect.height,"Statistics should scroll");
                Call(ui,"ChangeState",TurretUI.ViewState.Preview);Set(view,"expansion",0f);Call(view,"ApplyExpansion");
                Capture(camera,view,1920,1080,"preview-1920x1080");
                Check(!view.detail.gameObject.activeSelf,"Detail did not collapse");
                ValidateModulePreview(ui,view,turret,finder,camera,scene);
                Call(ui,"HandleCurrentTurret",(object)null);Check(ui.State==TurretUI.ViewState.Hidden && !view.gameObject.activeSelf,"Hidden failed");
                Debug.Log("Turret validation PASS: preview/inspect/hidden, pinned selection, input gating, rotation, stat filtering, scroll overflow; rendered 3 previews.");
            }
            finally { UnityEngine.Object.DestroyImmediate(turret.turretDefinition); }
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); TurretFinder.Instance=previousFinder; }
    }
    static void ValidateModulePreview(TurretUI ui,TurretInspectionView view,Turret turret,TurretFinder finder,Camera camera,Scene scene)
    {
        var card=view.modulePreview;
        Check(card!=null && !card.gameObject.activeSelf,"Card must be hidden without an evaluated module");
        var definition=ScriptableObject.CreateInstance<ModuleDefinition>();
        definition.moduleName="Targeting upgrade";
        definition.moduleIcon=turret.GetBuiltModules()[0].GetModuleDefinition().moduleIcon;
        var range=ScriptableObject.CreateInstance<StatContribution>();range.statType=TurretStatType.Range;range.flatValue=15;
        var precision=ScriptableObject.CreateInstance<StatContribution>();precision.statType=TurretStatType.Precision;precision.flatValue=-5;
        var rate=ScriptableObject.CreateInstance<StatContribution>();rate.statType=TurretStatType.ShotsPerMinute;rate.valueMultiplier=.2f;
        definition.statsContributions=new List<StatContribution>{range,precision,rate};
        var go=new GameObject("Equipped preview fixture",typeof(Rigidbody),typeof(ModuleInstance),typeof(FoundationBuiltModule));
        SceneManager.MoveGameObjectToScene(go,scene);
        var module=go.GetComponent<FoundationBuiltModule>();Set(module.Instance,"definition",definition);module.Instance.SetState(ModuleState.Equipped);
        var originalStats=turret.turretStats;
        var baseline=new List<StatContribution>();
        turret.turretStats=new TurretStats();
        foreach(var pair in new[]{new KeyValuePair<TurretStatType,int>(TurretStatType.Range,100),new KeyValuePair<TurretStatType,int>(TurretStatType.Precision,50),new KeyValuePair<TurretStatType,int>(TurretStatType.ShotsPerMinute,100)})
        {
            var contribution=ScriptableObject.CreateInstance<StatContribution>();contribution.statType=pair.Key;contribution.flatValue=pair.Value;
            baseline.Add(contribution);turret.turretStats.AddContribution(contribution,module);
        }
        turret.InvokeTurretUpdatedEvent();
        try
        {
            string before=view.combat.text;
            turret.PreviewApplyModuleStats(module);
            var deltas=turret.turretStats.GetPreviewChanges().ToDictionary(p=>p.Key,p=>p.Value);
            Check(deltas.Count==3 && deltas[TurretStatType.Range]==15 && deltas[TurretStatType.Precision]==-5 && deltas[TurretStatType.ShotsPerMinute]==20,"Existing preview calculation mismatch: "+string.Join(",",deltas));
            Check(card.gameObject.activeSelf && card.moduleName.text==definition.moduleName,"Equipped module identity missing");
            Check(card.changes.text.Contains("+15") && card.changes.text.Contains("-5") && card.changes.text.Contains("+20") && !card.changes.text.Contains("Weight"),"Changed-only card values failed");
            Check(card.changes.text.Contains("#FF7068") && card.changes.text.Contains("#61E0C2"),"Signed colors missing");
            Check(view.combat.text==before,"Preview baseline includes candidate contributions");
            Set(card,"fade",1f);Call(card,"Update");
            Capture(camera,view,1920,1080,"module-preview-1920x1080");Capture(camera,view,1280,720,"module-preview-1280x720");
            Check(!card.group.blocksRaycasts,"Contextual card captures player input");
            Check(ui.TryOpenUI() && !card.gameObject.activeSelf,"Inspect must hide contextual card");
            Check(view.statistics.text.Contains("+15") && view.statistics.text.Contains("-5"),"Inspect lost existing contribution display");
            Set(finder,"currentTurret",turret);ui.TryCloseUI();
            Check(card.gameObject.activeSelf && view.combat.text==before,"Returning to Preview lost module context");
            turret.ClearPreviewModuleStats();Check(!card.gameObject.activeSelf && turret.PreviewModule==null,"Clearing placement leaves stale card");
            definition.statsContributions.Clear();turret.PreviewApplyModuleStats(module);
            Check(card.changes.text=="NO STAT CHANGES","Zero-delta card should not enumerate zero stats");
            module.Instance.SetState(ModuleState.Inventory);Call(card,"Update");Check(!card.gameObject.activeSelf,"Unequipped module retained card");
            module.Instance.SetState(ModuleState.Equipped);turret.PreviewApplyModuleStats(module);
            Call(ui,"HandleCurrentTurret",(object)null);Check(!card.gameObject.activeSelf,"Hidden retained module card");
            turret.ClearPreviewModuleStats();Call(ui,"HandleCurrentTurret",turret);
            Check(!card.gameObject.activeSelf,"Preview without module retained old context");
            Debug.Log("Module preview PASS: positive/negative/multiplier deltas, baseline, identity, zero filtering, Inspect, clear, unequip and target loss.");
        }
        finally
        {
            turret.turretStats=originalStats;
            turret.ClearPreviewModuleStats();
            foreach(var contribution in baseline) UnityEngine.Object.DestroyImmediate(contribution);
            UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(definition);
            UnityEngine.Object.DestroyImmediate(range);UnityEngine.Object.DestroyImmediate(precision);UnityEngine.Object.DestroyImmediate(rate);
        }
    }
    static void Capture(Camera camera,TurretInspectionView view,int width,int height,string name)
    {
        var target=new RenderTexture(width,height,24);var previous=RenderTexture.active;
        try
        {
            camera.targetTexture=target;camera.Render();Canvas.ForceUpdateCanvases();Call(view,"Update");Canvas.ForceUpdateCanvases();camera.Render();
            var corners=new Vector3[4];((RectTransform)view.transform).GetWorldCorners(corners);
            var min=camera.WorldToScreenPoint(corners[0]);var max=camera.WorldToScreenPoint(corners[2]);
            Check(min.x>=-.1f && min.y>=-.1f && max.x<=width+.1f && max.y<=height+.1f,"Terminal clipped at "+width);
            Check(max.x-min.x>Mathf.Min(900,width*.7f),"Terminal unexpectedly small");
            RenderTexture.active=target;var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes("Docs/TurretTerminal/"+name+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
        }
        finally { camera.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(target); }
    }
}
