using UnityEngine;

namespace LaFosa
{
    public sealed partial class WorldBuilder
    {
        void BuildBay()
        {
            Material rock=Mat("Granito del arco",new Color(.29f,.37f,.41f));
            Material slate=Mat("Piedra húmeda",new Color(.16f,.24f,.29f));
            Material turf=Mat("Pastos del cabo",new Color(.34f,.52f,.17f));
            Material green=Mat("Huiro del arco",new Color(.09f,.36f,.22f));
            Material plank=Mat("Casco de alerce",new Color(.42f,.22f,.09f));
            Material ribs=Mat("Cuadernas oscuras",new Color(.21f,.105f,.055f));
            Material linen=Mat("Lona del velero",new Color(.76f,.66f,.44f));
            Material coral=Mat("Anémona rosa",new Color(1,.14f,.38f),true);
            Material lamp=Mat("Ruta de la bahía",new Color(1,.69f,.16f),true);
            lamp.SetColor("_EmissionColor",new Color(1.4f,.56f,.08f));
            void Spar(Vector3 a,Vector3 b,float size,Material m,bool solid=false)
            {
                var obj=Shape("Travesaño",PrimitiveType.Cylinder,(a+b)/2,new Vector3(size,(a-b).magnitude/2,size),m,solid);
                obj.transform.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
            }
            var arch=TrenchSites.Point(5);
            // A sea arch with a central channel wide enough for either vessel.
            for(int j=0;j<=16;j++)
            {
                float a=j*Mathf.PI/16;
                var p=arch+new Vector3(10*Mathf.Cos(a),12*Mathf.Sin(a),.8f*Mathf.Sin(3*a));
                var slab=Shape("Dovela de granito",PrimitiveType.Cube,p,new Vector3(4.6f+.6f*Mathf.Sin(j),2.72f,6.2f),j%3==0?slate:rock);
                slab.transform.Rotate(0,0,a*Mathf.Rad2Deg);
                foreach(int s in new[]{-1,1})
                    Rock("Estrato",p+new Vector3(0,.7f,s*2.8f),new Vector3(2.7f,2.6f,1.8f),rock,false).transform.Rotate(0,0,j*13);
                if(j>=3 && j<=13)
                    Rock("Cornisa verde",p+Vector3.up*2.35f,new Vector3(2.7f,1.05f,3.2f),turf,false);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var foot=arch+Vector3.right*s*10;
                Shape("Base del arco",PrimitiveType.Cylinder,foot+Vector3.down*4,new Vector3(6,6,7),slate);
                for(int i=0;i<6;i++)
                {
                    var p=foot+new Vector3(s*(2+i*1.7f),0,Mathf.Sin(i*4)*2);
                    float h=2.5f+6*Mathf.Sin(i*.61f);
                    Rock("Cantil",p,new Vector3(4,h,5),rock);
                    Rock("Musgo",p+Vector3.up*(h-.55f),new Vector3(2.15f,1.15f,2.8f),turf,false);
                    if(i%2==0)
                    {
                        Spar(p+Vector3.up*h,p+Vector3.up*(h+3),.34f,ribs);
                        Rock("Ciprés",p+Vector3.up*(h+3),new Vector3(1.46f,3.2f,1.5f),green,false);
                    }
                }
                var mark=arch+new Vector3(s*5,0,-4);
                Shape("Boya del arco",PrimitiveType.Sphere,mark,new Vector3(1.1f,1.4f,1.1f),lamp,false);
                Spar(mark,mark+Vector3.up*1.55f,.1f,linen);
            }
            foreach(var p in new[]{new Vector3(-7,0,31),new Vector3(-16,0,32),new Vector3(-25,0,32),new Vector3(-34,0,32),new Vector3(-34,0,53),new Vector3(-26,0,60),new Vector3(-18,0,67)})
            {
                Shape("Boya dorada",PrimitiveType.Sphere,p,new Vector3(.8f,1,.8f),lamp,false);
                Spar(p,p+Vector3.up*1.3f,.065f,linen);
                Shape("Banderín del desvío",PrimitiveType.Cube,p+new Vector3(.32f,1.17f,0),new Vector3(.66f,.32f,.032f),lamp,false);
            }
            // The wreck sits on the western 52 m shelf. Leave the broken stern open.
            var wreck=TrenchSites.Point(6);
            var keel=wreck+Vector3.down*4;
            for(int j=-6;j<=6;j++)
            {
                float half=3.35f-.047f*j*j;
                var p=keel+Vector3.forward*j*1.16f;
                Shape("Cubierta del Aurora",PrimitiveType.Cube,p,new Vector3(half*2,.22f,1.13f),plank);
                for(int s=-1;s<=1;s+=2)
                {
                    var rim=p+new Vector3(s*half,0,0);
                    Spar(p-Vector3.up*2,rim,.25f,ribs);
                    float h=j<-3?1:2.3f+.4f*Mathf.Cos(j*2);
                    Spar(rim,rim+Vector3.up*h,.22f,ribs,true);
                    if(j>-4 && j!=1)
                        Shape("Borda del Aurora",PrimitiveType.Cube,rim+Vector3.up*.76f,new Vector3(.2f,1.55f,1.23f),plank);
                    if(j%2==0)
                        for(int n=-2;n<=2;n++)
                        {
                            var tip=rim+new Vector3(n*.22f,h+.65f+.21f*Mathf.Cos(n*4),n*.14f);
                            Spar(rim+Vector3.up*(h-.2f),tip,.08f,coral);
                            Rock("Pólipo",tip,Vector3.one*.13f,lamp,false);
                        }
                }
            }
            var mast=keel+new Vector3(0,0,2.6f);
            Spar(mast,mast+Vector3.up*13,.38f,ribs,true);
            for(int k=0;k<2;k++)
            {
                var yard=mast+Vector3.up*(11-k*4.2f);
                Spar(yard-Vector3.right*4,yard+Vector3.right*4,.22f,plank);
                for(int s=-1;s<=1;s+=2) Spar(yard+Vector3.right*s*4,keel+new Vector3(s*2.5f,0,-4),.044f,linen);
                for(int j=-5;j<=5;j++)
                {
                    float h=2.9f+.64f*Mathf.Cos(j*2+k);
                    if(j==k+2 || j==-4) h*=.4f;
                    var p=yard+new Vector3(.61f*j,-h/2,-.21f);
                    Shape("Vela desgarrada",PrimitiveType.Cube,p,new Vector3(.608f,h,.055f),linen,false).transform.Rotate(9,0,0);
                }
            }
            var glow=new GameObject("Farol del Aurora").AddComponent<Light>();
            glow.transform.SetParent(root,false); glow.transform.position=wreck+new Vector3(0,1,-3);
            glow.type=LightType.Point; glow.range=19; glow.intensity=3.4f; glow.color=new Color(1,.7f,.35f);
            // Amber diving line, outside the central descent and the mooring.
            for(int i=0;i<=12;i++)
            {
                var p=Vector3.Lerp(new Vector3(-18,-1,67),wreck+new Vector3(0,0,-5),i/12f);
                Shape("Guía del naufragio",PrimitiveType.Sphere,p,Vector3.one*.36f,lamp,false);
            }
        }
    }
}
