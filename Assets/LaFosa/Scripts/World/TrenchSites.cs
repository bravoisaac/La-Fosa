using UnityEngine;

namespace LaFosa
{
    public static class TrenchSites
    {
        public static readonly string[] Names = { "Jardín de las perlas", "Campana de marea", "Árbol de cristal", "Reloj de las corrientes", "Costillas del titán", "Arco del Faro", "Velero Aurora" };
        public const int DeepSites = 5;
        static readonly float[] Offsets = { -27, 36, -39, 38, -43 };
        public static Vector3 Point(int i)
        {
            if (i==5) return new Vector3(-34,0,43);
            if (i==6) return new Vector3(-22,-47,75);
            float depth = DeepTrenchProfile.Bridges[i];
            Vector2 c = DeepTrenchProfile.Center(depth);
            return new Vector3(c.x + Offsets[i], -depth, c.y);
        }
        public static int Side(int i) => Offsets[i] < 0 ? -1 : 1;
    }

    public sealed partial class GameSession
    {
        public int SiteFlags { get; private set; }
        public bool VisitedSite(int i) => (SiteFlags & (1 << i)) != 0;
        public int SiteCount
        {
            get
            {
                int total = 0;
                for (int i=0;i<TrenchSites.Names.Length;i++) if(VisitedSite(i)) total++;
                return total;
            }
        }
        internal void DiscoverSites()
        {
            if (Blocked) return;
            for (int i=0;i<TrenchSites.Names.Length;i++)
            {
                if (VisitedSite(i) || (Diver.View.transform.position - TrenchSites.Point(i)).sqrMagnitude > 36) continue;
                SiteFlags |= 1 << i;
                MarkSaveDirty();
                Notify("Atlas   " + SiteCount + "/7   ·   " + TrenchSites.Names[i] + (SiteCount==TrenchSites.Names.Length ? "   ·   ¡Colección completa!" : ""));
            }
        }
    }

    public sealed partial class WorldBuilder
    {
        void BuildTrenchSites()
        {
            var stone = Mat("Basalto azul",new Color(.15f,.26f,.32f));
            var chalk = Mat("Caliza",new Color(.63f,.75f,.69f));
            var brass = Mat("Bronce marino",new Color(.81f,.45f,.16f),true);
            var rose = Mat("Cuarzo rosa",new Color(1,.17f,.53f),true);
            rose.SetColor("_EmissionColor",new Color(1.55f,.12f,.48f));
            var pearl = Mat("Nácar",new Color(.53f,.95f,1),true);
            pearl.SetColor("_EmissionColor",new Color(.28f,.83f,1));
            for(int i=0;i<TrenchSites.DeepSites;i++)
            {
                var site=new GameObject(TrenchSites.Names[i]).transform;
                site.SetParent(root,false);
                site.localPosition=TrenchSites.Point(i);
                int side=TrenchSites.Side(i);
                site.localRotation=Quaternion.Euler(0,side*90,0);
                GameObject Block(Vector3 p,Vector3 size,Material m,bool solid=true)
                    => Shape("Sillar",PrimitiveType.Cube,p,size,m,solid,site);
                void Ring(Vector3 center,float radius,int count,float thickness,Material material)
                {
                    for(int j=0;j<count;j++)
                    {
                        float angle=2*Mathf.PI*j/count;
                        var p=center+new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*radius;
                        Block(p,new Vector3(thickness,2*radius*Mathf.Tan(Mathf.PI/count)+.04f,thickness),
                            j%6==0 ? rose : material).transform.localRotation=Quaternion.Euler(0,0,angle*Mathf.Rad2Deg);
                    }
                }
                // A staggered stone shelf runs into the wall. Local +Z points away from the main route.
                for(int j=-4;j<=4;j++)
                {
                    float z=6.8f+.24f*j*j;
                    Block(new Vector3(j*2,-5,z),new Vector3(2.04f,2,29),stone);
                    Rock("Espolón",new Vector3(j*2,-10,z-10),new Vector3(2.5f,4+2*Mathf.Cos(j),5),stone,false,site);
                    for(int k=0;k<3;k++)
                    {
                        float h=1.1f+.68f*Mathf.Cos(j*5+k*4);
                        var p=new Vector3(j*2+.42f*k,-4+h*.65f,z-13+k*.65f);
                        if(Mathf.Abs(p.x)<2.6f) continue;
                        Rock("Coral de cuarzo",p,new Vector3(.35f,h,.38f),k==1?rose:pearl,false,site)
                            .transform.localRotation=Quaternion.Euler(0,0,20*(k-1));
                    }
                }
                for(float x=i==0?15:20;x<Mathf.Abs(site.localPosition.x-DeepTrenchProfile.Center(-site.localPosition.y).x)-6;x+=3)
                {
                    var c=DeepTrenchProfile.Center(-site.localPosition.y);
                    Rock("Rastro de cuarzo",new Vector3(c.x+side*x,site.localPosition.y-1.45f,c.y),new Vector3(.14f,.36f,.14f),rose,false);
                }
                if(i==2) Ring(new Vector3(0,0,-5),4.25f,24,.64f,stone);
                else for(int s=-1;s<=1;s+=2)
                {
                    if(i==1 || i==3)
                    {
                        for(int j=0;j<3;j++)
                        {
                            float h=i==1?8:3+j*1.4f;
                            var foot=new Vector3(s*5,-4,-5+j*4);
                            Shape("Pilar",PrimitiveType.Cylinder,foot+Vector3.up*h*.5f,new Vector3(1.15f,h*.5f,1.15f),i==1?chalk:stone,true,site);
                            Block(foot+Vector3.up*h,new Vector3(1.65f,.4f,1.65f),brass);
                            Rock("Remate",foot+Vector3.up*(h+.72f),new Vector3(.42f,.7f,.42f),rose,false,site);
                            if(i==1) Block(new Vector3(0,4.7f,-5+j*4),new Vector3(11.6f,.72f,.9f),chalk);
                        }
                    }
                    else for(int j=0;j<7;j++)
                    {
                        float h=1.6f+1.2f*Mathf.Sin(j*.84f);
                        var tip=new Vector3(s*(5+j*.43f),-4+h,-4+j*.8f);
                        Rock("Aguja",tip,new Vector3(.66f,h,.68f),i==4?chalk:pearl,false,site)
                            .transform.localRotation=Quaternion.Euler(0,0,-s*14);
                    }
                }
                var light=new GameObject("Luz de la terraza").AddComponent<Light>();
                light.transform.SetParent(site,false); light.transform.localPosition=new Vector3(0,2,-2);
                light.type=LightType.Point; light.range=16; light.intensity=3.5f; light.color=Color.Lerp(rose.color,Color.white,.55f);
                Label(TrenchSites.Names[i].ToUpperInvariant()+"\n"+(-site.position.y)+" m",site.TransformPoint(new Vector3(0,5.3f,-5)),.24f,Color.white);
                if(i==0)
                {
                    for(int j=0;j<11;j++)
                    {
                        float a=j*2.4f;
                        var p=new Vector3(5*Mathf.Cos(a),-3.8f,4+3*Mathf.Sin(a));
                        Shape("Valva",PrimitiveType.Sphere,p,new Vector3(2.8f,.65f,2),chalk,false,site);
                        Shape("Valva abierta",PrimitiveType.Sphere,p+new Vector3(0,.9f,.8f),new Vector3(2.8f,.5f,2.3f),brass,false,site)
                            .transform.localRotation=Quaternion.Euler(60,0,0);
                        Shape("Perla",PrimitiveType.Sphere,p+Vector3.up*.85f,Vector3.one*(1+.23f*Mathf.Sin(j)),pearl,false,site);
                    }
                }
                if(i==1)
                {
                    for(int j=-1;j<=1;j+=2)
                        Block(new Vector3(j*4,1,4),new Vector3(1,10,1),chalk);
                    Block(new Vector3(0,6,4),new Vector3(10,1,1),brass);
                    for(int j=0;j<12;j++)
                    {
                        float r=1.6f+.009f*j*j;
                        Shape("Campana",PrimitiveType.Cylinder,new Vector3(0,4.1f-.38f*j,4),new Vector3(r,.2f,r),j==10?pearl:brass,true,site);
                    }
                    Shape("Badajo",PrimitiveType.Sphere,new Vector3(0,-.76f,4),Vector3.one,rose,false,site);
                    Block(new Vector3(0,5,4),new Vector3(.4f,2,.4f),brass);
                }
                if(i==2)
                {
                    for(int j=0;j<24;j++)
                    {
                        float a=j*2.4f;
                        float h=3+6*(j%7)/7f;
                        var tip=new Vector3(Mathf.Sin(a)*4,h-2,5+Mathf.Cos(a)*3);
                        var start=new Vector3(0,-4,5);
                        var branch=Rock("Rama de amatista",(start+tip)*.5f,new Vector3(.43f,(tip-start).magnitude*.54f,.43f),j%3==0?rose:stone,false,site);
                        branch.transform.localRotation=Quaternion.FromToRotation(Vector3.up,tip-start);
                        Rock("Flor",tip,new Vector3(.56f,1.1f,.56f),j%2==0?rose:pearl,false,site);
                    }
                }
                if(i==3)
                {
                    Ring(new Vector3(0,1,6),5,36,.66f,brass);
                    Ring(new Vector3(0,1,6),3.6f,24,.26f,pearl);
                    for(int j=0;j<12;j++)
                    {
                        float a=j*Mathf.PI/6;
                        Block(new Vector3(4.2f*Mathf.Cos(a),1+4.2f*Mathf.Sin(a),6),new Vector3(1,.18f,.2f),chalk)
                            .transform.localRotation=Quaternion.Euler(0,0,30*j);
                    }
                    Block(new Vector3(0,2.6f,5.6f),new Vector3(.24f,3.2f,.24f),rose);
                    Block(new Vector3(1,1,5.6f),new Vector3(2,.26f,.26f),pearl);
                }
                if(i==4)
                {
                    for(int j=0;j<8;j++)
                    {
                        float r=5-.062f*j*j;
                        float z=j*1.8f;
                        Shape("Vértebra",PrimitiveType.Sphere,new Vector3(0,-3.7f,z),new Vector3(2,1.4f,1.65f),chalk,true,site);
                        for(int s=-1;s<=1;s+=2)
                            for(int k=0;k<7;k++)
                            {
                                float a=(k+.5f)*.36f;
                                var p=new Vector3(s*r*Mathf.Sin(a),-3.7f+r*(1-Mathf.Cos(a)),z);
                                Block(p,new Vector3(.57f-k*.047f,r*.39f,.5f),chalk)
                                    .transform.localRotation=Quaternion.Euler(0,0,s*(a*Mathf.Rad2Deg-90));
                            }
                    }
                }
            }
        }
    }
}
