using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class StorageHologramValidation
{
    static readonly int[] Values = { 0, 25, 999, 1250, 12500, 999999, int.MaxValue };
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    static void Call(object target, string method) => target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);

    [MenuItem("Tools/Tower Foundry/Validate storage hologram")]
    public static void Run()
    {
        var scene = EditorSceneManager.NewPreviewScene();
        var previous = RenderTexture.active;
        RenderTexture rt = null;
        Texture2D shot = null;
        Camera camera = null;
        try
        {
            var cameraGo = new GameObject("Readout validation camera", typeof(Camera));
            SceneManager.MoveGameObjectToScene(cameraGo, scene);
            camera = cameraGo.GetComponent<Camera>(); camera.scene = scene;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.orthographic = true; camera.orthographicSize = 3.75f;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.025f, .045f, .06f);
            foreach (var path in StorageHologramDesigner.PrefabPaths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var source = prefab.GetComponentInChildren<StorageUI>(true);
                var bindings = new SerializedObject(source);
                Check(bindings.FindProperty("storage").objectReferenceValue != null, path + " lost storage binding");
                Check(source.GetComponent<Canvas>().renderMode == RenderMode.WorldSpace, "Canvas no longer World Space");
                for (int row = 0; row < Values.Length; row++)
                {
                    var clone = Object.Instantiate(source.gameObject);
                    SceneManager.MoveGameObjectToScene(clone, scene);
                    clone.SetActive(true);
                    var ui = clone.GetComponent<StorageUI>();
                    var data = new SerializedObject(ui);
                    var storage = clone.AddComponent<ScrewStorage>();
                    data.FindProperty("storage").objectReferenceValue = storage; data.ApplyModifiedPropertiesWithoutUndo();
                    var text = (TextMeshProUGUI)data.FindProperty("amountText").objectReferenceValue;
                    var size = ((RectTransform)clone.transform).sizeDelta;
                    clone.transform.SetPositionAndRotation(new Vector3(0, 3 - row, 0), Quaternion.identity);
                    clone.transform.localScale = Vector3.one * (3.6f / size.x);
                    Call(ui, "OnEnable");
                    storage.Add(Values[row]);
                    Check(text.text == Values[row].ToString("N0", CultureInfo.InvariantCulture), "Wrong formatted balance");
                    Canvas.ForceUpdateCanvases(); text.ForceMeshUpdate(true, true);
                    Check(text.textBounds.size.x <= text.rectTransform.rect.width + 1, path + " text exceeds width: " + text.text);
                    Check(text.textInfo.lineCount == 1, "Balance wrapped");
                    Check(((RectTransform)clone.transform).sizeDelta == size, "Readout changed size");
                    var fx = ui.GetComponent<StorageReadoutFeedback>();
                    var fxData = new SerializedObject(fx);
                    var group = (CanvasGroup)fxData.FindProperty("decoration").objectReferenceValue;
                    fx.PlayUpdate();
                    Check(group.alpha > .9f, "Update flash missing");
                    Call(fx, "OnDisable");
                    Call(ui, "OnDisable");
                    var before = text.text;
                    if (Values[row] == int.MaxValue) storage.Remove(1); else storage.Add(1);
                    Check(text.text == before, "Subscription not removed");
                    Call(ui, "OnEnable");
                    Check(text.text == storage.CurrentAmount.ToString("N0", CultureInfo.InvariantCulture), "Stale balance after enable");
                    Call(ui, "OnDisable");
                    text.text = Values[row].ToString("N0", CultureInfo.InvariantCulture);
                    if (path != StorageHologramDesigner.PrefabPaths[0]) Object.DestroyImmediate(clone);
                }
            }
            rt = new RenderTexture(900, 1350, 24); camera.targetTexture = rt;
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = rt;
            shot = new Texture2D(900, 1350, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, 900, 1350), 0, 0); shot.Apply();
            Directory.CreateDirectory("Temp/StorageHologramValidation");
            File.WriteAllBytes("Temp/StorageHologramValidation/readout-values.png", shot.EncodeToPNG());
            Debug.Log("PASS: 3 world-space prefabs, 7 balances including int.MaxValue, fixed size, no wrapping/overflow, event refresh, unsubscribe/re-enable, update flash. Preview: Temp/StorageHologramValidation/readout-values.png");
        }
        finally
        {
            RenderTexture.active = previous;
            if (camera) camera.targetTexture = null;
            if (shot) Object.DestroyImmediate(shot);
            if (rt) { rt.Release(); Object.DestroyImmediate(rt); }
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
