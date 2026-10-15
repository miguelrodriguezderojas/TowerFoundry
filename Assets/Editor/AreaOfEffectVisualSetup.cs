using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Rebuilds the authored assets; nothing is generated or allocated per frame at runtime.
public static class AreaOfEffectVisualSetup
{
    private const string Folder = "Assets/VFX/AreaOfEffect";
    private const string PrefabPath = "Assets/Prefabs/Projectiles/AreaOfEffect.prefab";
    private const uint GroundRenderingLayer = 1u << 8;

    [MenuItem("Tools/TowerFoundry/Rebuild Area Of Effect Visuals")]
    public static void Rebuild()
    {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Exit Play mode before rebuilding AoE assets.");

        Directory.CreateDirectory(Folder);
        CreateDecalGraph();
        Texture2D ground = CreateTexture("GroundField", false, false);
        Texture2D wave = CreateTexture("ImpactRing", true, false);
        Texture2D spark = CreateTexture("SoftSpark", false, true);
        AssetDatabase.Refresh();

        var decalShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "/GroundField.shadergraph");
        var groundMaterial = MaterialAsset("GroundField", decalShader);
        groundMaterial.SetTexture("Base_Map", ground);
        groundMaterial.enableInstancing = true;
        EditorUtility.SetDirty(groundMaterial);
        Material sparkMaterial = ParticleMaterial("PerimeterSparks", spark);
        Material waveMaterial = ParticleMaterial("ImpactWave", wave);
        ConfigureRenderers();

        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            // Retain the existing nested effect so it remains available for comparison.
            Transform old = root.transform.Find("SimpleZoneBlue");
            if (old != null) old.gameObject.SetActive(false);
            var mesh = root.transform.Find("Mesh");
            var meshRenderer = mesh != null ? mesh.GetComponent<MeshRenderer>() : null;
            if (meshRenderer != null) meshRenderer.enabled = false;
            var trigger = root.GetComponentInChildren<SphereCollider>();
            if (trigger != null) trigger.radius = 2f;

            Transform previous = root.transform.Find("Ground VFX");
            if (previous != null) UnityEngine.Object.DestroyImmediate(previous.gameObject);
            var vfx = new GameObject("Ground VFX");
            vfx.transform.SetParent(root.transform, false);
            var controller = vfx.AddComponent<AreaOfEffectVisuals>();
            var decalObject = new GameObject("Ground Projection");
            decalObject.transform.SetParent(vfx.transform, false);
            var projector = decalObject.AddComponent<DecalProjector>();
            projector.material = groundMaterial;
            projector.scaleMode = DecalScaleMode.ScaleInvariant;
            projector.renderingLayerMask = GroundRenderingLayer;
            projector.drawDistance = 100f;
            projector.startAngleFade = 55f;
            projector.endAngleFade = 80f;

            ParticleSystem perimeter = CreateParticles(vfx.transform, "Perimeter Sparks", sparkMaterial, false);
            ParticleSystem impact = CreateParticles(vfx.transform, "Impact Wave", waveMaterial, true);
            var visualData = new SerializedObject(controller);
            visualData.FindProperty("groundProjector").objectReferenceValue = projector;
            visualData.FindProperty("perimeterParticles").objectReferenceValue = perimeter;
            visualData.FindProperty("impactWave").objectReferenceValue = impact;
            visualData.ApplyModifiedPropertiesWithoutUndo();

            var areaData = new SerializedObject(root.GetComponent<AreaOfEffect>());
            areaData.FindProperty("areaTrigger").objectReferenceValue = root.GetComponentInChildren<SphereCollider>();
            areaData.FindProperty("visuals").objectReferenceValue = controller;
            areaData.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }

        ConfigureGroundReceivers();
        foreach (var area in UnityEngine.Object.FindObjectsByType<AreaOfEffect>(FindObjectsSortMode.None))
        {
            Undo.RecordObject(area.transform, "Place AoE on ground");
            if (Physics.Raycast(area.transform.position + Vector3.up * 2f, Vector3.down,
                out var hit, 100f, 1 << LayerMask.NameToLayer("Floor"), QueryTriggerInteraction.Ignore))
                area.transform.position = hit.point;
            PrefabUtility.RecordPrefabInstancePropertyModifications(area.transform);
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        SceneView.RepaintAll();
        Debug.Log("AoE: projected field, ground-only rendering layer and particle systems rebuilt.");
    }

    private static void CreateDecalGraph()
    {
        string destination = Folder + "/GroundField.shadergraph";
        if (File.Exists(destination)) return;
        var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(
            "Packages/com.unity.render-pipelines.universal/Shaders/Decal.shadergraph");
        string source = File.ReadAllText(package.resolvedPath + "/Shaders/Decal.shadergraph");
        var objects = new List<JObject>();
        using (var reader = new JsonTextReader(new StringReader(source)) { SupportMultipleContent = true })
            while (reader.Read()) objects.Add(JObject.Load(reader));
        JObject graph = objects[0];
        graph["m_Path"] = "TowerFoundry/AoE";
        var subTarget = objects.Single(o => ((string)o["m_Type"]).EndsWith("UniversalDecalSubTarget"));
        var data = (JObject)subTarget["m_DecalData"];
        data["affectsNormal"] = false;
        data["affectsNormalBlend"] = false;
        data["affectsEmission"] = true;
        data["angleFade"] = true;

        JObject baseBlock = objects.Single(o => (string)o["m_Name"] == "SurfaceDescription.BaseColor");
        string baseId = (string)baseBlock["m_ObjectId"];
        string slotId = (string)baseBlock["m_Slots"][0]["m_Id"];
        var emission = (JObject)baseBlock.DeepClone();
        var slot = (JObject)objects.Single(o => (string)o["m_ObjectId"] == slotId).DeepClone();
        string emissionId = Guid.NewGuid().ToString("N");
        string emissionSlotId = Guid.NewGuid().ToString("N");
        emission["m_ObjectId"] = emissionId;
        emission["m_Name"] = "SurfaceDescription.Emission";
        emission["m_SerializedDescriptor"] = "SurfaceDescription.Emission";
        emission["m_Slots"][0]["m_Id"] = emissionSlotId;
        slot["m_ObjectId"] = emissionSlotId;
        slot["m_DisplayName"] = "Emission";
        slot["m_ShaderOutputName"] = "Emission";
        objects.Add(emission);
        objects.Add(slot);
        ((JArray)graph["m_Nodes"]).Add(new JObject { ["m_Id"] = emissionId });
        ((JArray)graph["m_FragmentContext"]["m_Blocks"]).Add(new JObject { ["m_Id"] = emissionId });
        var edge = (JObject)((JArray)graph["m_Edges"]).Single(e =>
            (string)e["m_InputSlot"]["m_Node"]["m_Id"] == baseId).DeepClone();
        edge["m_InputSlot"]["m_Node"]["m_Id"] = emissionId;
        ((JArray)graph["m_Edges"]).Add(edge);
        File.WriteAllText(destination, string.Join("\n\n", objects.Select(o => o.ToString(Formatting.Indented))));
        AssetDatabase.ImportAsset(destination, ImportAssetOptions.ForceSynchronousImport);
    }

    private static Texture2D CreateTexture(string name, bool ringOnly, bool spark)
    {
        const int size = 512;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        Color cyan = new Color(0.12f, 0.8f, 1f);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = (x + 0.5f) / size * 2f - 1f;
            float v = (y + 0.5f) / size * 2f - 1f;
            float r = Mathf.Sqrt(u * u + v * v);
            float edge = 1f - SmoothRange(0.985f, 1f, r);
            float alpha;
            if (spark) alpha = Mathf.Pow(Mathf.Clamp01(1f - r), 2.5f);
            else
            {
                float outer = Mathf.Exp(-Mathf.Pow((r - 0.967f) / 0.018f, 2f));
                float inner = Mathf.Exp(-Mathf.Pow((r - 0.88f) / 0.006f, 2f)) * 0.35f;
                float angle = Mathf.Atan2(v, u);
                float ticks = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(angle * 32f)), 20f)
                    * SmoothRange(0.85f, 0.87f, r) * (1f - SmoothRange(0.94f, 0.95f, r));
                float fill = (0.035f + 0.025f * Mathf.PerlinNoise(u * 9f + 23f, v * 9f + 7f))
                    * (1f - SmoothRange(0.8f, 0.98f, r));
                alpha = ringOnly ? outer : Mathf.Max(outer, inner, ticks * 0.65f, fill);
            }
            pixels[y * size + x] = new Color(cyan.r, cyan.g, cyan.b, alpha * edge);
        }
        texture.SetPixels(pixels);
        texture.Apply();
        string path = Folder + "/" + name + ".png";
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static float SmoothRange(float from, float to, float value)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));
    }

    private static Material MaterialAsset(string name, Shader shader)
    {
        if (shader == null) throw new InvalidOperationException("AoE shader did not import.");
        string path = Folder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        return material;
    }

    private static Material ParticleMaterial(string name, Texture2D texture)
    {
        var material = MaterialAsset(name, Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", new Color(0.5f, 1.8f, 2.5f, 1f));
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 2f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.One);
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_Cull", (float)CullMode.Off);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static ParticleSystem CreateParticles(Transform parent, string name, Material material, bool wave)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0.045f, 0f);
        go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = !wave;
        main.duration = wave ? 0.5f : 5f;
        main.playOnAwake = false;
        main.startLifetime = wave ? new ParticleSystem.MinMaxCurve(0.45f) : new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
        main.startSpeed = wave ? new ParticleSystem.MinMaxCurve(0f) : new ParticleSystem.MinMaxCurve(0.06f, 0.22f);
        main.startSize = wave ? new ParticleSystem.MinMaxCurve(4f) : new ParticleSystem.MinMaxCurve(0.035f, 0.09f);
        main.startColor = Color.white;
        main.maxParticles = wave ? 2 : 96;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Shape;
        var emission = ps.emission;
        emission.rateOverTime = wave ? 0f : 28f;
        if (wave) emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });
        var shape = ps.shape;
        shape.enabled = !wave;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 2f;
        shape.radiusThickness = 0.015f;
        var color = ps.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.12f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, wave ? AnimationCurve.EaseInOut(0f, 0.05f, 1f, 1f)
            : AnimationCurve.EaseInOut(0f, 0.7f, 1f, 0.1f));
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = material;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = wave ? ParticleSystemRenderSpace.Local : ParticleSystemRenderSpace.View;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return ps;
    }

    private static void ConfigureRenderers()
    {
        foreach (string name in new[] { "PC", "Mobile", "Web" })
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/" + name + "_Renderer.asset");
            if (renderer == null) continue;
            var feature = renderer.rendererFeatures.OfType<DecalRendererFeature>().FirstOrDefault();
            if (feature == null)
            {
                feature = ScriptableObject.CreateInstance<DecalRendererFeature>();
                feature.name = "Ground Area Decals";
                AssetDatabase.AddObjectToAsset(feature, renderer);
                renderer.rendererFeatures.Add(feature);
            }
            var data = new SerializedObject(feature);
            data.FindProperty("m_Settings.technique").enumValueIndex = 2; // Screen Space: also suitable for Web/Mobile.
            data.FindProperty("m_Settings.decalLayers").boolValue = true;
            data.FindProperty("m_Settings.maxDrawDistance").floatValue = 100f;
            data.ApplyModifiedPropertiesWithoutUndo();
            feature.SetActive(true);
            var rendererData = new SerializedObject(renderer);
            var featureMap = rendererData.FindProperty("m_RendererFeatureMap");
            featureMap.arraySize = renderer.rendererFeatures.Count;
            for (int i = 0; i < renderer.rendererFeatures.Count; i++)
            {
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(renderer.rendererFeatures[i], out string _, out long id);
                featureMap.GetArrayElementAtIndex(i).longValue = id;
            }
            rendererData.ApplyModifiedPropertiesWithoutUndo();
            renderer.SetDirty();
            EditorUtility.SetDirty(renderer);
        }
    }

    private static void ConfigureGroundReceivers()
    {
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tags.FindProperty("m_RenderingLayers");
        if (layers.arraySize < 9) layers.arraySize = 9;
        layers.GetArrayElementAtIndex(8).stringValue = "AoE Ground";
        tags.ApplyModifiedPropertiesWithoutUndo();
        int floor = LayerMask.NameToLayer("Floor");
        foreach (var renderer in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (renderer.gameObject.layer != floor) continue;
            Undo.RecordObject(renderer, "Enable ground area decals");
            renderer.renderingLayerMask |= GroundRenderingLayer;
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }
        foreach (var terrain in UnityEngine.Object.FindObjectsByType<Terrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (terrain.gameObject.layer != floor) continue;
            Undo.RecordObject(terrain, "Enable terrain area decals");
            terrain.renderingLayerMask |= GroundRenderingLayer;
            PrefabUtility.RecordPrefabInstancePropertyModifications(terrain);
        }
    }
}
