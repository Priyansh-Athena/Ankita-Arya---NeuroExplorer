using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer.Editor
{
    // Opt-in runtime smoke check. No automatic action without the local request file.
    [InitializeOnLoad]
    public static class AtlasValidation
    {
        const string Request = "Temp/AtlasValidation.request";
        const string Output = "Artifacts/NeuroExplorer";
        static double next;
        static int step;
        static AtlasValidation() { EditorApplication.update += Tick; }
        [MenuItem("NeuroExplorer/Validate atlas and capture views")]
        public static void RequestValidation() { Directory.CreateDirectory("Temp"); File.WriteAllText(Request, "run"); }
        static void Tick()
        {
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (!EditorApplication.isPlaying)
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = true;
                return;
            }
            var app = Object.FindAnyObjectByType<NeuroExplorer>();
            if (app == null) return;
            // A script hot reload cannot restore the runtime-built tree; restart Play.
            if (typeof(NeuroExplorer).GetField("stageSubtitle", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(app) == null)
            { EditorApplication.isPlaying = false; next = 0; step = 0; return; }
            if (next == 0) { next = EditorApplication.timeSinceStartup + 4; return; }
            if (EditorApplication.timeSinceStartup < next) return;
            Directory.CreateDirectory(Output);
            if (step == 0)
            {
                var camera = app.GetComponentsInChildren<Camera>().First(c => c.name == "Atlas camera");
                var ui = app.GetComponent<UIDocument>();
                int meshes = app.GetComponentsInChildren<MeshCollider>(true).Length;
                bool supported = Resources.Load<Shader>("Anatomy/AtlasSurface").isSupported;
                File.WriteAllText(Output + "/validation.txt", "Atlas mesh colliders: " + meshes + "\nShader supported: " + supported + "\nCamera enabled: " + camera.enabled + "\nCamera rect: " + camera.rect + "\nUI bounds: " + ui.rootVisualElement.worldBound + "\n");
                ScreenCapture.CaptureScreenshot(Output + "/01-whole-brain.png");
            }
            else if (step <= 3)
            {
                typeof(NeuroExplorer).GetMethod("SetView", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(app,new object[]{step});
            }
            else if (step <= 6)
            {
                int view = step - 3;
                typeof(NeuroExplorer).GetMethod("SetView", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(app,new object[]{view});
                ScreenCapture.CaptureScreenshot(Output + "/0" + (view+1) + "-view.png");
            }
            else
            {
                File.AppendAllText(Output + "/validation.txt", "Completed: all four view modes rendered and captured.\n");
                File.Delete(Request);
                EditorApplication.isPlaying = false;
                step = 0; next = 0;
                return;
            }
            step++; next = EditorApplication.timeSinceStartup + 2;
        }
    }
}
