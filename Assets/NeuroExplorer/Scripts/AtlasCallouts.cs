using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer
{
    // Layout and leader lines share the same bound renderer/anchor; text never floats independently.
    public sealed class AtlasCallouts : VisualElement
    {
        public sealed class Entry
        {
            public string Text, SourceId;
            public Renderer Target;
            public Func<Vector3> Anchor;
            public Func<bool> Visible;
            public Action Select;
            public Color Color;
            public bool Selected;
            public bool Drawn=>drawn;
            public Rect LabelBounds=>button.worldBound;
            public bool Occluded { get; internal set; }
            internal Button button;
            internal Vector2 target, end;
            internal bool drawn;
        }
        public readonly List<Entry> Entries=new List<Entry>();
        bool day;
        public AtlasCallouts()
        {
            name="anatomy-callouts";pickingMode=PickingMode.Ignore;
            style.position=Position.Absolute;style.left=0;style.right=0;style.top=0;style.bottom=0;
            generateVisualContent+=Paint;
        }
        public void Bind(IEnumerable<Entry> entries)
        {
            Clear();Entries.Clear();
            foreach(var entry in entries)
            {
                Entries.Add(entry);
                entry.button=new Button(()=>entry.Select?.Invoke()){text=entry.Text,tooltip=entry.SourceId};
                entry.button.AddToClassList("atlas-callout");
                entry.button.style.borderLeftColor=entry.Color;
                entry.button.EnableInClassList("selected",entry.Selected);
                Add(entry.button);
            }
        }
        public void SetDay(bool value){day=value;MarkDirtyRepaint();}
        public bool ContainsControl(Vector2 panelPoint)
        {return Entries.Any(e=>e.drawn&&e.button.worldBound.Contains(panelPoint));}
        public void Layout(Camera camera)
        {
            float width=resolvedStyle.width,height=resolvedStyle.height;
            if(!(width>1&&height>1))return;
            var left=new List<Entry>();var right=new List<Entry>();
            foreach(var entry in Entries)
            {
                entry.drawn=false;
                bool show=entry.Visible==null||entry.Visible();
                Vector3 world=entry.Anchor();
                Vector3 direction=world-camera.transform.position;
                entry.Occluded=entry.Target!=null&&Physics.Raycast(camera.transform.position,direction.normalized,out var hit,direction.magnitude+.01f,1<<30)&&hit.collider.transform!=entry.Target.transform;
                entry.button.text=entry.Text+(entry.Occluded?" (hidden)":"");
                Vector3 p=camera.WorldToViewportPoint(world);
                show&=p.z>camera.nearClipPlane&&p.x>=0&&p.x<=1&&p.y>=0&&p.y<=1;
                entry.button.style.display=show?DisplayStyle.Flex:DisplayStyle.None;
                if(!show)continue;
                entry.target=new Vector2(p.x*width,(1-p.y)*height);
                (p.x<.5f?left:right).Add(entry);
            }
            // Balance crowded columns, then keep each column ordered by its actual anchor height.
            int capacity=Mathf.Max(1,Mathf.FloorToInt((height-112)/49));
            while(left.Count>capacity&&right.Count<capacity){right.Add(left[left.Count-1]);left.RemoveAt(left.Count-1);}
            while(right.Count>capacity&&left.Count<capacity){left.Add(right[right.Count-1]);right.RemoveAt(right.Count-1);}
            Place(left,true,width,height);Place(right,false,width,height);
            MarkDirtyRepaint();
        }
        void Place(List<Entry> entries,bool left,float width,float height)
        {
            entries.Sort((a,b)=>a.target.y.CompareTo(b.target.y));
            const float boxHeight=40,gap=9;
            float boxWidth=Mathf.Min(210,width*.29f);
            float top=58,bottom=height-45;
            float next=top;
            for(int i=0;i<entries.Count;i++)
            {
                var entry=entries[i];
                float maxY=bottom-(entries.Count-i)*(boxHeight+gap);
                float y=Mathf.Max(next,Mathf.Min(entry.target.y-boxHeight*.5f,maxY));
                y=Mathf.Clamp(y,top,Mathf.Max(top,height-boxHeight-12));
                float x=left?12:width-boxWidth-12;
                entry.button.style.left=x;entry.button.style.top=y;
                entry.button.style.width=boxWidth;entry.button.style.height=boxHeight;
                entry.end=new Vector2(left?x+boxWidth:x,y+boxHeight*.5f);
                entry.drawn=true;next=y+boxHeight+gap;
            }
        }
        void Paint(MeshGenerationContext context)
        {
            var painter=context.painter2D;
            foreach(var entry in Entries)
            {
                if(!entry.drawn)continue;
                painter.strokeColor=day?new Color(.23f,.38f,.48f,.65f):new Color(.58f,.74f,.83f,.65f);
                painter.lineWidth=entry.Selected?1.8f:1.1f;
                painter.BeginPath();painter.MoveTo(entry.end);
                painter.LineTo(new Vector2(entry.end.x+(entry.target.x>entry.end.x?14:-14),entry.end.y));
                Vector2 elbow=new Vector2(entry.end.x+(entry.target.x>entry.end.x?14:-14),entry.end.y);
                if(!entry.Occluded){painter.LineTo(entry.target);painter.Stroke();}
                else
                {
                    painter.Stroke();float length=(entry.target-elbow).magnitude;
                    for(float d=0;d<length;d+=9)
                    {painter.BeginPath();painter.MoveTo(Vector2.Lerp(elbow,entry.target,d/length));painter.LineTo(Vector2.Lerp(elbow,entry.target,Mathf.Min(d+4,length)/length));painter.Stroke();}
                }
                painter.fillColor=entry.Color;painter.BeginPath();painter.Arc(entry.target,3,0,360);painter.Fill();
            }
        }
    }
}
