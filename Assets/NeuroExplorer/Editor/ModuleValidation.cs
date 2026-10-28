using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer.Editor
{
    [InitializeOnLoad]
    public static class ModuleValidation
    {
        const string Request="Temp/ModuleValidation.request", Output="Artifacts/NeuroExplorer/Modules";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static double next;
        static int step, errors;
        static bool listening;
        static ModuleValidation(){EditorApplication.update+=Tick;}
        [MenuItem("NeuroExplorer/Validate all nine lessons")]
        public static void Run(){File.WriteAllText(Request,"run");}
        static void Log(string message,string stack,LogType type)
        {if(type==LogType.Exception||type==LogType.Error)errors++;}
        static object Field(NeuroExplorer app,string name)=>typeof(NeuroExplorer).GetField(name,Private).GetValue(app);
        static void Set(NeuroExplorer app,string name,object value)=>typeof(NeuroExplorer).GetField(name,Private).SetValue(app,value);
        static void Call(NeuroExplorer app,string name,params object[] args)=>typeof(NeuroExplorer).GetMethod(name,Private).Invoke(app,args);
        static void Require(bool result,string message){if(!result)throw new InvalidOperationException(message);}
        static void Tick()
        {
            if(!File.Exists(Request)||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(!EditorApplication.isPlaying)
            {
                if(!EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.isPlaying=true;
                return;
            }
            var app=UnityEngine.Object.FindAnyObjectByType<NeuroExplorer>();if(app==null)return;
            if(Field(app,"root")==null){EditorApplication.isPlaying=false;next=0;step=0;return;}
            if(!listening){Application.logMessageReceived+=Log;listening=true;}
            if(next==0){next=EditorApplication.timeSinceStartup+4;Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Nine-lesson runtime validation\n");return;}
            if(EditorApplication.timeSinceStartup<next)return;
            try
            {
                int module=step/4,phase=step%4;
                if(module>=9)
                {
                    File.AppendAllText(Output+"/validation.txt","Runtime errors observed: "+errors+"\nCompleted: all nine modules, region views, mechanism views, source links, and quiz data checked.\n");
                    Require(errors==0,"Runtime errors observed during validation");
                    Finish();return;
                }
                if(phase==0){Call(app,"OpenModule",module);Call(app,"SetView",2);}
                if(phase==1)
                {
                    var definition=ModuleCatalog.All[module];
                    Require((int)Field(app,"module")==module,"Module selection did not update");
                    Require(definition.Stages.Length==4&&definition.Quiz.Length==3,"Invalid lesson structure");
                    foreach(var q in definition.Quiz)Require(q.Options.Length==3&&q.Correct>=0&&q.Correct<3&&!string.IsNullOrWhiteSpace(q.Explanation),"Invalid quiz entry");
                    Require(Uri.IsWellFormedUriString(definition.SourceUrl,UriKind.Absolute),"Invalid reference link");
                    Require(((Transform)Field(app,"model")).GetComponentsInChildren<LineRenderer>(true).All(p=>module==0||!p.gameObject.activeSelf),"Parkinson's pathways leaked into another module");
                    if(module<4)Require(((Transform)Field(app,"model")).GetComponentsInChildren<MeshRenderer>().Any(r=>r.enabled),"Focused atlas view is empty");
                    ScreenCapture.CaptureScreenshot(Output+"/"+module.ToString("00")+"-focus.png");
                    Set(app,"comparison",true);Call(app,"SetView",3);
                }
                if(phase==2)
                {
                    Set(app,"tab",4);Call(app,"ShowLesson");
                    var lesson=(VisualElement)Field(app,"lesson");
                    Require(lesson.Query<Label>().ToList().Any(l=>l.text==ModuleCatalog.All[module].Quiz[0].Prompt),"Wrong quiz shown");
                    Set(app,"tab",0);Call(app,"ShowLesson");
                    ScreenCapture.CaptureScreenshot(Output+"/"+module.ToString("00")+"-mechanism.png");
                }
                if(phase==3)
                {
                    Require(((Camera)Field(app,"viewer")).enabled,"Viewer camera is disabled");
                    for(int stage=0;stage<4;stage++)
                    {
                        Set(app,"clock",stage*9f);Set(app,"lastStage",-1);Call(app,"ApplySequence");
                        Require((int)Field(app,"view")==stage,"Guided lesson routed to the wrong view");
                        Require((bool)Field(app,"comparison")== (stage==3),"Guided comparison state is wrong");
                    }
                    var answers=(int[,])Field(app,"choices");
                    answers[module,0]=ModuleCatalog.All[module].Quiz[0].Correct;
                    if(module<8)Require(answers[module+1,0]==-1,"Answers leaked into an unvisited lesson");
                    File.AppendAllText(Output+"/validation.txt",module+": "+ModuleCatalog.All[module].Title+" — passed\n");
                }
                step++;next=EditorApplication.timeSinceStartup+1.25;
            }
            catch(Exception ex)
            {
                File.AppendAllText(Output+"/validation.txt","FAILED: "+ex+"\n");Finish();
            }
        }
        static void Finish()
        {
            Application.logMessageReceived-=Log;listening=false;
            File.Delete(Request);EditorApplication.isPlaying=false;next=0;step=0;errors=0;
        }
    }
}
