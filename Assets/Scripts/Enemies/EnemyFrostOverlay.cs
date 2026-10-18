using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A separate surface preserves the enemy's original materials and damage/selection effects.
// Created once per pooled enemy; it shares meshes, bones and one frost material.
public sealed class EnemyFrostOverlay
{
    private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
    private readonly List<Renderer> overlays = new();
    private readonly List<Renderer> sources = new();
    private readonly MaterialPropertyBlock properties = new();

    public EnemyFrostOverlay(Transform root, Material material)
    {
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        foreach (var source in renderers)
        {
            Mesh mesh;
            if (source is SkinnedMeshRenderer skin) mesh = skin.sharedMesh;
            else if (source is MeshRenderer && source.TryGetComponent<MeshFilter>(out var filter)) mesh = filter.sharedMesh;
            else continue;
            if (mesh == null) continue;

            var child = new GameObject("Slow Frost Overlay");
            child.layer = source.gameObject.layer;
            child.transform.SetParent(source.transform, false);
            Renderer overlay;
            if (source is SkinnedMeshRenderer original)
            {
                var copy = child.AddComponent<SkinnedMeshRenderer>();
                copy.sharedMesh = mesh;
                copy.bones = original.bones;
                copy.rootBone = original.rootBone;
                copy.localBounds = original.localBounds;
                copy.quality = original.quality;
                overlay = copy;
            }
            else
            {
                child.AddComponent<MeshFilter>().sharedMesh = mesh;
                overlay = child.AddComponent<MeshRenderer>();
            }

            var materials = new Material[mesh.subMeshCount];
            for (int i = 0; i < materials.Length; i++) materials[i] = material;
            overlay.sharedMaterials = materials;
            overlay.shadowCastingMode = ShadowCastingMode.Off;
            overlay.receiveShadows = false;
            overlay.lightProbeUsage = LightProbeUsage.Off;
            overlay.reflectionProbeUsage = ReflectionProbeUsage.Off;
            overlay.enabled = false;
            sources.Add(source);
            overlays.Add(overlay);
        }
    }

    public void SetOpacity(float opacity)
    {
        properties.SetFloat(OpacityId, opacity);
        for (int i = 0; i < overlays.Count; i++)
        {
            var overlay = overlays[i];
            overlay.enabled = opacity > 0.001f && sources[i].enabled;
            if (!overlay.enabled) continue;
            overlay.SetPropertyBlock(properties);
            // Keep animated facial/body blend shapes aligned with the source surface.
            if (overlay is SkinnedMeshRenderer skin && sources[i] is SkinnedMeshRenderer source)
                for (int shape = 0; shape < skin.sharedMesh.blendShapeCount; shape++)
                    skin.SetBlendShapeWeight(shape, source.GetBlendShapeWeight(shape));
        }
    }
}
