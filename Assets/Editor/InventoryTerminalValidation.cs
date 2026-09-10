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
using Object = UnityEngine.Object;

public static class InventoryTerminalValidation
{
    static T Get<T>(object target, string field) => (T)target.GetType()
        .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }

    [MenuItem("Tools/Tower Foundry/Validate inventory terminal")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
        var source = Object.FindAnyObjectByType<InventoryUI>(FindObjectsInactive.Include);
        Check(source != null, "Open gameplay scene first.");
        var scene = EditorSceneManager.NewPreviewScene();
        GameObject Make(string name, params Type[] types)
        {
            var go = new GameObject(name, types); SceneManager.MoveGameObjectToScene(go, scene); return go;
        }
        try
        {
            var camera = Make("HUD preview camera", typeof(Camera)).GetComponent<Camera>();
            camera.scene = scene; camera.transform.position = new Vector3(0, 0, -100);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.12f, .16f, .18f);
            camera.orthographic = true; camera.orthographicSize = 540; camera.farClipPlane = 1000;
            var canvas = Make("HUD preview canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 100;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            var clone = Object.Instantiate(source.gameObject, canvas.transform, false); clone.SetActive(true);
            var ui = clone.GetComponent<InventoryUI>();
            var slots = Get<System.Collections.Generic.List<InventorySlotUI>>(ui, "inventorySlotsUI");
            Check(slots.Count == 9 && slots.Distinct().Count() == 9, "Nine distinct slot bindings required.");
            var item = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/WorldModules" })
                .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)))
                .Select(g => g.GetComponent<WorldModule>()).First(m => m != null && m.GetItemSprite() != null);
            var select = typeof(InventoryUI).GetMethod("SelectSlot", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int i = 0; i < 9; i++)
            {
                var slot = slots[i];
                Check(slot.GetComponentInChildren<TextMeshProUGUI>().text == (i + 1).ToString(), "Number/order mismatch.");
                slot.SetItem(item);
                Check(Get<Image>(slot, "slotIcon").enabled && Get<Image>(slot, "slotIcon").sprite == item.GetItemSprite(), "Icon lost.");
                Check(!Get<Image>(slot, "emptyMarker").enabled, "Empty marker overlaps icon.");
                select.Invoke(ui, new object[] { i });
                for (int j = 0; j < 9; j++)
                    Check(Get<Image>(slots[j], "frame").color == Get<Color>(ui, j == i ? "selectedColor" : "defaultColor"), "Selection mismatch.");
                slot.DropItem();
                Check(!Get<Image>(slot, "slotIcon").enabled && Get<Image>(slot, "emptyMarker").enabled, "Empty state failed.");
            }
            foreach (var graphic in clone.GetComponentsInChildren<Graphic>(true)) Check(!graphic.raycastTarget, "HUD intercepts input.");
            var items = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/WorldModules" })
                .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)).GetComponent<WorldModule>())
                .Where(m => m != null && m.GetItemSprite() != null).Take(4).ToArray();
            for (int i = 0; i < items.Length; i++) slots[i].SetItem(items[i]);
            select.Invoke(ui, new object[] { 1 });
            Directory.CreateDirectory("Docs/InventoryTerminal");
            foreach (var size in new[] { new Vector2Int(1920,1080), new Vector2Int(1280,720), new Vector2Int(1280,1024), new Vector2Int(2560,1080) })
            {
                var rt = new RenderTexture(size.x, size.y, 24);
                var previous = RenderTexture.active;
                try
                {
                    camera.targetTexture = rt; camera.Render();
                    typeof(CanvasScaler).GetMethod("Handle", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(scaler, null);
                    Canvas.ForceUpdateCanvases();
                    LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)clone.transform);
                    Canvas.ForceUpdateCanvases(); camera.Render();
                    var corners = new Vector3[4]; ((RectTransform)clone.transform).GetWorldCorners(corners);
                    var min = camera.WorldToScreenPoint(corners[0]); var max = camera.WorldToScreenPoint(corners[2]);
                    Check(min.x >= 0 && min.y >= 0 && max.x <= size.x && max.y <= size.y, "Clipped at " + size);
                    for (int i = 1; i < 9; i++) Check(slots[i].transform.position.x > slots[i-1].transform.position.x, "Slot order/layout failed.");
                    RenderTexture.active = rt;
                    var image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
                    try { image.ReadPixels(new Rect(0,0,size.x,size.y),0,0); image.Apply(); File.WriteAllBytes("Docs/InventoryTerminal/hud-" + size.x + "x" + size.y + ".png", image.EncodeToPNG()); }
                    finally { Object.DestroyImmediate(image); }
                }
                finally { camera.targetTexture = null; RenderTexture.active = previous; Object.DestroyImmediate(rt); }
            }
            Debug.Log("PASS: nine bindings/numbers, occupied/empty icons, all nine selection states, no raycast targets, layout at four resolutions. Preview items only; live inventory unchanged.");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
