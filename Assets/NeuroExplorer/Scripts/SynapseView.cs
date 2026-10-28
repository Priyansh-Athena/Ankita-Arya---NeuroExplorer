using System.Collections.Generic;
using UnityEngine;

namespace NeuroExplorer
{
    // Original educational illustration; not a microscopy reconstruction or kinetic model.
    internal sealed class SynapseView
    {
        public readonly Transform root;
        readonly List<Transform> transmitters = new List<Transform>();
        readonly List<Material> receptors = new List<Material>();
        readonly List<Mesh> meshes = new List<Mesh>();
        readonly System.Func<Color, Material> surface;
        public SynapseView(Transform parent, System.Func<Color, Material> makeSurface)
        {
            surface = makeSurface; root = new GameObject("Synapse - educational illustration").transform; root.SetParent(parent, false);
            var amber = surface(new Color(.84f, .46f, .22f)); var teal = surface(new Color(.16f, .58f, .56f));
            Ball("Presynaptic terminal", new Vector3(-.87f,.25f,0), new Vector3(1.45f,1.12f,.95f), amber);
            Ball("Postsynaptic membrane", new Vector3(.88f,-.10f,0), new Vector3(1.1f,1.75f,1.1f), teal);
            Tube(new[] { new Vector3(-2.5f,.7f,.12f), new Vector3(-1.85f,.60f,.08f), new Vector3(-1.3f,.4f,0) }, .16f,.25f,amber);
            Tube(new[] { new Vector3(1f,.55f,0), new Vector3(1.65f,.95f,.15f), new Vector3(2.15f,1.1f,.2f) }, .16f,.055f,teal);
            Tube(new[] { new Vector3(1.1f,-.6f,0), new Vector3(1.6f,-1.05f,.15f), new Vector3(2.4f,-1.15f,.35f) }, .15f,.035f,teal);
            var vesicleMaterial = surface(new Color(1f,.78f,.41f)); var dopamineMaterial = surface(new Color(.63f,1f,.83f));
            for (int i=0; i<9; i++)
            {
                float angle=i*2.39996f;
                Ball("Dopamine-containing vesicle", new Vector3(-.8f+Mathf.Cos(angle)*.35f,.27f+Mathf.Sin(angle)*.33f,-.25f), Vector3.one*.14f,vesicleMaterial);
            }
            for (int i=0; i<5; i++)
            {
                var receptor=surface(new Color(.29f,.8f,.74f)); receptors.Add(receptor);
                Ball("Illustrative dopamine receptor", new Vector3(.36f,-.68f+i*.29f,-.37f),new Vector3(.1f,.17f,.16f),receptor);
            }
            for (int i=0; i<36; i++) transmitters.Add(Ball("Illustrative dopamine",Vector3.zero,Vector3.one*.047f,dopamineMaterial).transform);
        }
        GameObject Ball(string name,Vector3 position,Vector3 size,Material material)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere); obj.name=name; obj.layer=30;
            obj.transform.SetParent(root,false); obj.transform.localPosition=position; obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=material; Object.Destroy(obj.GetComponent<Collider>()); return obj;
        }
        void Tube(Vector3[] points,float radiusStart,float radiusEnd,Material material)
        {
            const int sides=12; var vertices=new Vector3[points.Length*sides]; var indices=new List<int>();
            for (int i=0; i<points.Length; i++)
            {
                var direction=(points[Mathf.Min(i+1,points.Length-1)]-points[Mathf.Max(0,i-1)]).normalized;
                var right=Vector3.Cross(direction,Vector3.forward).normalized; var up=Vector3.Cross(direction,right).normalized;
                float radius=Mathf.Lerp(radiusStart,radiusEnd,i/(float)(points.Length-1));
                for(int j=0;j<sides;j++)
                {
                    float a=j*Mathf.PI*2/sides; vertices[i*sides+j]=points[i]+(right*Mathf.Cos(a)+up*Mathf.Sin(a))*radius;
                    if(i==points.Length-1)continue; int n=(j+1)%sides;
                    indices.AddRange(new[]{i*sides+j,i*sides+n,(i+1)*sides+j,i*sides+n,(i+1)*sides+n,(i+1)*sides+j});
                }
            }
            var mesh=new Mesh{vertices=vertices,triangles=indices.ToArray()}; mesh.RecalculateNormals(); meshes.Add(mesh);
            var obj=new GameObject("Illustrative neuron branch"); obj.layer=30; obj.transform.SetParent(root,false);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh; obj.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
        public void Animate(float phase,bool reducedSignaling)
        {
            for(int i=0;i<transmitters.Count;i++)
            {
                var particle=transmitters[i]; particle.gameObject.SetActive(!reducedSignaling||i%3==0);
                float t=Mathf.Repeat(phase*.6f+i/(float)transmitters.Count,1); float y=-.5f+(i%5)*.27f;
                particle.localPosition=new Vector3(Mathf.Lerp(-.29f,.3f,t),Mathf.Lerp(.25f,y,t)+Mathf.Sin(t*Mathf.PI)*.12f,-.43f+Mathf.Sin(i*3.1f+t*6)*.06f);
            }
            for(int i=0;i<receptors.Count;i++) receptors[i].SetFloat("_Glow",Mathf.Pow(Mathf.Max(0,Mathf.Sin(phase*4-i)),8)*(reducedSignaling?.25f:1));
        }
        public void Dispose(){foreach(var mesh in meshes)Object.Destroy(mesh);}
    }
}
