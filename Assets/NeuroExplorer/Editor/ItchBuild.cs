using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NeuroExplorer.Editor
{
    [InitializeOnLoad]
    public static class ItchBuild
    {
        const string Request="Temp/ItchBuild.request";
        const string Report="Artifacts/ItchIO/player-build.txt";
        static ItchBuild(){EditorApplication.update+=Tick;}
        [MenuItem("NeuroExplorer/Build fixed itch.io player")]
        public static void Run(){File.WriteAllText(Request,"build");}
        static void Tick()
        {
            if(!File.Exists(Request)||EditorApplication.isCompiling||EditorApplication.isUpdating||BuildPipeline.isBuildingPlayer)return;
            if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;return;}
            File.Delete(Request);Directory.CreateDirectory("Artifacts/ItchIO");
            File.WriteAllText(Report,"BUILDING: WebGL player with serialized UI panel and ICU text data.\n");
            try
            {
                PlayerUiAssets.Prepare();
                var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                if(scenes.Length==0)throw new InvalidOperationException("No enabled build scenes.");
                var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes=scenes,target=BuildTarget.WebGL,
                    locationPathName="Artifacts/ItchIO/WebGL",options=BuildOptions.None
                });
                File.WriteAllText(Report,result.summary.result+"\nErrors: "+result.summary.totalErrors+"\nDuration: "+result.summary.totalTime+"\nPanel and ICU assets: "+PlayerUiAssets.Path+"\n");
            }
            catch(Exception ex){File.WriteAllText(Report,"FAILED\n"+ex);Debug.LogException(ex);}
        }
    }
}
