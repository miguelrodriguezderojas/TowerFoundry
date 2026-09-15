using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using RainbowArt.CleanFlatUI;

public static class MainMenuDesigner
{
    static readonly Color Mint = new Color32(69, 239, 205, 255);
    static readonly Color Ink = new Color32(222, 236, 240, 255);
    static readonly Color Muted = new Color32(126, 157, 172, 255);
    static TMP_FontAsset font;
    static RectTransform Rect(Transform parent, string name)
    {
        var found = parent.Find(name) as RectTransform;
        if (found) return found;
        var go = new GameObject(name, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "Create menu element");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
    static void Layout(RectTransform r, float x0, float y0, float x1, float y1)
    {
        r.anchorMin = new Vector2(x0,y0); r.anchorMax = new Vector2(x1,y1);
        r.offsetMin = r.offsetMax = Vector2.zero; r.localScale = Vector3.one;
    }
    static T Ensure<T>(GameObject go) where T:Component { var component=go.GetComponent<T>(); return component ? component : Undo.AddComponent<T>(go); }
    static RectTransform Box(Transform p,string n,Color c,float x0,float y0,float x1,float y1)
    {
        var r=Rect(p,n); Layout(r,x0,y0,x1,y1);
        var i=Ensure<Image>(r.gameObject); i.sprite=null; i.color=c; i.raycastTarget=false; return r;
    }
    static TextMeshProUGUI Label(Transform p,string n,string text,float size,Color c,float x0,float y0,float x1,float y1,TextAlignmentOptions align=TextAlignmentOptions.Left)
    {
        var r=Rect(p,n); Layout(r,x0,y0,x1,y1); var t=Ensure<TextMeshProUGUI>(r.gameObject);
        t.font=font; t.text=text; t.fontSize=size; t.color=c; t.alignment=align; t.raycastTarget=false;
        t.enableAutoSizing=true; t.fontSizeMin=size*.65f; t.fontSizeMax=size; return t;
    }
    static void ButtonStyle(Button b,bool primary)
    {
        var i=b.GetComponent<Image>(); i.sprite=null; i.color=Color.white; i.raycastTarget=true;
        b.targetGraphic=i; b.transition=Selectable.Transition.ColorTint;
        var c=b.colors; c.normalColor=primary?new Color(.12f,.38f,.36f):new Color(.055f,.085f,.11f);
        c.highlightedColor=primary?new Color(.18f,.58f,.51f):new Color(.10f,.20f,.23f);
        c.selectedColor=c.highlightedColor; c.pressedColor=new Color(.07f,.26f,.25f);
        c.disabledColor=new Color(.07f,.09f,.10f,.45f); c.fadeDuration=.1f; b.colors=c;
        var text=b.GetComponentInChildren<TextMeshProUGUI>(true); Layout(text.rectTransform,.08f,.15f,.8f,.85f);
        text.text=primary?"PLAY":"QUIT"; text.fontSize=primary?29:20; text.color=Ink; text.alignment=TextAlignmentOptions.Left; text.raycastTarget=false;
        Box(b.transform,"Accent",primary?Mint:Muted,0,0,.006f,1);
        Box(b.transform,"TopEdge",new Color(.4f,.9f,.8f,.35f),0,.985f,1,1);
        Label(b.transform,"Arrow",primary?">":"/",25,primary?Mint:Muted,.86f,.1f,.94f,.9f,TextAlignmentOptions.Center);
    }
    [MenuItem("Tools/Tower Foundry/Apply main menu design")]
    public static void Apply()
    {
        if(Application.isPlaying) throw new System.InvalidOperationException("Exit play mode first.");
        var ui=Object.FindAnyObjectByType<MainMenuUI>();
        if(!ui || ui.gameObject.scene.name!="MenuScene") throw new System.InvalidOperationException("Open MenuScene.");
        Undo.RegisterFullObjectHierarchyUndo(ui.gameObject,"Redesign main menu");
        var so=new SerializedObject(ui);
        var play=(Button)so.FindProperty("playButton").objectReferenceValue;
        var quit=(Button)so.FindProperty("quitButton").objectReferenceValue;
        var progress=(TextMeshProUGUI)so.FindProperty("progressText").objectReferenceValue;
        var bar=(ProgressBar)so.FindProperty("progressBar").objectReferenceValue;
        font=play.GetComponentInChildren<TextMeshProUGUI>().font;
        var canvas=ui.GetComponentInChildren<Canvas>();
        var scaler=canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,1000); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        var background=canvas.transform.Find("Background");
        Layout((RectTransform)background,0,0,1,1);
        background.GetComponent<Image>().color=new Color32(5,12,19,255);
        var decor=Rect(background,"DecorativeLayer"); Layout(decor,0,0,1,1); decor.SetAsFirstSibling();
        var grid=Box(decor,"TechnicalGrid",new Color(.25f,.6f,.65f,.022f),0,0,1,1).GetComponent<Image>();
        grid.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/WorkbenchTerminal/TerminalGrid.png"); grid.type=Image.Type.Tiled;
        Box(decor,"LeftRail",new Color(.25f,.6f,.65f,.2f),.04f,.08f,.041f,.91f);
        Box(decor,"RightRail",new Color(.25f,.6f,.65f,.2f),.959f,.08f,.96f,.91f);
        Box(decor,"HeaderRule",new Color(.25f,.6f,.65f,.25f),.04f,.91f,.96f,.911f);
        Box(decor,"FooterRule",new Color(.25f,.6f,.65f,.25f),.04f,.08f,.96f,.081f);
        Label(decor,"Header","TF / COMMAND INTERFACE",15,Muted,.06f,.923f,.5f,.96f);
        Label(decor,"Online","●  SYSTEM ONLINE",15,Mint,.6f,.923f,.94f,.96f,TextAlignmentOptions.Right);
        Label(decor,"Footer","BUILD.   FORTIFY.   SURVIVE.",15,Muted,.06f,.026f,.7f,.065f);
        Label(decor,"Serial","FOUNDRY / 01",15,Muted,.72f,.026f,.94f,.065f,TextAlignmentOptions.Right);
        var logo=background.Find("Title"); if(!logo) logo=background.Find("LogoContainer/Title");
        var logoRoot=Rect(background,"LogoContainer"); Layout(logoRoot,.23f,.405f,.77f,.885f);
        logo.SetParent(logoRoot,false); Layout((RectTransform)logo,0,0,1,1); logo.GetComponent<Image>().preserveAspect=true; logo.GetComponent<Image>().raycastTarget=false;
        var nav=Rect(background,"NavigationPanel"); Layout(nav,.355f,.135f,.645f,.385f);
        Label(nav,"Section","01   /   OPERATIONS",14,Muted,0,.87f,1,1);
        play.transform.SetParent(nav,false); Layout((RectTransform)play.transform,0,.39f,1,.81f); ButtonStyle(play,true);
        quit.transform.SetParent(nav,false); Layout((RectTransform)quit.transform,0,.02f,1,.30f); ButtonStyle(quit,false);
        var pn=play.navigation; pn.mode=Navigation.Mode.Explicit; pn.selectOnDown=quit; play.navigation=pn;
        var qn=quit.navigation; qn.mode=Navigation.Mode.Explicit; qn.selectOnUp=play; quit.navigation=qn;
        var loading=Rect(background,"LoadingPanel"); Layout(loading,.31f,.16f,.69f,.36f);
        Label(loading,"LoadingLabel","DEPLOYING",25,Ink,0,.66f,.7f,.95f);
        Label(loading,"LoadingDetail","INITIALIZING FIELD SYSTEMS",13,Muted,0,.10f,1,.27f);
        progress.transform.SetParent(loading,false); Layout(progress.rectTransform,.73f,.66f,1,.95f);
        progress.fontSize=25; progress.color=Mint; progress.alignment=TextAlignmentOptions.Right; progress.text="0%"; progress.raycastTarget=false;
        bar.transform.SetParent(loading,false); Layout((RectTransform)bar.transform,0,.37f,1,.53f); bar.MaxValue=100; bar.HasText=false;
        foreach(var i in bar.GetComponentsInChildren<Image>(true)) { i.sprite=null; i.color=i.name=="Foreground"?Mint:new Color(.09f,.19f,.23f); i.raycastTarget=false; }
        var bs=new SerializedObject(bar); var fill=(Image)bs.FindProperty("foreground").objectReferenceValue;
        fill.type=Image.Type.Filled; fill.fillMethod=Image.FillMethod.Horizontal; fill.fillOrigin=0;
        // A real sprite is required for Image's Filled mesh to honor fillAmount.
        fill.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        bar.CurrentValue=0;
        for(int k=1;k<20;k++) Box(bar.transform,"Division"+k,new Color(.025f,.05f,.07f,.75f),k/20f,0,k/20f+.003f,1);
        var presentation=Ensure<MainMenuPresentation>(ui.gameObject);
        presentation.logo=Ensure<CanvasGroup>(logoRoot.gameObject); presentation.navigation=Ensure<CanvasGroup>(nav.gameObject); presentation.loading=Ensure<CanvasGroup>(loading.gameObject);
        presentation.logo.alpha=presentation.navigation.alpha=1; presentation.loading.alpha=1;
        loading.gameObject.SetActive(false);
        EditorUtility.SetDirty(ui); EditorUtility.SetDirty(presentation);
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene); EditorSceneManager.SaveScene(ui.gameObject.scene);
    }
}


