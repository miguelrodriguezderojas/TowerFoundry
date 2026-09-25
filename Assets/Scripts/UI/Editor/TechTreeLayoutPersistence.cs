using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Apply the authored tech tree to scene objects outside Play Mode's temporary copy.</summary>
[InitializeOnLoad]
internal static class TechTreeLayoutPersistence
{
    static TechTreeLayoutPersistence()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode && state != PlayModeStateChange.EnteredEditMode)
            return;

        // Rebuild before the play snapshot and again after Unity restores it. The latter
        // also picks up prerequisite asset edits made during play. Scene traversal includes
        // inactive workbenches, but excludes prefab assets and Prefab Mode preview scenes.
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded || EditorSceneManager.IsPreviewScene(scene)) continue;

            foreach (var root in scene.GetRootGameObjects())
            foreach (var tree in root.GetComponentsInChildren<TechTreeUI>(true))
            {
                try
                {
                    if (!tree.Rebuild()) continue;

                    // Rebuild updates card bindings, connections and the workbench card list,
                    // as well as transforms. Persist prefab instance overrides for all of them.
                    foreach (var component in tree.GetComponentsInChildren<Component>(true))
                    {
                        if (component == null) continue;
                        EditorUtility.SetDirty(component);
                        if (PrefabUtility.IsPartOfPrefabInstance(component))
                            PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                        if (component is Transform)
                        {
                            EditorUtility.SetDirty(component.gameObject);
                            if (PrefabUtility.IsPartOfPrefabInstance(component.gameObject))
                                PrefabUtility.RecordPrefabInstancePropertyModifications(component.gameObject);
                        }
                    }
                    EditorSceneManager.MarkSceneDirty(scene);
                }
                catch (System.Exception exception)
                {
                    Debug.LogException(exception, tree);
                }
            }
        }
        SceneView.RepaintAll();
    }
}
