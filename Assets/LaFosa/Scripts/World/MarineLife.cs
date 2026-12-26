using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LaFosa
{
    // Each reef is a single batched mesh. Swimming animals share two small meshes per habitat.
    public sealed class MarineLife : MonoBehaviour
    {
        static readonly float[] Levels = { 18, 52, 164, 340, 540, 756, 976, 1092 };
        static readonly Color[] Glow = {
            new Color(.28f,1,.65f), new Color(.18f,.88f,1), new Color(.23f,1,.78f),
            new Color(1,.79f,.38f), new Color(.78f,.4f,1), new Color(.22f,.74f,1),
            new Color(1,.34f,.12f), new Color(.26f,1,.94f)
        };
        public static Color WaterTint(float depth)
        {
            Color water = new Color(.024f,.21f,.24f);
            for (int i=3;i<Levels.Length;i++)
            {
                float edge = (Levels[i-1]+Levels[i])*.5f;
                float t = Mathf.SmoothStep(0,1,Mathf.InverseLerp(edge-15,edge+15,depth));
                water = Color.Lerp(water, new Color(.012f,.054f,.115f) + Glow[i]*.091f, t);
            }
            return water;
        }

        sealed class Batch
        {
            readonly List<Vector3> points = new List<Vector3>();
            readonly List<int>[] parts = {new List<int>(),new List<int>(),new List<int>()};
            public void Tube(Vector3 a, Vector3 b, float r, float end, int part, int sides=6)
            {
                Vector3 axis = (b-a).normalized;
                Vector3 u = Vector3.Cross(axis,Mathf.Abs(axis.y)>.9f ? Vector3.right : Vector3.up).normalized;
                Vector3 v = Vector3.Cross(axis,u);
                int start = points.Count;
                for (int i=0;i<sides;i++)
                {
                    float angle = 2*Mathf.PI*i/sides;
                    Vector3 d = Mathf.Cos(angle)*u + Mathf.Sin(angle)*v;
                    points.Add(a+d*r); points.Add(b+d*end);
                    int j = start+i*2, k = start+((i+1)%sides)*2;
                    var p = parts[part];
                    p.Add(j); p.Add(k); p.Add(j+1);
                    p.Add(j+1); p.Add(k); p.Add(k+1);
                }
            }
            public Mesh Bake(string name)
            {
                var m = new Mesh {name=name,indexFormat=IndexFormat.UInt32};
                m.SetVertices(points); m.subMeshCount=3;
                for(int i=0;i<3;i++) m.SetTriangles(parts[i],i);
                m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            }
        }

        static void Garden(Batch b, Vector3 p, Vector3 up, Vector3 side, float h, bool mushroom)
        {
            Vector3 front = Vector3.Cross(up,side);
            if (mushroom)
            {
                var neck = p + up*h;
                b.Tube(p,neck,h*.11f,h*.056f,0);
                var rim = neck+up*h*.13f;
                b.Tube(neck-up*.05f*h,rim,h*.04f,h*.49f,2,12);
                b.Tube(rim,rim+up*h*.07f,h*.49f,h*.48f,1,12);
                b.Tube(rim+up*h*.07f,rim+up*h*.28f,h*.48f,h*.32f,0,12);
                b.Tube(rim+up*h*.28f,rim+up*h*.36f,h*.32f,.005f,1,12);
                for(int j=0;j<6;j++)
                {
                    float angle=j*Mathf.PI/3;
                    var start = rim+(Mathf.Cos(angle)*side+Mathf.Sin(angle)*front)*h*.4f;
                    b.Tube(start,start-up*h*(.16f+.08f*(j%3)),.035f,.009f,2,4);
                }
                return;
            }
            for(int j=0;j<7;j++)
            {
                float angle=j*2.4f;
                var d = Mathf.Cos(angle)*side+Mathf.Sin(angle)*front;
                var middle=p+(up*.42f+d*.18f)*h;
                var tip=p+(up*(.69f+.12f*(j%4))+d*.37f+side*.13f)*h;
                b.Tube(p,middle,.03f*h,.073f*h,0,4);
                b.Tube(middle,tip,.073f*h,.022f*h,j%2==0?2:0,4);
                b.Tube(tip,tip+up*h*.11f,.039f*h,.002f,1,5);
            }
        }

        static Mesh Animal(bool jelly)
        {
            var b=new Batch();
            Vector3 y=Vector3.up, z=Vector3.forward;
            if(jelly)
            {
                b.Tube(-y*.05f,y*.1f,.03f,.78f,1,16);
                b.Tube(y*.1f,y*.23f,.78f,.76f,2,16);
                b.Tube(y*.23f,y*.6f,.76f,.5f,1,16);
                b.Tube(y*.6f,y*.72f,.5f,.005f,2,16);
                for(int i=0;i<10;i++)
                {
                    var d=Quaternion.Euler(0,i*36,0)*z;
                    var a=d*.56f+y*.12f;
                    var mid=d*.39f-y*.72f;
                    b.Tube(a,mid,.045f,.025f,i%2+1,5);
                    b.Tube(mid,d*.52f-y*(1.25f+i%4*.24f),.025f,.004f,1,5);
                }
            }
            else
            {
                b.Tube(-z*.76f,z*.18f,.06f,.29f,0,10);
                b.Tube(z*.18f,z*.64f,.29f,.15f,2,10);
                b.Tube(z*.64f,z*.8f,.15f,.004f,0,10);
                for(int i=-1;i<=1;i+=2)
                {
                    var x=Vector3.right*i;
                    b.Tube(-z*.68f,-z*1.13f+y*.36f*i,.14f,.005f,1);
                    b.Tube(z*.13f+x*.22f,-z*.3f+x*.51f,.095f,.002f,2);
                    b.Tube(z*.52f+x*.19f,z*.52f+x*.25f,.073f,.04f,1);
                    b.Tube(-z*.59f+x*.11f,z*.18f+x*.29f,.018f,.042f,1);
                }
            }
            return b.Bake(jelly?"Medusa linterna":"Pez lucero");
        }

        readonly List<Mesh> meshes = new List<Mesh>();
        Material[] palette;
        readonly List<Transform> animals = new List<Transform>();
        float depth;
        Vector3 center;
        Light pool;
        Transform Add(Mesh mesh,string name)
        {
            var obj=new GameObject(name);
            obj.transform.SetParent(transform,false);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=obj.AddComponent<MeshRenderer>();
            r.sharedMaterials=palette;
            r.shadowCastingMode=ShadowCastingMode.Off;
            return obj.transform;
        }
        public static void Populate(Transform parent)
        {
            for(int i=0;i<Levels.Length;i++)
            {
                var node=new GameObject("Jardín marino · "+Levels[i]+" m");
                node.transform.SetParent(parent,false);
                node.AddComponent<MarineLife>().Build(i);
            }
        }
        static Material Pigment(Color color,float intensity)
        {
            var mat=new Material(Shader.Find("Standard")) {color=color};
            mat.SetFloat("_Glossiness",.32f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor",color*intensity);
            return mat;
        }
        void Build(int i)
        {
            depth=Levels[i];
            var c=DeepTrenchProfile.Center(depth);
            center=new Vector3(c.x,-depth,c.y);
            var accent=Glow[i];
            palette=new[]{Pigment(Color.Lerp(accent,new Color(.02f,.09f,.18f),.66f),.23f),
                Pigment(accent,1.65f),Pigment(Color.Lerp(accent,new Color(.21f,.61f,1),.52f),.65f)};
            var reef=new Batch();
            for(int j=0;j<32;j++)
            {
                float angle=j*Mathf.PI/16;
                var radial=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var side=Vector3.Cross(Vector3.up,radial);
                Vector3 basePoint, up;
                if(i<2)
                {
                    float radius=i==0?25:16;
                    basePoint=center+Vector3.Scale(radial,new Vector3(radius*1.48f,0,radius));
                    basePoint.y=WorldBuilder.FloorHeight(basePoint.x,basePoint.z)-.32f;
                    if(Mathf.Abs(basePoint.x)<10 || basePoint.y > -12) continue;
                    var wreck=TrenchSites.Point(6);
                    if(Mathf.Abs(basePoint.x-wreck.x)<6 && Mathf.Abs(basePoint.z-wreck.z)<10) continue;
                    up=Vector3.up;
                }
                else
                {
                    float level=depth+(j%5-2)*(i==7?2:5);
                    basePoint=DeepTrenchProfile.Wall(level,j)+radial*.65f;
                    up=(-radial+Vector3.up*.53f).normalized;
                }
                for(int n=-1;n<=1;n++)
                {
                    float h=(i<2?2.2f:4.4f)*(1+.42f*Mathf.Sin(j*17+n*5+i));
                    Garden(reef,basePoint+side*n*1.8f,up,side,h,(j+n+i)%3==0 || (i==4 && n==0));
                }
            }
            if(i>=2)
            {
                for(int j=-6;j<=6;j++)
                {
                    float z=j*3.4f;
                    var p=center+new Vector3(j%2==0?4:-4,4.6f-.003f*z*z,z);
                    if(i==7) p=new Vector3(19*Mathf.Sin(j),-1100,76+16*Mathf.Cos(j));
                    Garden(reef,p,Vector3.up,Vector3.right,3.6f+.95f*Mathf.Sin(j*2),j%3==0||i==4);
                }
            }
            if(i>=2 && i<=6)
            {
                for(int tier=0;tier<DeepTrenchProfile.ShelfOffsets.Length;tier++)
                {
                    float ledge=depth+DeepTrenchProfile.ShelfOffsets[tier];
                    int face=Mathf.RoundToInt(DeepTrenchProfile.ShelfAngle(i-2,tier)*16/Mathf.PI);
                    for(int bank=0;bank<2;bank++)
                    for(int j=-3;j<=3;j++)
                    {
                        int edge=(face+bank*16+j+64)%32;
                        Vector3 lip=DeepTrenchProfile.Wall(ledge,edge);
                        Vector3 above=DeepTrenchProfile.Wall(ledge-4,edge);
                        Vector3 below=DeepTrenchProfile.Wall(ledge+4,edge);
                        Vector3 tangent=new Vector3(-Mathf.Sin(edge*Mathf.PI/16),0,Mathf.Cos(edge*Mathf.PI/16));
                        float size=3.5f+1.7f*Mathf.Cos(edge*11+tier);
                        Garden(reef,Vector3.Lerp(lip,above,.24f)+Vector3.down*.32f,Vector3.up,tangent,size,j%3==0);
                        Vector3 rootPoint=Vector3.Lerp(lip,below,.13f);
                        for(int strand=0;strand<3;strand++)
                        {
                            Vector3 start=rootPoint+tangent*(strand-1)*.54f;
                            Vector3 mid=start+Vector3.down*size+tangent*.4f;
                            Vector3 end=mid+Vector3.down*(size+strand)+tangent*Mathf.Sin(edge+strand);
                            reef.Tube(start,mid,.17f,.095f,0,5);
                            reef.Tube(mid,end,.095f,.04f,2,5);
                            reef.Tube(end,end+Vector3.down*.63f,.18f,.005f,1,6);
                        }
                    }
                }
            }
            if (i==7)
            {
                for (int j=0;j<120;j++)
                {
                    float a=j*2.4f, radius=22+(j%9)*2.7f;
                    var p=center+new Vector3(Mathf.Cos(a)*radius,-8,Mathf.Sin(a)*radius);
                    Garden(reef,p,Vector3.up,Vector3.right,2.6f+1.6f*Mathf.Sin(j*7),j%4==0);
                }
            }
            var garden=reef.Bake("Arrecife luminoso");
            meshes.Add(garden); Add(garden,"Algas y hongos");
            var fish=Animal(false); var bell=Animal(true);
            meshes.Add(fish); meshes.Add(bell);
            for(int j=0;j<24;j++) animals.Add(Add(j<18?fish:bell,j<18?"Pez lucero":"Medusa linterna"));
            pool=new GameObject("Luz del arrecife").AddComponent<Light>();
            pool.transform.SetParent(transform,false);
            pool.type=LightType.Point; pool.range=24; pool.color=accent; pool.shadows=LightShadows.None;
            pool.transform.localPosition=center+Vector3.up*(i<2?5:i==7?2:12);
            Swim(0);
        }
        void Swim(float time, Transform viewer=null)
        {
            pool.intensity=2.1f+.45f*Mathf.Sin(time*1.3f+depth);
            for(int j=0;j<animals.Count;j++)
            {
                var a=animals[j];
                bool bell=j>=18;
                float phase=depth+j*2.39f;
                float direction=j%2==0?1:-1;
                float angle=bell?phase+time*.075f:depth*.037f+(j%2)*Mathf.PI+direction*(time*.28f+j*.095f);
                float r=depth<88? (depth<30?10:5) : 14+2*Mathf.Sin(phase);
                float height=depth<88?4:depth>1050?1:16;
                float pulse=Mathf.Sin(time*2.2f+phase);
                float dy=height+Mathf.Sin(phase)*1.6f+Mathf.Sin(time+phase)*.55f;
                a.localPosition=center+new Vector3(Mathf.Sin(angle)*r,dy,Mathf.Cos(angle)*r*.78f);
                if(viewer)
                {
                    Vector3 away = a.position - viewer.position;
                    if(away.sqrMagnitude < 16)
                        a.position += away.normalized * (4-away.magnitude) * .85f;
                }
                if(bell) a.localScale=new Vector3(1+.14f*pulse,1-.12f*pulse,1+.14f*pulse)*1.35f;
                else a.localRotation=Quaternion.LookRotation(new Vector3(Mathf.Cos(angle)*direction,.07f*pulse,-.78f*Mathf.Sin(angle)*direction));
            }
        }
        void Update()
        {
            var cam=Camera.main;
            if(!cam || !pool) return;
            bool near=Mathf.Abs(cam.transform.position.y+depth)<90;
            if(pool.enabled!=near) pool.enabled=near;
            if(near && Time.timeScale>0) Swim(Time.time,cam.transform);
        }
        void OnDestroy()
        {
            foreach(var m in meshes) Destroy(m);
            if(palette!=null) foreach(var m in palette) Destroy(m);
        }
    }
}
