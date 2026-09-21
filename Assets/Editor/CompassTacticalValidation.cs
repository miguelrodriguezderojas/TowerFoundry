using System;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class CompassTacticalValidation
{
    static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
    static void Call(object target, string method) => target.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, null);

    [MenuItem("Tools/Tower Foundry/Validate tactical compass")]
    public static void Run()
    {
        var source = Object.FindAnyObjectByType<CompassUI>(FindObjectsInactive.Include);
        Check(source, "CompassUI missing");
        var scene = EditorSceneManager.NewPreviewScene();
        var previous = RenderTexture.active;
        RenderTexture target = null; Texture2D texture = null; Camera camera = null;
        try
        {
            var cameraGo = new GameObject("Compass preview camera", typeof(Camera));
            SceneManager.MoveGameObjectToScene(cameraGo, scene);
            camera = cameraGo.GetComponent<Camera>(); camera.scene = scene;
            camera.orthographic = true; camera.orthographicSize = 340;
            camera.transform.position = new Vector3(0, 0, -1000); camera.nearClipPlane = .1f; camera.farClipPlane = 2000;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.025f, .04f, .055f);
            var canvasGo = new GameObject("Preview canvas", typeof(RectTransform), typeof(Canvas));
            SceneManager.MoveGameObjectToScene(canvasGo, scene);
            var canvas = canvasGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera; ((RectTransform)canvas.transform).sizeDelta = new Vector2(1100, 680);
            var background = new GameObject("Bright background", typeof(RectTransform), typeof(Image));
            background.transform.SetParent(canvas.transform, false);
            var bgRect = (RectTransform)background.transform; bgRect.sizeDelta = new Vector2(1100, 340); bgRect.anchoredPosition = new Vector2(0, -170);
            background.GetComponent<Image>().color = new Color(.77f, .81f, .8f);
            float[] angles = { 0, 67, 180, 275 };
            for (int row = 0; row < 2; row++) for (int col = 0; col < 4; col++)
            {
                var clone = Object.Instantiate(source.gameObject, canvas.transform, false); clone.SetActive(true);
                var root = (RectTransform)clone.transform; root.anchorMin = root.anchorMax = root.pivot = Vector2.one * .5f;
                root.anchoredPosition3D = new Vector3(-405 + col * 270, 170 - row * 340, 0);
                root.localScale = Vector3.one;
                var ui = clone.GetComponent<CompassUI>();
                var rotor = (RectTransform)new SerializedObject(ui).FindProperty("compassParent").objectReferenceValue;
                Check(rotor && rotor.parent == root, "Rotor binding was lost");
                var warnings = rotor.GetComponentsInChildren<CompassWarning>(true);
                Check(warnings.Length == 4, "Expected four original warnings");
                var arrow = root.Find("FixedArrow"); Check(arrow && arrow.parent == root, "Pointer must stay outside rotor");
                var fx = clone.GetComponent<CompassPresentation>();
                var fxData = new SerializedObject(fx); fxData.FindProperty("animate").boolValue = false; fxData.ApplyModifiedPropertiesWithoutUndo();
                foreach (float angle in new[] { 0f, 37f, 90f, 180f, 270f, 359f })
                {
                    rotor.localRotation = Quaternion.Euler(0, 0, angle);
                    foreach (var warning in warnings)
                    {
                        Call(warning, "Awake"); Call(warning, "LateUpdate");
                        Check(Quaternion.Angle(warning.transform.rotation, Quaternion.identity) < .01f, "Warning tilted");
                        Check(warning.transform.parent == rotor, "Warning removed from rotor");
                        Check(Mathf.Abs(((RectTransform)warning.transform).anchoredPosition.magnitude - 102) < .1f, "Threat orbit changed");
                        Check(warning.gameObject.activeSelf, "Warning unexpectedly disabled");
                    }
                    Call(fx, "LateUpdate");
                    Check(Quaternion.Angle(arrow.localRotation, Quaternion.identity) < .01f, "Fixed pointer rotated");
                    Check(root.Find("HeadingDegrees").GetComponent<TMP_Text>().text == Mathf.RoundToInt(angle).ToString("000") + "°", "Wrong heading");
                }
                // Disabling an individual warning must remain under external gameplay control.
                warnings[0].gameObject.SetActive(false); Call(fx, "LateUpdate");
                Check(!warnings[0].gameObject.activeSelf, "Presentation reactivated an inactive threat");
                warnings[0].gameObject.SetActive(true);
                rotor.localRotation = Quaternion.Euler(0, 0, angles[col]);
                foreach (var warning in warnings) Call(warning, "LateUpdate");
                Call(fx, "LateUpdate");
                foreach (var graphic in root.GetComponentsInChildren<Graphic>(true)) Check(!graphic.raycastTarget, "Compass blocks input");
                foreach (var label in root.GetComponentsInChildren<TMP_Text>(true)) label.ForceMeshUpdate(true, true);
            }
            target = new RenderTexture(1100, 680, 24) { antiAliasing = 4 }; camera.targetTexture = target;
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = target;
            texture = new Texture2D(1100, 680, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, 1100, 680), 0, 0); texture.Apply();
            Directory.CreateDirectory("output/compass");
            File.WriteAllBytes("output/compass/compass-review.png", texture.EncodeToPNG());
            Debug.Log("PASS: 6 headings, fixed pointer, 4 upright orbiting warnings, external warning visibility, correct degree readout, non-blocking graphics. Render: output/compass/compass-review.png");
        }
        finally
        {
            RenderTexture.active = previous;
            if (camera) camera.targetTexture = null;
            if (texture) Object.DestroyImmediate(texture);
            if (target) { target.Release(); Object.DestroyImmediate(target); }
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
