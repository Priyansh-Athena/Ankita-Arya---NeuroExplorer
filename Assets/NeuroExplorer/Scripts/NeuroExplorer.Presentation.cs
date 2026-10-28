using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace NeuroExplorer
{
    public sealed partial class NeuroExplorer
    {
        AtlasCallouts callouts;
        Camera backdropCamera;
        VisualElement canvasToolbar, selectionCard, legend;
        Label viewBadge;
        Button dayButton, nightButton, labelsButton;
        bool dayMode, showLabels=true;
        static readonly Color CaudateBlue=new Color(.35f,.57f,.91f);

        Color RegionColor(Region region)
        {
            if(!IsFocus(region))return Cortex;
            if(module==1)return new Color(.65f,.47f,.84f);
            if(region.nigra)return Amber;
            if(region.renderer.name.Contains("caudate"))return CaudateBlue;
            return Teal;
        }
        Region DefaultVisibleRegion()
        {
            if(Current.Psychiatric)return null;
            var visible=regions.Where(r=>r.renderer.enabled&&IsFocus(r));
            string preferred=module==0?"Allen_substantia_nigra_R":module==1?"Allen_anterior_parahippocampal_gyrus_R":module==2?"Allen_precentral_gyrus_R":"Allen_head_of_caudate_R";
            return visible.FirstOrDefault(r=>r.renderer.name==preferred)??visible.FirstOrDefault();
        }
        IEnumerable<Region> NamedLandmarks()
        {
            string[] ids=module==0?new[]{"Allen_substantia_nigra_L","Allen_substantia_nigra_R","Allen_putamen_L","Allen_putamen_R","Allen_head_of_caudate_L","Allen_head_of_caudate_R"}:
                module==1?new[]{"Allen_anterior_parahippocampal_gyrus_L","Allen_anterior_parahippocampal_gyrus_R","Allen_posterior_parahippocampal_gyrus_L","Allen_posterior_parahippocampal_gyrus_R"}:
                module==2?new[]{"Allen_precentral_gyrus_L","Allen_precentral_gyrus_R"}:
                new[]{"Allen_putamen_L","Allen_putamen_R","Allen_head_of_caudate_L","Allen_head_of_caudate_R"};
            return ids.Select(id=>regions.FirstOrDefault(r=>r.renderer.name==id)).Where(r=>r!=null);
        }

        void RefreshCallouts()
        {
            if(callouts==null)return;
            var entries=new List<AtlasCallouts.Entry>();
            bool anatomy=Current.Psychiatric?view==0:view<3;
            if(anatomy)
            {
                var labeled=new List<Region>();
                if(view==2)labeled.AddRange(NamedLandmarks());
                if(selected!=null&&!labeled.Contains(selected))labeled.Add(selected);
                foreach(var item in labeled)
                {
                    Region region=item;
                    entries.Add(new AtlasCallouts.Entry {
                        Text=region.label, SourceId=region.renderer.name, Target=region.renderer,
                        Anchor=()=>region.anchor!=null?region.anchor.position:model.TransformPoint(region.center),
                        Visible=()=>showLabels&&model.gameObject.activeSelf&&region.renderer.enabled,
                        Select=()=>Select(region),Color=RegionColor(region),Selected=selected==region
                    });
                }
                if(selected!=null&&selectionCard!=null)selectionCard.style.borderLeftColor=RegionColor(selected);
            }
            else if(module==0)
            {
                entries.Add(new AtlasCallouts.Entry {Text="Presynaptic terminal",SourceId="illustration:presynaptic-terminal",Anchor=()=>synapse.root.TransformPoint(new Vector3(-.87f,.25f,0)),Visible=()=>showLabels,Color=Amber});
                entries.Add(new AtlasCallouts.Entry {Text="Postsynaptic receptors",SourceId="illustration:postsynaptic-receptors",Anchor=()=>synapse.root.TransformPoint(new Vector3(.36f,-.1f,-.37f)),Visible=()=>showLabels,Color=Teal});
            }
            else
            {
                int currentModule=module;
                foreach(var note in illustrations.Labels[module])
                {
                    var annotation=note;
                    entries.Add(new AtlasCallouts.Entry {
                        Text=annotation.text,SourceId="illustration:"+module+":"+annotation.text,
                        Anchor=()=>illustrations.Roots[currentModule].TransformPoint(annotation.point),
                        Visible=()=>showLabels&&(currentModule!=1||comparison),Color=Teal
                    });
                }
                if(module==1)entries.Add(new AtlasCallouts.Entry {Text="Neuron cutaway",SourceId="illustration:neuron-cutaway",Anchor=()=>illustrations.Roots[1].TransformPoint(new Vector3(1.45f,0,0)),Visible=()=>showLabels,Color=Cortex});
            }
            callouts.Bind(entries);
        }
        void SetDayTheme(bool value,bool persist)
        {
            dayMode=value;root.EnableInClassList("day",value);
            dayButton.EnableInClassList("active",value);nightButton.EnableInClassList("active",!value);
            var color=value?new Color(.91f,.935f,.96f):new Color(.045f,.066f,.10f);
            viewer.backgroundColor=color;backdropCamera.backgroundColor=color;callouts.SetDay(value);
            if(persist){PlayerPrefs.SetInt("NeuroExplorer.DayMode",value?1:0);PlayerPrefs.Save();}
        }
        void SetLabelsVisible(bool value)
        {showLabels=value;labelsButton.text=value?"Labels on":"Labels off";RefreshCallouts();}
        void UpdateLegend(bool anatomy)
        {
            legend.Clear();
            if(!anatomy){Text(legend,"Original teaching illustration","legend-label");return;}
            if(Current.Psychiatric){LegendItem("Reference anatomy",Cortex);return;}
            if(module==0)LegendItem("Substantia nigra",Amber);
            if(module==0||module==3){LegendItem("Putamen",Teal);LegendItem("Caudate",CaudateBlue);}
            if(module==1)LegendItem("Medial temporal landmarks",new Color(.65f,.47f,.84f));
            if(module==2)LegendItem("Motor cortex landmark",Teal);
        }
        void LegendItem(string label,Color color)
        {
            var item=Add<VisualElement>(legend,"legend-item");
            var dot=Add<VisualElement>(item,"legend-dot");dot.style.backgroundColor=color;
            Text(item,label,"legend-label");
        }
    }
}
