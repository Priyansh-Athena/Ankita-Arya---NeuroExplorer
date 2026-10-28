using System.Collections.Generic;
using UnityEngine;

namespace NeuroExplorer
{
    // Original 3D explanatory art. Only the separate HRA atlas is measured reference anatomy.
    internal sealed class ConditionIllustrations
    {
        public sealed class Annotation
        {
            public string text;
            public Vector3 point;
            public Annotation(string label, Vector3 position) { text = label; point = position; }
        }
        public readonly Transform[] Roots = new Transform[9];
        public readonly List<Annotation>[] Labels = new List<Annotation>[9];
        readonly List<Mesh> meshes = new List<Mesh>();
        readonly System.Func<Color, Material> surface;
        readonly Mesh roundedBox;
        readonly List<Transform> motorSignals = new List<Transform>();
        readonly List<Transform> fibers = new List<Transform>();
        readonly List<Transform> episodeMarkers = new List<Transform>();
        readonly List<Transform> worryNodes = new List<Transform>();
        readonly List<Renderer> taskPanels = new List<Renderer>();
        readonly List<Transform> proteinCargo = new List<Transform>();
        readonly Transform[] supports = new Transform[9];
        Transform proteinFeatures, referenceDna, expandedDna, worryMarker, memoryGap, memoryContext;
        readonly Color amber = new Color(.96f,.62f,.27f), teal = new Color(.23f,.75f,.69f), purple = new Color(.68f,.48f,.86f);

        public ConditionIllustrations(Transform parent, System.Func<Color, Material> makeSurface)
        {
            surface = makeSurface;
            roundedBox=IllustrationMeshes.RoundedBox();meshes.Add(roundedBox);
            for (int i = 1; i < 9; i++)
            {
                Roots[i] = Group(parent, "Module " + i + " - original conceptual scene");
                Labels[i] = new List<Annotation>();
                supports[i] = Group(Roots[i], "Practical support illustration");
            }
            Alzheimer(); MotorUnit(); Genetics(); Study(); Tasks(); Worry(); Episodes(); Memory();
        }

        Transform Group(Transform parent, string name)
        { var obj = new GameObject(name); obj.transform.SetParent(parent, false); return obj.transform; }

        Transform Shape(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 size, Color color)
        {
            var obj = GameObject.CreatePrimitive(type); obj.name = name; obj.layer = 30;
            if(type==PrimitiveType.Cube)obj.GetComponent<MeshFilter>().sharedMesh=roundedBox;
            obj.transform.SetParent(parent, false); obj.transform.localPosition = position; obj.transform.localScale = size;
            obj.GetComponent<Renderer>().sharedMaterial = surface(color); Object.Destroy(obj.GetComponent<Collider>()); return obj.transform;
        }
        Transform Ball(Transform parent, Vector3 p, Vector3 size, Color color)
        { return Shape(parent,"Illustrative feature",PrimitiveType.Sphere,p,size,color); }
        Transform Box(Transform parent, string name, Vector3 p, Vector3 size, Color color)
        { return Shape(parent,name,PrimitiveType.Cube,p,size,color); }
        void Link(Transform parent, Vector3 a, Vector3 b, float radius, Color color)
        {
            var tube = Shape(parent,"Conceptual connection",PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(radius,(b-a).magnitude*.5f,radius),color);
            tube.localRotation = Quaternion.FromToRotation(Vector3.up,(b-a).normalized);
        }
        void Ring(Transform parent, Vector3 center, float radius, Color color)
        {
            var mesh=IllustrationMeshes.Torus(radius,.045f);meshes.Add(mesh);
            var obj=new GameObject("Continuous cutaway membrane");obj.layer=30;obj.transform.SetParent(parent,false);obj.transform.localPosition=center;
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=surface(color);
        }

        void Alzheimer()
        {
            var root=Roots[1]; Vector3 soma=new Vector3(.65f,0,0);
            Ring(root,soma,.83f,new Color(.72f,.45f,.43f));
            for(int i=0;i<7;i++)
            {
                float a=i*Mathf.PI*2/7;
                var p=soma+new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.83f;
                var end=soma+new Vector3(Mathf.Cos(a+.15f),Mathf.Sin(a+.15f),.12f)*1.3f;
                Link(root,p,end,.085f,new Color(.72f,.45f,.43f));
                Link(root,end,end+new Vector3(.15f,.2f,.05f),.035f,new Color(.72f,.45f,.43f));
            }
            proteinFeatures=Group(root,"Amyloid outside / tau inside cutaway");
            for(int i=0;i<35;i++)
            {
                float a=i*2.39996f, r=.08f+Mathf.Sqrt(i/35f)*.4f;
                Ball(proteinFeatures,new Vector3(-1.25f+Mathf.Cos(a)*r,Mathf.Sin(a)*r,-.1f+(i%3)*.08f),Vector3.one*(.10f+(i%3)*.025f),amber);
            }
            for(int strand=0;strand<4;strand++)
                for(int i=0;i<25;i++)
                {
                    float t=i/24f, n=(i+1)/24f;
                    Vector3 p=soma+new Vector3(Mathf.Sin(t*14+strand)*.36f,(t-.5f)*1.1f,-.2f+strand*.08f);
                    Vector3 q=soma+new Vector3(Mathf.Sin(n*14+strand)*.36f,(n-.5f)*1.1f,-.2f+strand*.08f);
                    Link(proteinFeatures,p,q,.035f,purple);
                }
            for(int i=0;i<9;i++)proteinCargo.Add(Ball(root,Vector3.zero,Vector3.one*.07f,teal));
            Labels[1].Add(new Annotation("AMYLOID / outside neuron",new Vector3(-1.35f,-.65f,0)));
            Labels[1].Add(new Annotation("TAU / inside cutaway",new Vector3(.8f,1.15f,0)));
        }

        void MotorUnit()
        {
            var root=Roots[2]; var cord=Box(root,"Spinal cord context",new Vector3(-.2f,-.12f,.45f),new Vector3(.48f,1.8f,.28f),new Color(.29f,.39f,.48f));
            for(int i=0;i<6;i++) Box(cord,"Cord level",new Vector3(0,(i-2.5f)*.15f,-.6f),new Vector3(1.05f,.025f,.1f),new Color(.46f,.58f,.63f));
            var upper=new Vector3(-1.7f,.8f,0);var lower=new Vector3(-.2f,-.1f,0);var end=new Vector3(1.45f,-.3f,0);
            Ball(root,upper,Vector3.one*.32f,amber); Ball(root,lower,Vector3.one*.3f,teal);
            for(int i=0;i<5;i++)
            {
                float a=i*Mathf.PI*2/5;
                Link(root,upper,upper+new Vector3(Mathf.Cos(a),Mathf.Sin(a),.05f)*.45f,.04f,amber);
                Link(root,lower,lower+new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.37f,.035f,teal);
            }
            Link(root,upper,lower,.055f,amber); Link(root,lower,end,.06f,teal);
            for(int i=0;i<6;i++)
            {
                var fiber=Shape(root,"Illustrative muscle fiber",PrimitiveType.Capsule,new Vector3(1.65f,-.72f+i*.17f,0),new Vector3(.12f,.55f,.12f),new Color(.78f,.39f,.37f));
                fiber.localRotation=Quaternion.Euler(0,0,90); fibers.Add(fiber);
            }
            for(int i=0;i<24;i++) motorSignals.Add(Ball(root,Vector3.zero,Vector3.one*.055f,new Color(.68f,1,.85f)));
            Labels[2].Add(new Annotation("UPPER MOTOR NEURON",upper+Vector3.up*.4f));
            Labels[2].Add(new Annotation("LOWER MOTOR NEURON",lower+Vector3.down*.6f));
            Labels[2].Add(new Annotation("MUSCLE FIBERS",end+Vector3.down*.9f));
        }

        void Genetics()
        {
            var root=Roots[3]; referenceDna=Group(root,"Symbolic reference repeat"); expandedDna=Group(root,"Symbolic expanded repeat");
            Helix(referenceDna,20,2.7f); Helix(expandedDna,34,4.1f);
            Labels[3].Add(new Annotation("HTT / symbolic CAG repeats",new Vector3(-.8f,-1.05f,0)));
            Labels[3].Add(new Annotation("No diagnostic repeat count is shown",new Vector3(-1.1f,1.05f,0)));
        }
        void Helix(Transform parent,int count,float length)
        {
            for(int i=0;i<count;i++)
            {
                float a=i*.65f,x=(i/(float)(count-1)-.5f)*length;
                var p=new Vector3(x,Mathf.Sin(a)*.45f,Mathf.Cos(a)*.45f);
                var q=new Vector3(x,-p.y,-p.z);
                Ball(parent,p,Vector3.one*.1f,teal); Ball(parent,q,Vector3.one*.1f,amber); Link(parent,p,q,.035f,i%3==0?purple:new Color(.36f,.48f,.57f));
                if(i==0)continue;
                float b=(i-1)*.65f,previous=((i-1)/(float)(count-1)-.5f)*length;
                Link(parent,new Vector3(previous,Mathf.Sin(b)*.45f,Mathf.Cos(b)*.45f),p,.055f,teal);
                Link(parent,new Vector3(previous,-Mathf.Sin(b)*.45f,-Mathf.Cos(b)*.45f),q,.055f,amber);
            }
        }

        void Desk(Transform root)
        {
            Box(root,"Desk surface",new Vector3(0,-.4f,0),new Vector3(3.5f,.12f,1.4f),new Color(.43f,.31f,.25f));
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
                Box(root,"Desk leg",new Vector3(x*1.35f,-1.0f,z*.5f),new Vector3(.1f,1.15f,.1f),new Color(.22f,.30f,.36f));
            Box(root,"Laptop base",new Vector3(.4f,-.28f,0),new Vector3(1.1f,.06f,.65f),new Color(.25f,.34f,.42f));
            var screen=Box(root,"Laptop screen",new Vector3(.4f,.12f,.27f),new Vector3(1.1f,.8f,.05f),new Color(.20f,.43f,.49f));screen.localRotation=Quaternion.Euler(-12,0,0);
            for(int i=0;i<3;i++)Box(root,"Notebook",new Vector3(-1.1f,-.25f+i*.06f,0),new Vector3(.6f,.05f,.65f),i==1?amber:teal);
        }
        void Study()
        {
            Desk(Roots[4]);
            for(int i=0;i<3;i++) Box(supports[4],"Agreed task step",new Vector3(-.5f+i*.5f,.8f,0),new Vector3(.34f,.24f,.1f),teal);
            Labels[4].Add(new Annotation("FICTIONAL PLANNING TASK",new Vector3(-1.2f,1.15f,0)));
            Labels[4].Add(new Annotation("No hallucination effects or diagnostic mapping",new Vector3(-1.35f,-1.6f,0)));
        }
        void Tasks()
        {
            var root=Roots[5];
            for(int i=0;i<3;i++)
            {
                float x=(i-1)*1.5f;
                taskPanels.Add(Box(root,"Example task",new Vector3(x,-.25f,0),new Vector3(1.05f,.14f,.95f),new Color(.30f,.39f,.46f)).GetComponent<Renderer>());
                Box(supports[5],"Agreed small step",new Vector3(x,-.13f,-.15f),new Vector3(.75f,.05f,.24f),teal);
                if(i<2) Link(supports[5],new Vector3(x+.55f,-.2f,0),new Vector3(x+.95f,-.2f,0),.035f,teal);
            }
            Box(root,"Message card",new Vector3(-1.5f,.18f,0),new Vector3(.55f,.65f,.06f),amber);
            Shape(root,"Meal bowl",PrimitiveType.Cylinder,new Vector3(0,.03f,0),new Vector3(.6f,.10f,.6f),teal);
            Box(root,"Study book",new Vector3(1.5f,.03f,0),new Vector3(.65f,.22f,.55f),purple);
            Labels[5].Add(new Annotation("MESSAGE",new Vector3(-1.8f,.8f,0)));
            Labels[5].Add(new Annotation("MEAL",new Vector3(-.2f,.8f,0)));
            Labels[5].Add(new Annotation("STUDY",new Vector3(1.1f,.8f,0)));
        }
        void Worry()
        {
            var root=Roots[6];
            for(int i=0;i<4;i++)
            {
                float a=i*Mathf.PI*.5f;
                var p=new Vector3(Mathf.Cos(a)*1.3f,Mathf.Sin(a)*.85f,0);
                worryNodes.Add(Ball(root,p,Vector3.one*.36f,i==3?purple:amber));
                float b=(i+1)*Mathf.PI*.5f;
                Link(root,p,new Vector3(Mathf.Cos(b)*1.3f,Mathf.Sin(b)*.85f,0),.035f,new Color(.39f,.49f,.56f));
            }
            worryMarker=Ball(root,Vector3.zero,Vector3.one*.12f,teal);
            Link(supports[6],new Vector3(0,-.85f,0),new Vector3(0,-1.35f,0),.05f,teal);
            Box(supports[6],"Supported approach",new Vector3(0,-1.45f,0),new Vector3(1.3f,.18f,.4f),teal);
            Labels[6].Add(new Annotation("UNCERTAINTY",new Vector3(1.25f,.35f,0)));
            Labels[6].Add(new Annotation("WORRY",new Vector3(-.15f,1.2f,0)));
            Labels[6].Add(new Annotation("AVOIDANCE",new Vector3(-1.75f,-.4f,0)));
            Labels[6].Add(new Annotation("BRIEF RELIEF",new Vector3(-.2f,-1.1f,0)));
        }
        void Episodes()
        {
            var root=Roots[7];
            Link(root,new Vector3(-2,0,0),new Vector3(2,0,0),.03f,new Color(.38f,.50f,.58f));
            float[] heights={0,.9f,-.7f,0};
            for(int i=0;i<4;i++)
            {
                float x=-1.65f+i*1.1f; Vector3 point=new Vector3(x,heights[i],0);
                Link(root,new Vector3(x,0,0),point,.055f,i==1?amber:i==2?purple:teal);
                episodeMarkers.Add(Ball(root,point,Vector3.one*.26f,i==1?amber:i==2?purple:teal));
            }
            Box(supports[7],"Individual care plan",new Vector3(0,-1.3f,0),new Vector3(2.6f,.12f,.65f),teal);
            Labels[7].Add(new Annotation("STABILITY",new Vector3(-2,-.55f,0)));
            Labels[7].Add(new Annotation("MANIA / HYPOMANIA",new Vector3(-1.1f,1.3f,0)));
            Labels[7].Add(new Annotation("DEPRESSION",new Vector3(.5f,-1.05f,0)));
            Labels[7].Add(new Annotation("Illustrative states / no fixed time scale",new Vector3(-1,1.8f,0)));
        }
        void Memory()
        {
            var root=Roots[8]; Link(root,new Vector3(-2,-.2f,0),new Vector3(2,-.2f,0),.035f,new Color(.4f,.5f,.59f));
            for(int i=0;i<4;i++)
            {
                var card=Box(root,i==1?"Unavailable recall in fictional example":"Everyday event",new Vector3(-1.65f+i*1.1f,.2f,0),new Vector3(.75f,.85f,.08f),i==1?new Color(.25f,.32f,.4f):teal);
                if(i==1)memoryGap=card;
                for(int row=0;row<3;row++)Box(card,"Event line",new Vector3(0,.22f-row*.18f,-.6f),new Vector3(.65f,.035f,.1f),new Color(.53f,.66f,.68f));
            }
            memoryContext=Box(supports[8],"Agreed shared record",new Vector3(-.55f,-.9f,0),new Vector3(1.5f,.1f,.7f),amber);
            Labels[8].Add(new Annotation("FICTIONAL EVENTS",new Vector3(-1.1f,1.1f,0)));
            Labels[8].Add(new Annotation("Gap ≠ diagnosis or recovered evidence",new Vector3(-1.4f,-1.4f,0)));
        }

        public void Update(int module, bool visible, float phase, bool comparison, int example, Quaternion rotation)
        {
            for(int i=1;i<Roots.Length;i++)
            {
                Roots[i].gameObject.SetActive(visible&&module==i);
                supports[i].gameObject.SetActive(module>=4&&comparison);
                Roots[i].rotation=rotation;
            }
            proteinFeatures.gameObject.SetActive(comparison);
            referenceDna.gameObject.SetActive(!comparison); expandedDna.gameObject.SetActive(comparison);
            if(module==1)
            {
                // Moving markers illustrate intracellular transport, without calibrated kinetics.
                for(int i=0;i<proteinCargo.Count;i++)
                {
                    float t=Mathf.Repeat(phase*.4f+i/9f,1);
                    if(comparison)t=Mathf.Min(t,.5f);
                    proteinCargo[i].localPosition=new Vector3(.10f+t*1.1f,-.4f+(i%3)*.4f,-.35f);
                }
            }
            if(module==2)
            {
                for(int i=0;i<motorSignals.Count;i++)
                {
                    float t=Mathf.Repeat(phase+i/24f,1);
                    bool first=t<.5f;
                    motorSignals[i].gameObject.SetActive(!comparison||first||i%3==0);
                    motorSignals[i].localPosition=first?Vector3.Lerp(new Vector3(-1.7f,.8f,0),new Vector3(-.2f,-.1f,0),t*2):Vector3.Lerp(new Vector3(-.2f,-.1f,0),new Vector3(1.45f,-.3f,0),(t-.5f)*2);
                }
                for(int i=0;i<fibers.Count;i++)
                {
                    float contraction=(!comparison||i<2)?Mathf.Max(0,Mathf.Sin(phase*6-i*.3f)):.1f;
                    fibers[i].localScale=new Vector3(.12f+contraction*.025f,.55f-contraction*.04f,.12f+contraction*.025f);
                }
            }
            if(module==5)for(int i=0;i<taskPanels.Count;i++)taskPanels[i].sharedMaterial.SetFloat("_Glow",example==3||i==(example+1)%3?.7f:0);
            if(module==6)
            {
                float t=Mathf.Repeat(phase*.4f,1)*4;
                int segment=(int)t;
                worryMarker.localPosition=Vector3.Lerp(worryNodes[segment].localPosition,worryNodes[(segment+1)%4].localPosition,t-segment)+Vector3.back*.08f;
                if(comparison)worryMarker.localPosition=Vector3.Lerp(worryNodes[3].localPosition,new Vector3(0,-1.45f,0),Mathf.Repeat(phase*.6f,1));
                for(int i=0;i<worryNodes.Count;i++)worryNodes[i].localScale=Vector3.one*(i==example?.46f:.36f);
            }
            if(module==7)for(int i=0;i<episodeMarkers.Count;i++)episodeMarkers[i].localScale=Vector3.one*(i==example?.4f:.26f);
            if(module==8)memoryGap.localScale=new Vector3(.75f,.85f,example==0?.08f:.015f);
        }
        public void Dispose(){foreach(var mesh in meshes)Object.Destroy(mesh);}
    }
}
