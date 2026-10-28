using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer.Editor
{
    // Unity 6000.5 needs a serialized panel to collect ICU data for the player.
    [InitializeOnLoad]
    public sealed class PlayerUiAssets : IPreprocessBuildWithReport
    {
        public const string Path="Assets/NeuroExplorer/Resources/ExplorerPanelSettings.asset";
        public int callbackOrder=>-100;
        static PlayerUiAssets(){EditorApplication.delayCall+=PrepareWhenIdle;}
        static void PrepareWhenIdle()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating||BuildPipeline.isBuildingPlayer)
            {EditorApplication.delayCall+=PrepareWhenIdle;return;}
            if(!EditorApplication.isPlayingOrWillChangePlaymode)Prepare();
        }
        [MenuItem("NeuroExplorer/Prepare player UI assets")]
        public static void Prepare()
        {
            var panel=AssetDatabase.LoadAssetAtPath<PanelSettings>(Path);
            if(panel==null)
            {
                panel=ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel,Path);
            }
            panel.themeStyleSheet=AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/NeuroExplorer/Resources/ExplorerTheme.tss");
            panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution=new Vector2Int(1600,900);
            panel.screenMatchMode=PanelScreenMatchMode.MatchWidthOrHeight;panel.match=.5f;
            EditorUtility.SetDirty(panel);AssetDatabase.SaveAssets();
            var serialized=new SerializedObject(panel);
            var icu=serialized.FindProperty("m_ICUDataAsset");
            if(icu==null||icu.objectReferenceValue==null)
                throw new BuildFailedException("ExplorerPanelSettings has no ICU text data. Reimport the asset in this Unity editor before building.");
            if(panel.themeStyleSheet==null)throw new BuildFailedException("ExplorerTheme is missing from the player panel.");
        }
        public void OnPreprocessBuild(BuildReport report)
        {
            Prepare();
            var atlas=AssetImporter.GetAtPath("Assets/NeuroExplorer/Resources/Anatomy/HraBrain.fbx") as ModelImporter;
            if(atlas==null||!atlas.isReadable)
                throw new BuildFailedException("The HRA brain model needs Read/Write enabled for runtime MeshCollider selection in WebGL.");
        }
    }
}
