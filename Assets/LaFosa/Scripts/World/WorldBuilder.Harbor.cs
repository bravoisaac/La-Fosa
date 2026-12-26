using UnityEngine;

namespace LaFosa
{
    public sealed partial class WorldBuilder
    {
        void BuildHarbor()
        {
            BuildBay();
            var navy=Mat("Azul del puerto",new Color(.035f,.17f,.22f));
            var sand=Mat("Piedra de playa",new Color(.85f,.76f,.53f));
            var pine=Mat("Ciprés costero",new Color(.11f,.36f,.24f));
            var sage=Mat("Brote",new Color(.28f,.57f,.29f));
            var timber=Mat("Roble marino",new Color(.39f,.21f,.1f));
            var chalk=Mat("Cal",new Color(.96f,.89f,.7f));
            var red=Mat("Terracota",new Color(.82f,.17f,.07f));
            var gold=Mat("Luz del faro",new Color(1,.71f,.23f),true);
            var jade=Mat("Verde océano",new Color(.09f,.55f,.53f));
            var basalt=Mat("Acantilado",new Color(.31f,.35f,.39f));
            var bright=Mat("Anillo de inmersión",new Color(.17f,1,.87f),true);
            bright.SetColor("_EmissionColor",new Color(.14f,1.45f,1.22f));
            GameObject Box(Vector3 p,Vector3 size,Material m,bool solid=false)
                => Shape("Puerto",PrimitiveType.Cube,p,size,m,solid);
            GameObject Pole(Vector3 p,float diameter,float height,Material m,bool solid=false)
                => Shape("Poste",PrimitiveType.Cylinder,p,new Vector3(diameter,height/2,diameter),m,solid);
            void Beam(Vector3 a,Vector3 b,float width,Material m)
            {
                var obj=Box((a+b)/2,new Vector3(width,(b-a).magnitude,width),m);
                obj.transform.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
            }
            void Sign(string title,Vector3 p,float width,float height,float font,bool reverse=false)
            {
                Box(p,new Vector3(width,height,.15f),navy);
                Box(p+Vector3.up*height*.48f,new Vector3(width,.07f,.19f),sand);
                var label=Label(title,p+Vector3.forward*(reverse?.1f:-.1f),font,new Color(1,.91f,.68f));
                label.GetComponent<Billboard>().enabled=false;
                label.transform.rotation=Quaternion.Euler(0,reverse?180:0,0);
            }
            // Breakwater and alternating bands of the lighthouse.
            Vector3 cape=new Vector3(-28,0,18);
            for(int i=0;i<18;i++)
            {
                float a=i*2.4f, r=4+i%5;
                Rock("Escollera",cape+new Vector3(r*Mathf.Cos(a),.5f,r*Mathf.Sin(a)),
                    new Vector3(4,3+i%3,4),basalt);
            }
            Pole(cape,13,8,basalt,true);
            for(int k=0;k<5;k++)
            {
                Pole(cape+Vector3.up*(5.4f+k*2.8f),5.8f-k*.5f,2.82f,k%2==0?chalk:red,true);
                Box(cape+new Vector3(0,5.4f+k*2.8f,-2.9f+k*.25f),new Vector3(.54f,1,.15f),navy);
            }
            Pole(cape+Vector3.up*18,5.6f,.6f,navy);
            Pole(cape+Vector3.up*19.45f,3,2.4f,gold);
            Pole(cape+Vector3.up*20.8f,4.6f,.4f,red);
            for(int j=0;j<8;j++)
            {
                float a=j*Mathf.PI/4;
                Pole(cape+new Vector3(1.58f*Mathf.Cos(a),19.4f,1.58f*Mathf.Sin(a)),.15f,2.6f,navy);
                Pole(cape+Vector3.up*(21+j*.18f),4.3f-j*.53f,.2f,red);
            }
            Pole(cape+Vector3.up*23,.13f,2,navy);
            for(int k=0;k<9;k++)
            {
                float x=31+k*2.6f;
                float y=4+Mathf.Sin(k*.6f)*3;
                Rock("Cabo del este",new Vector3(x,y,31+Mathf.Cos(k)*3),new Vector3(8,y+7,10),basalt);
                Rock("Pradera",new Vector3(x,2*y+5,31+Mathf.Cos(k)*3),new Vector3(3.5f,2.7f,4),pine,false);
            }
            // A clear seaward axis, with separate signs for returning divers.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*4.6f;
                Box(new Vector3(x,5.9f,-13),new Vector3(.45f,5.8f,.48f),timber,true);
                Box(new Vector3(x,3.6f,-13),new Vector3(.85f,1.2f,.85f),navy,true);
                Pole(new Vector3(x,9,-13),.52f,.54f,gold);
                Beam(new Vector3(x,6.4f,-13),new Vector3(x*.65f,8,-13),.23f,timber);
                for(int k=0;k<3;k++)
                {
                    float z=-17-14*k;
                    for(int j=0;j<5;j++)
                        Box(new Vector3(side*(6.7f+j),3.106f,z),new Vector3(.7f,.024f,.17f),chalk);
                }
            }
            Box(new Vector3(0,8,-13),new Vector3(10.5f,.38f,.65f),timber);
            Sign("C A L E T A    B R U M A",new Vector3(0,7.48f,-13),6.3f,1.05f,.31f);
            var back=Label("BIENVENIDO A CALETA BRUMA",new Vector3(0,7.48f,-12.88f),.235f,Color.white);
            back.GetComponent<Billboard>().enabled=false; back.transform.rotation=Quaternion.Euler(0,180,0);
            Sign("← PESCA     /     MINERÍA →",new Vector3(0,6.7f,-13),5.8f,.52f,.175f);
            Sign("BUCEO    /    ASTILLERO",new Vector3(0,6.7f,-12.81f),5.8f,.52f,.175f,true);
            for(int i=0;i<19;i++)
            {
                float z=-11.7f+i*.59f;
                var p=new Vector3(0,FloorHeight(0,z)+.048f,z);
                Box(p,new Vector3(3.6f,.065f,.56f),i%3==0?timber:Mat("Tabla salina",new Color(.59f,.39f,.2f))).transform.rotation=Quaternion.Euler(18.43f,0,0);
                if(i%4==0)
                    foreach(float x in new[]{-1.94f,1.94f})
                    {
                        Pole(p+new Vector3(x,.32f,0),.2f,1.25f,timber);
                        Pole(p+new Vector3(x,.9f,0),.22f,.15f,gold);
                    }
            }
            for(int j=0;j<3;j++)
            {
                float z=-19-j*13;
                for(int k=0;k<18;k++)
                {
                    Vector3 Strand(int n) => new Vector3(-9+n,8.3f-1.15f*Mathf.Sin(n*Mathf.PI/18),z);
                    Beam(Strand(k),Strand(k+1),.035f,navy);
                    var p=(Strand(k)+Strand(k+1))*.5f;
                    if(k%3==0) Shape("Guirnalda",PrimitiveType.Sphere,p-Vector3.up*.12f,Vector3.one*.26f,gold,false);
                    else Box(p-Vector3.up*.28f,new Vector3(.48f,.56f,.04f),k%3==1?red:jade).transform.Rotate(0,0,(k%2==0?1:-1)*9);
                }
            }
            // Awnings face the square. Leave each counter accessible.
            foreach(var shop in new[]{new Vector3(13,3,-25),new Vector3(-13,3,-39),new Vector3(13,3,-39)})
            {
                var paint=shop.x<0?jade:shop.z>-30?red:gold;
                for(int n=0;n<13;n++)
                {
                    var p=shop+new Vector3((n-6)*.61f,3.39f,3.6f);
                    var fabric=n%2==0?paint:chalk;
                    Box(p,new Vector3(.61f,.11f,1.75f),fabric).transform.Rotate(14,0,0);
                    Box(p+new Vector3(0,-.35f,.84f),new Vector3(.6f,.24f,.09f),fabric);
                }
                Sign(shop.x<0?"MAREA   /   BUCEO":shop.z>-30?"LA VETA   /   MINERÍA":"ASTILLERO BRUMA",shop+new Vector3(0,4.12f,4.1f),6.7f,.94f,.27f,true);
                for(int s=-1;s<=1;s+=2)
                {
                    var p=shop+new Vector3(s*3.57f,2.48f,4.1f);
                    Pole(p,.38f,.56f,gold);
                    Pole(p+Vector3.up*.32f,.5f,.1f,navy);
                }
            }
            foreach(float x in new[]{-22f,22f,-33f,33f,-7f,7f})
            foreach(float z in new[]{-49f,-31f,-9f})
            {
                if(Mathf.Abs(x)<10 && z>-40) continue;
                float h=FloorHeight(x,z);
                Pole(new Vector3(x,h+1.65f,z),.45f,3.5f,timber,true);
                for(int n=0;n<3;n++)
                    Rock("Ciprés",new Vector3(x,h+3+n*1.35f,z),new Vector3(2-n*.4f,2.1f,2-n*.4f),n==2?sage:pine,false);
            }
            // Street-facing windows and planters frame the path to each counter.
            foreach(Vector3 home in new[]{new Vector3(-13,3,-23),new Vector3(13,3,-25),new Vector3(-13,3,-39),new Vector3(13,3,-39)})
            {
                float s=-Mathf.Sign(home.x);
                for(int n=-1;n<=1;n++)
                {
                    Vector3 p=home+new Vector3(s*4.13f,2,n*1.86f);
                    Box(p,new Vector3(.18f,1.78f,1.38f),chalk);
                    Box(p+Vector3.right*s*.11f,new Vector3(.09f,1.52f,1.15f),navy);
                    Box(p+Vector3.right*s*.17f,new Vector3(.06f,1.5f,.08f),sand);
                    Box(p+Vector3.right*s*.17f,new Vector3(.06f,.08f,1.15f),sand);
                    Box(p+new Vector3(s*.25f,-.96f,0),new Vector3(.58f,.36f,1.51f),timber);
                    for(int j=-1;j<=1;j++)
                        Rock("Flor de costa",p+new Vector3(s*.35f,-.65f,j*.42f),new Vector3(.26f,.34f,.25f),j==0?red:sage,false);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                Box(new Vector3(s*5.75f,3.095f,-30),new Vector3(.34f,.02f,34.6f),sand);
                for(int j=0;j<17;j++)
                {
                    Box(new Vector3(s*2.92f,3.098f,-13.6f-j*2),new Vector3(5.45f,.018f,.046f),timber);
                    Box(new Vector3(s*1.91f,3.10f,-14.5f-j*2),new Vector3(.06f,.021f,1.89f),sand);
                }
                foreach(float z in new[]{-15.5f,-25f,-42f})
                {
                    var p=new Vector3(s*5,3.4f,z);
                    Box(p,new Vector3(1,.68f,1.9f),timber,true);
                    Box(p+Vector3.up*.32f,new Vector3(1.12f,.12f,2),sand);
                    for(int j=-1;j<=1;j++)
                        Rock("Arbusto",p+new Vector3(0,.62f,j*.57f),new Vector3(.65f,.86f,.64f),j==0?sage:pine,false);
                }
            }
            var tower=new Vector3(0,3,-51);
            Box(tower+Vector3.up*5,new Vector3(6,10,5),chalk,true);
            Box(tower+Vector3.up*11.8f,new Vector3(5,4.4f,5),jade,true);
            for(int n=0;n<8;n++)
                Box(tower+Vector3.up*(14.2f+n*.38f),new Vector3(6.6f-.8f*n,.41f,6.6f-.8f*n),red);
            foreach(int s in new[]{-1,1})
            {
                Box(tower+new Vector3(s*2.62f,5,2.5f),new Vector3(.36f,10,.26f),timber);
                Box(tower+new Vector3(0,5+s*4.65f,0),new Vector3(6.6f,.4f,5.6f),navy);
            }
            Box(tower+new Vector3(0,2,2.55f),new Vector3(2.5f,4,.2f),timber);
            Sign("CALETA BRUMA",tower+new Vector3(0,6.85f,2.7f),5.3f,1.2f,.32f,true);
            var clock=tower+new Vector3(0,11.85f,2.62f);
            Pole(clock,3.8f,.25f,navy).transform.Rotate(90,0,0);
            Pole(clock+Vector3.forward*.15f,3.42f,.14f,chalk).transform.Rotate(90,0,0);
            for(int n=0;n<12;n++)
            {
                float angle=n*Mathf.PI/6;
                Box(clock+new Vector3(1.45f*Mathf.Cos(angle),1.45f*Mathf.Sin(angle),.24f),new Vector3(.27f,.11f,.07f),navy).transform.Rotate(0,0,30*n);
            }
            Beam(clock+Vector3.forward*.28f,clock+new Vector3(.85f,.66f,.28f),.14f,navy);
            Beam(clock+Vector3.forward*.28f,clock+new Vector3(-.66f,.45f,.28f),.16f,navy);
            for(int k=0;k<49;k++)
                Box(new Vector3(9,2.44f,-11.69f+k*.61f),new Vector3(3.96f,.045f,.577f),k%3==0?timber:Mat("Tabla salina",new Color(.59f,.39f,.2f)));
            // Shoreline lamps outline the dock without obstructing mooring.
            for(int n=0;n<5;n++)
            foreach(float x in new[]{7.15f,10.85f})
            {
                var p=new Vector3(x,2.85f,-9+n*6);
                Pole(p,.19f,1.2f,timber);
                Pole(p+Vector3.up*.62f,.23f,.18f,gold);
            }

            // The buoys lead to a luminous collar around the original 8 m shaft.
            for(int j=0;j<8;j++)
            {
                float z=52+j*3;
                float y=-Mathf.Lerp(2,24,j/7f);
                foreach(int s in new[]{-1,1})
                    Shape("Guía hacia la fosa",PrimitiveType.Sphere,new Vector3(2.6f*s,y,z),Vector3.one*.35f,bright,false);
            }
            for(int m=0;m<3;m++)
            {
                float depth=new[]{27,55,87}[m], radius=8-m*1.5f;
                for(int j=0;j<32;j++)
                {
                    float a=j*Mathf.PI/16;
                    var p=new Vector3(radius*Mathf.Sin(a),-depth,76+radius*Mathf.Cos(a));
                    Box(p,new Vector3(radius*.2f,.28f,.43f),j%4==0?gold:bright).transform.rotation=Quaternion.Euler(0,a*Mathf.Rad2Deg,0);
                    if(m==2 && j%4==0 && j!=16)
                    {
                        Pole(p+Vector3.up*2,.76f,6,basalt,true);
                        Rock("Punta de luz",p+Vector3.up*5.5f,new Vector3(.52f,1.2f,.52f),bright,false);
                    }
                }
            }
            for(int d=30;d<87;d+=4)
                Shape("Hilo de entrada",PrimitiveType.Sphere,new Vector3(0,-d,76),Vector3.one*.35f,bright,false);
        }
    }
}
