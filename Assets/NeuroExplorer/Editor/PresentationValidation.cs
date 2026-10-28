using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer.Editor
{
    [InitializeOnLoad]
    public static class PresentationValidation
    {
        [Serializable] sealed class Manifest { public string source;public int faces;public MeshEntry[] meshes; }
        [Serializable] sealed class MeshEntry { public string id,anchor; }
        const string Request="Temp/PresentationValidation.request",Output="Artifacts/NeuroExplorer/Presentation";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static int step,phase,errors;
        static double next;
        static bool listening;
        static PresentationValidation(){EditorApplication.update+=Tick;}
        [MenuItem("NeuroExplorer/Audit labels and both UI themes")]
        public static void Run(){File.WriteAllText(Request,"run");}
        static object Field(object obj,string name)=>obj.GetType().GetField(name,Private|BindingFlags.Public).GetValue(obj);
        static void Set(NeuroExplorer app,string name,object value)=>typeof(NeuroExplorer).GetField(name,Private).SetValue(app,value);
        static void Call(NeuroExplorer app,string name,params object[] args)=>typeof(NeuroExplorer).GetMethod(name,Private).Invoke(app,args);
        static void Require(bool result,string text){if(!result)throw new InvalidOperationException(text);}
        static void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception)errors++;}
        static void Tick()
        {
            if(!File.Exists(Request)||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(!EditorApplication.isPlaying){if(!EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.isPlaying=true;return;}
            var app=UnityEngine.Object.FindAnyObjectByType<NeuroExplorer>();if(app==null)return;
            if(Field(app,"root")==null||Field(app,"callouts")==null){EditorApplication.isPlaying=false;next=0;step=0;phase=0;return;}
            if(!listening){Application.logMessageReceived+=Log;listening=true;}
            if(next==0)
            {
                Directory.CreateDirectory(Output);File.WriteAllText(Output+"/audit.txt","Label, source geometry, theme, view-switching and rotation audit\n");
                next=EditorApplication.timeSinceStartup+4;return;
            }
            if(EditorApplication.timeSinceStartup<next)return;
            try
            {
                if(step>=144)
                {
                    Require(errors==0,"Runtime errors: "+errors);
                    File.AppendAllText(Output+"/audit.txt","PASS: 144 combinations (9 lessons × 4 views × 2 themes × 2 rotations).\nRuntime errors: 0\n");Finish();return;
                }
                int module=step/16,variant=step%16,view=variant/4;
                bool day=variant%4>=2,rotated=variant%2==1;
                if(phase==0)
                {
                    if(variant==0)Call(app,"OpenModule",module);
                    Call(app,"SetDayTheme",day,false);Call(app,"SetLabelsVisible",true);
                    Set(app,"yaw",rotated?125f:-30f);Set(app,"pitch",rotated?-25f:12f);
                    Set(app,"comparison",view==3&&!rotated);Call(app,"SetView",view);
                    if(module==0&&view==2&&!rotated)
                    {
                        var list=(IEnumerable)Field(app,"regions");
                        foreach(var r in list)
                            if(((Renderer)Field(r,"renderer")).name=="Allen_body_of_caudate_L"){Call(app,"Select",r);break;}
                    }
                    if(step==0)AuditSource(app);
                    phase=1;next=EditorApplication.timeSinceStartup+.35;return;
                }
                var overlay=(AtlasCallouts)Field(app,"callouts");var model=(Transform)Field(app,"model");
                bool atlas=module<4?view<3:view==0;
                Require(model.gameObject.activeSelf==atlas,"Wrong model active after view change");
                Require(((VisualElement)Field(app,"root")).ClassListContains("day")==day,"Theme class not updated");
                foreach(var e in overlay.Entries.Where(e=>e.Target!=null))
                {
                    Require(e.SourceId==e.Target.name,"Label attached to another mesh");
                    Require(e.Text==AtlasNames.Display(e.SourceId),"Label differs from source name");
                    if(e.Drawn)Require(e.Target.enabled&&e.Target.gameObject.activeInHierarchy,"Label drawn for hidden mesh");
                }
                var selected=Field(app,"selected");
                if(atlas&&selected!=null)
                {
                    var renderer=(Renderer)Field(selected,"renderer");
                    Require(renderer.enabled,"Selection card refers to a hidden mesh");
                    Require(((Label)Field(app,"selectionName")).text==AtlasNames.Display(renderer.name),"Stale selection card text");
                    Require(overlay.Entries.Any(e=>e.SourceId==renderer.name&&e.Selected),"Selected mesh is absent from callouts");
                }
                if(!atlas)Require(overlay.Entries.All(e=>e.Target==null),"Anatomical labels leaked into conceptual scene");
                if(module==0&&view==2)Require(overlay.Entries.Any(e=>e.SourceId=="Allen_putamen_L")&&overlay.Entries.Any(e=>e.SourceId=="Allen_putamen_R"),"Bilateral pathway labels missing");
                var drawn=overlay.Entries.Where(e=>e.Drawn).ToArray();
                for(int a=0;a<drawn.Length;a++)for(int b=a+1;b<drawn.Length;b++)Require(!drawn[a].LabelBounds.Overlaps(drawn[b].LabelBounds),"Overlapping callout boxes");
                if(!rotated&&view==2&&module<4 || !rotated&&view==3)
                    ScreenCapture.CaptureScreenshot(Output+"/"+module.ToString("00")+"-view"+view+"-"+(day?"day":"night")+".png");
                if(variant==15)File.AppendAllText(Output+"/audit.txt",ModuleCatalog.All[module].Title+": all views/themes/rotations passed\n");
                step++;phase=0;next=EditorApplication.timeSinceStartup+.02;
            }
            catch(Exception ex){File.AppendAllText(Output+"/audit.txt","FAILED: "+ex+"\n");Finish();}
        }
        static void AuditSource(NeuroExplorer app)
        {
            var manifest=JsonUtility.FromJson<Manifest>(Resources.Load<TextAsset>("Anatomy/AtlasManifest").text);
            var model=(Transform)Field(app,"model");var renderers=model.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r.GetComponent<MeshCollider>()!=null).ToArray();
            Require(renderers.Length==manifest.meshes.Length,"Imported mesh count differs from source manifest: "+renderers.Length+" vs "+manifest.meshes.Length);
            foreach(var item in manifest.meshes)
            {
                var renderer=renderers.FirstOrDefault(r=>r.name==item.id);
                Require(renderer!=null,"Missing source mesh: "+item.id);
                Require(renderer.transform.Find(item.anchor)!=null,"Missing real surface anchor: "+item.id);
            }
            int mapped=renderers.Count(r=>AtlasNames.HasCrosswalk(r.name));
            File.AppendAllText(Output+"/audit.txt",renderers.Length+" source mesh IDs and real surface anchors verified; "+manifest.faces+" source faces.\n"+mapped+" mesh labels have crosswalk rows; others use original source node names with explicit laterality.\n");
        }
        static void Finish(){Application.logMessageReceived-=Log;listening=false;File.Delete(Request);EditorApplication.isPlaying=false;next=0;step=0;phase=0;errors=0;}
    }
}
