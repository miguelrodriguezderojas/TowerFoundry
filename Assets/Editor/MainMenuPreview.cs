using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public static class MainMenuPreview
{
    public static void Capture(int width,int height,bool loading)
    {
        var ui=Object.FindAnyObjectByType<MainMenuUI>();
        var canvas=ui.GetComponentInChildren<Canvas>();
        var p=ui.GetComponent<MainMenuPresentation>();
        var oldMode=canvas.renderMode; var oldCamera=canvas.worldCamera; var oldDistance=canvas.planeDistance;
        var go=new GameObject("Temporary menu preview camera"); var camera=go.AddComponent<Camera>();
        camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=Color.black; camera.orthographic=true;
        camera.transform.position=new Vector3(0,0,-100); camera.nearClipPlane=.1f; camera.farClipPlane=1000;
        var rt=new RenderTexture(width,height,24); var oldRT=RenderTexture.active;
        var bar=ui.GetComponentInChildren<RainbowArt.CleanFlatUI.ProgressBar>(true);
        float oldProgress=bar.CurrentValue;
        var text=(TMPro.TextMeshProUGUI)new SerializedObject(ui).FindProperty("progressText").objectReferenceValue;
        string oldText=text.text; bool oldTextActive=text.gameObject.activeSelf;
        try
        {
            p.loading.gameObject.SetActive(loading); p.navigation.alpha=loading?0:1;
            if(loading) { bar.CurrentValue=64; text.gameObject.SetActive(true); text.text="64%"; }
            camera.targetTexture=rt; canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=10;
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=rt;
            var texture=new Texture2D(width,height,TextureFormat.RGB24,false); texture.ReadPixels(new Rect(0,0,width,height),0,0); texture.Apply();
            Directory.CreateDirectory("output/main-menu"); File.WriteAllBytes("output/main-menu/"+width+"x"+height+(loading?"-loading":"")+".png",texture.EncodeToPNG()); Object.DestroyImmediate(texture);
        }
        finally
        {
            canvas.renderMode=oldMode; canvas.worldCamera=oldCamera; canvas.planeDistance=oldDistance;
            p.loading.gameObject.SetActive(false); p.navigation.alpha=1; bar.CurrentValue=oldProgress; text.text=oldText; text.gameObject.SetActive(oldTextActive);
            RenderTexture.active=oldRT; camera.targetTexture=null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(go);
        }
    }
}
