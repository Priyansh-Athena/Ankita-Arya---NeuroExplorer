using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NeuroExplorer.Editor
{
    public static class NeuroExplorerSetup
    {
        [MenuItem("NeuroExplorer/Create dedicated scene")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            const string path = "Assets/NeuroExplorer/NeuroExplorer.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
            {
                EditorSceneManager.OpenScene(path);
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("NeuroExplorer application").AddComponent<NeuroExplorer>();
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        }
    }
}
