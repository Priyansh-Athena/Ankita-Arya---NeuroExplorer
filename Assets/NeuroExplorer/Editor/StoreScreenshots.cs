using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer.Editor
{
    // Opt-in captures of the running application, with its actual UI and models.
    [InitializeOnLoad]
    public static class StoreScreenshots
    {
        const string Request="Temp/StoreScreenshots.request";
        const string Output="Artifacts/ItchIO/Screenshots";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static double next;
        static int shot;
        static bool capturePending,started,wasPlaying;
        static readonly string[] Names={"01-brain-atlas-day","02-parkinsons-pathway-night","03-parkinsons-synapse-night","04-alzheimers-neuron-night","05-als-motor-unit-night","06-huntingtons-dna-night","07-schizophrenia-example-night","08-depression-example-night","09-anxiety-cycle-night","10-bipolar-states-night","11-dissociation-example-night","12-brain-atlas-night"};
        static StoreScreenshots(){EditorApplication.update+=Tick;}
        [MenuItem("NeuroExplorer/Capture itch.io screenshots")]
        public static void Run(){File.WriteAllText(Request,"capture");}
        static void Set(NeuroExplorer app,string name,object value)=>typeof(NeuroExplorer).GetField(name,Private).SetValue(app,value);
        static void Call(NeuroExplorer app,string name,params object[] args)=>typeof(NeuroExplorer).GetMethod(name,Private).Invoke(app,args);
        static void Tick()
        {
            if(!File.Exists(Request)||BuildPipeline.isBuildingPlayer||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(!started){started=true;wasPlaying=EditorApplication.isPlaying;Directory.CreateDirectory(Output);}
            if(!EditorApplication.isPlaying)
            {
                if(!EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.isPlaying=true;
                next=EditorApplication.timeSinceStartup+5;return;
            }
            if(EditorApplication.timeSinceStartup<next)return;
            var app=UnityEngine.Object.FindAnyObjectByType<NeuroExplorer>();if(app==null)return;
            if(typeof(NeuroExplorer).GetField("root",Private).GetValue(app)==null)
            {EditorApplication.isPlaying=false;started=false;shot=0;capturePending=false;next=0;return;}
            try
            {
                if(capturePending)
                {
                    ScreenCapture.CaptureScreenshot(Output+"/"+Names[shot]+".png",2);
                    shot++;capturePending=false;next=EditorApplication.timeSinceStartup+1;return;
                }
                if(shot>=Names.Length)
                {
                    File.WriteAllText(Output+"/README.txt","12 direct Unity runtime screenshots. Teaching illustrations are conceptual, not diagnostic simulations.\nCaptured "+DateTime.Now.ToString("yyyy-MM-dd HH:mm")+"\n");
                    File.Delete(Request);shot=0;next=0;started=false;
                    if(!wasPlaying)EditorApplication.isPlaying=false;
                    return;
                }
                int module=shot<3||shot==11?0:shot-2;
                int view=shot==0||shot==11?0:shot==1?2:3;
                Call(app,"OpenModule",module);Call(app,"SetDayTheme",shot==0,false);
                Set(app,"playing",false);Set(app,"motionPlaying",false);Set(app,"phase",.38f);
                Set(app,"clock",view*9f);Set(app,"lastStage",view);Set(app,"exampleIndex",view);
                ((Slider)typeof(NeuroExplorer).GetField("timeline",Private).GetValue(app)).SetValueWithoutNotify(view*9f);
                Set(app,"comparison",view==3);Set(app,"yaw",-30f);Set(app,"pitch",12f);
                Call(app,"SetView",view);Call(app,"ShowLesson");Call(app,"SetLabelsVisible",true);
                capturePending=true;next=EditorApplication.timeSinceStartup+1;
            }
            catch(Exception ex)
            {
                File.WriteAllText(Output+"/capture-error.txt",ex.ToString());File.Delete(Request);
                started=false;capturePending=false;shot=0;next=0;
                if(!wasPlaying)EditorApplication.isPlaying=false;
                Debug.LogException(ex);
            }
        }
    }
}
