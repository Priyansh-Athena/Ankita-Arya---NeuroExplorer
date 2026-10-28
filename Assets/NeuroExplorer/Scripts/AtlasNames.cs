using System.Collections.Generic;
using UnityEngine;

namespace NeuroExplorer
{
    public static class AtlasNames
    {
        static readonly Dictionary<string,string> labels = Load();
        static Dictionary<string,string> Load()
        {
            var result=new Dictionary<string,string>();
            var csv=Resources.Load<TextAsset>("Anatomy/AtlasLabels");
            if(csv==null)return result;
            foreach(string row in csv.text.Split('\n'))
            {
                var cells=row.Trim().Split(new[]{','},3);
                if(cells.Length==3&&cells[0]!="node_name")result[cells[0]]=cells[2].Trim('"','\r');
            }
            return result;
        }
        public static bool HasCrosswalk(string id)=>labels.ContainsKey(id);
        public static string Display(string id)
        {
            string text;
            if(!labels.TryGetValue(id,out text))text=id.Replace("Allen_","").Replace("VH_F_","").Replace("_"," ");
            bool left=id.EndsWith("_L"),right=id.EndsWith("_R");
            if(left||right)
            {
                if(text.EndsWith(" L")||text.EndsWith(" R"))text=text.Substring(0,text.Length-2);
                if(text.StartsWith("left "))text=text.Substring(5);
                if(text.StartsWith("right "))text=text.Substring(6);
            }
            text=char.ToUpperInvariant(text[0])+text.Substring(1);
            return text+(left?" · left":right?" · right":"");
        }
    }
}
