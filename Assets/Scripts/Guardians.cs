using UnityEngine;

namespace Brinebell
{
    public static class Guardians
    {
        const string Gold = "FFB835", Cream = "FFF1B6", Ink = "132856", Mint = "56FBE3";

        public static void Build(Transform p, int route)
        {
            switch (route)
            {
                case 0: Puffy(p); break;
                case 1: Crab(p); break;
                case 2: LagoonFood.Build(p,3); break;
                case 3: Zeppelin(p); break;
                case 4: Dragon(p); break;
                case 5: CirrusFood.Build(p,3); break;
                case 6: Ray(p); break;
                case 7: Engine(p); break;
                case 8: OrbitFood.Build(p,3); break;
            }
        }

        static void Face(Transform p, float y, float z)
        {
            for (int s=-1;s<=1;s+=2)
            {
                Part.Put(p,"ball",Ink,s*.27f,y,z,.21f,.29f,.16f);
                Part.Put(p,"ball","FFFFFF",s*.27f-.025f,y+.065f,z-.072f,.075f,.085f,.04f);
                Part.Put(p,"ball","FF766D",s*.4f,y-.16f,z+.05f,.21f,.09f,.12f);
            }
            Part.Put(p,"ball",Ink,0,y-.14f,z-.046f,.18f,.13f,.13f);
            Part.Put(p,"ball","FF7464",0,y-.18f,z-.097f,.105f,.05f,.05f);
        }

        static void Puffy(Transform p)
        {
            Part.Put(p,"ball","FF7024",0,0,0,1.7f,1.6f,1.65f);
            Part.Put(p,"ball",Gold,0,-.11f,-.085f,1.61f,1.36f,1.57f);
            Part.Put(p,"ball",Cream,0,-.33f,-.13f,1.45f,1.03f,1.34f);
            for (int i=-4;i<=4;i++)
            {
                float a=i*.42f;
                Part.Put(p,"cone",Gold,Mathf.Sin(a)*.84f,Mathf.Cos(a)*.84f,.07f,.23f,.4f,.23f,0,0,-i*24);
            }
            for (int s=-1;s<=1;s+=2)
                Part.Put(p,"drop",Mint,s*.86f,-.18f,-.19f,.32f,.72f,.46f,0,0,-s*65);
            Face(p,.08f,-.8f);
        }

        static void Crab(Transform p)
        {
            Part.Put(p,"ball","E73876",0,.2f,0,1.65f,.92f,1.52f);
            Part.Put(p,"drum",Cream,0,0,0,1.6f,.25f,1.49f);
            Part.Put(p,"ball","FF6683",0,-.2f,0,1.65f,.9f,1.52f);
            for (int s=-1;s<=1;s+=2)
            {
                Part.Put(p,"ball","FC583C",s*.82f,.09f,0,.26f,.84f,.32f,0,0,-s*49);
                for(int h=-1;h<=1;h+=2)
                    Part.Put(p,"drop","FF5635",s*1.12f+h*.11f,.43f,0,.35f,.61f,.4f,0,0,-h*28);
                for(int j=0;j<3;j++)
                    Part.Put(p,"drop","FA4738",s*(.35f+j*.18f),-.51f,j*.1f,.19f,.7f,.2f,0,0,s*(163-j*9));
            }
            Face(p,.17f,-.74f);
        }

        static void Zeppelin(Transform p)
        {
            Part.Put(p,"ball","74384F",0,.28f,0,2,1.23f,1.35f);
            Part.Put(p,"ball","BF6152",0,.4f,0,1.94f,1.05f,1.31f);
            for (int s=-1;s<=1;s+=2)
            {
                Part.Put(p,"ring",Gold,s*.6f,.28f,0,1.1f,.11f,1.21f,0,0,90);
                Part.Put(p,"box",Cream,s*.32f,-.39f,0,.05f,.63f,.05f,0,0,-s*17);
                Part.Put(p,"drop","FF5961",s*1,.34f,0,.34f,.85f,.6f,0,0,-s*120);
            }
            Part.Put(p,"box","993647",0,-.69f,0,.72f,.36f,.56f);
            Part.Put(p,"box",Gold,0,-.53f,0,.79f,.1f,.62f);
            Face(p,.33f,-.65f);
        }

        static void Dragon(Transform p)
        {
            Part.Put(p,"ball",Gold,0,-.09f,0,1.4f,1.64f,1.43f);
            Part.Put(p,"ball","FFEB97",0,-.36f,-.19f,1.15f,1.05f,1.27f);
            Part.Put(p,"drop","F76532",0,.73f,0,.38f,.89f,.48f);
            for(int s=-1;s<=1;s+=2)
            {
                Part.Put(p,"cone",Cream,s*.39f,.65f,0,.34f,.61f,.32f,0,0,-s*26);
                for(int j=0;j<4;j++)
                    Part.Put(p,"drop",j%2==0?"FF5F34":"FF9527",s*(.94f-j*.044f),.35f-j*.19f,.12f,
                        .45f,1.36f-j*.17f,.25f,0,0,-s*(57+j*15));
            }
            Face(p,.1f,-.68f);
        }

        static void Ray(Transform p)
        {
            Part.Put(p,"stone","5431CE",0,0,0,1.38f,1.36f,1.6f);
            Part.Put(p,"stone","3DA5EE",0,-.12f,-.07f,1.3f,1.07f,1.55f);
            for(int s=-1;s<=1;s+=2)
            {
                Part.Put(p,"gem","4432BC",s*.81f,.12f,0,1,1.55f,.7f,0,0,-s*56);
                Part.Put(p,"gem",Mint,s*.9f,.15f,-.18f,.3f,1.02f,.42f,0,0,-s*56);
                Part.Put(p,"gem","F074D6",s*.95f,-.15f,0,.59f,.42f,.42f);
            }
            Part.Put(p,"gem",Mint,0,.57f,-.13f,.45f,1.04f,.42f);
            Face(p,0,-.74f);
        }

        static void Engine(Transform p)
        {
            Part.Put(p,"ball",Ink,0,0,0,1.49f,1.49f,1.49f);
            Part.Put(p,"ring",Gold,0,0,0,2.32f,.11f,2.32f,69,0,24);
            Part.Put(p,"ring","F2668B",0,0,0,2.7f,.08f,2.7f,21,0,-36);
            Part.Put(p,"ring",Mint,0,0,-.58f,1.02f,.18f,1.02f,90);
            Part.Put(p,"ball","FF663B",0,0,-.66f,.75f,.75f,.75f);
            Part.Put(p,"gem",Cream,0,0,-1,.29f,.58f,.22f);
            for (int i=0;i<10;i++)
            {
                float a=i*Mathf.PI*.2f;
                Part.Put(p,"box",Gold,Mathf.Sin(a)*.76f,Mathf.Cos(a)*.76f,0,.22f,.38f,.34f,0,0,-i*36);
            }
        }

        public static void Beacon(Transform p)
        {
            Part.Put(p,"ring",Gold,0,0,0,3.5f,.22f,3.5f,90);
            Part.Put(p,"ring",Cream,0,0,0,2.91f,.27f,2.91f,90);
            for(int i=0;i<8;i++)
            {
                float a=i*Mathf.PI*.25f;
                Part.Put(p,"gem",Mint,Mathf.Sin(a)*1.85f,Mathf.Cos(a)*1.85f,0,.34f,.64f,.38f,0,0,-i*45);
            }
        }
    }
}
