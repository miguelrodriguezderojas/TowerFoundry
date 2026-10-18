using UnityEditor;
using UnityEngine;

public static class EnemySlowVisualSetup
{
    private const string SettingsPath = "Assets/Resources/EnemySlowVisualSettings.asset";

    [MenuItem("Tools/Tower Foundry/Create or Repair Enemy Slow Visuals")]
    public static void CreateOrRepairAssets()
    {
        var settings = AssetDatabase.LoadAssetAtPath<EnemySlowVisualSettings>(SettingsPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<EnemySlowVisualSettings>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
        }
        if (settings.frostMaterial == null)
            settings.frostMaterial = GetOrCreateMaterial("EnemyFrost", "TowerFoundry/Enemy Frost");
        if (settings.particleMaterial == null)
            settings.particleMaterial = GetOrCreateMaterial("EnemyIceFragment", "TowerFoundry/Enemy Ice Fragment");
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
    }

    private static Material GetOrCreateMaterial(string name, string shaderName)
    {
        string path = $"Assets/Resources/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        var shader = Shader.Find(shaderName);
        if (shader == null) throw new System.InvalidOperationException($"Missing shader: {shaderName}");
        material = new Material(shader) { name = name };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
