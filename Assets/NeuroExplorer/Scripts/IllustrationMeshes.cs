using System.Collections.Generic;
using UnityEngine;

namespace NeuroExplorer
{
    internal static class IllustrationMeshes
    {
        public static Mesh RoundedBox()
        {
            const int segments=6;const float radius=.075f;
            var vertices=new List<Vector3>();var normals=new List<Vector3>();var triangles=new List<int>();
            foreach(var normal in new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back})
            {
                Vector3 helper=Mathf.Abs(Vector3.Dot(normal,Vector3.up))>.9f?Vector3.forward:Vector3.up;
                Vector3 tangent=Vector3.Cross(helper,normal).normalized,bitangent=Vector3.Cross(normal,tangent);
                int start=vertices.Count;
                for(int y=0;y<=segments;y++)for(int x=0;x<=segments;x++)
                {
                    Vector3 p=normal*.5f+tangent*(x/(float)segments-.5f)+bitangent*(y/(float)segments-.5f);
                    Vector3 inner=new Vector3(Mathf.Clamp(p.x,-.5f+radius,.5f-radius),Mathf.Clamp(p.y,-.5f+radius,.5f-radius),Mathf.Clamp(p.z,-.5f+radius,.5f-radius));
                    Vector3 n=(p-inner).normalized;vertices.Add(inner+n*radius);normals.Add(n);
                    if(x==segments||y==segments)continue;
                    int a=start+y*(segments+1)+x,b=a+1,c=a+segments+1,d=c+1;
                    triangles.AddRange(new[]{a,b,c,b,d,c});
                }
            }
            var mesh=new Mesh{name="Original rounded illustration prop",vertices=vertices.ToArray(),normals=normals.ToArray(),triangles=triangles.ToArray()};mesh.RecalculateBounds();return mesh;
        }
        public static Mesh Torus(float radius,float tube)
        {
            const int rings=64,sides=12;
            var vertices=new Vector3[rings*sides];var normals=new Vector3[vertices.Length];var triangles=new List<int>();
            for(int i=0;i<rings;i++)for(int j=0;j<sides;j++)
            {
                float a=i*Mathf.PI*2/rings,b=j*Mathf.PI*2/sides;
                Vector3 n=new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b));
                int k=i*sides+j;vertices[k]=new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0)+n*tube;normals[k]=n;
                int nextI=(i+1)%rings,nextJ=(j+1)%sides,c=nextI*sides+j,d=nextI*sides+nextJ,e=i*sides+nextJ;
                triangles.AddRange(new[]{k,c,e,e,c,d});
            }
            var mesh=new Mesh{name="Original continuous cell cutaway rim",vertices=vertices,normals=normals,triangles=triangles.ToArray()};mesh.RecalculateBounds();return mesh;
        }
    }
}
