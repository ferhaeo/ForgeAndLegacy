using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        // This is a demonstration piece. It is never taken out of the trade inventory.
        Transform sampleBlade;
        float inspectSample;
        readonly Vector3 samplePoint=new(2.858f,1.155f,.404f);
        void MerchantsTray(Transform fixtures,Transform irons)
        {
            var tray=Group("Numune rafı",U(3.059f,0,.49f),fixtures);
            var wood=Surface("Timber","CB9E75",.24f,0,.86f);
            var runner=Surface("Wool","A62921",.18f,0,2);
            ColliderOnly(tray,"Teşhir",U(0,.513f,0),U(.548f,1.023f,1.19f));
            Block(tray,"Taban",wood,U(0,.931f,0),U(.552f,.173f,1.201f),.013f);
            Block(tray,"Kaide",wood,U(0,.235f,0),U(.49f,.058f,1.09f),.008f);
            Block(tray,"Kumaş",runner,U(0,1.024f,0),U(.549f,.012f,.96f),.003f);
            Block(tray,"Saçak",runner,U(-.281f,.827f,0),U(.021f,.404f,.96f),.008f);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=-1;j<=1;j+=2)
                    Block(tray,"Ayak",wood,U(.185f*s,.431f,j*.497f),U(.088f,.87f,.088f),.005f);
                Block(tray,"Şerit",bronze,U(-.294f,.827f,.421f*s),U(.008f,.403f,.02f));
                Block(tray,"Şerit",bronze,U(-.294f,.676f+s*.019f,0),U(.008f,.014f,.957f));
            }
            Prop("Weave",tray,U(.006f,.272f,0),.771f,U(0,91,0));
            Prop("Bowl",tray,U(.014f,1.032f,-.388f),.332f,U(0,35,0));
            Prop("Pitcher",tray,U(.062f,1.031f,.393f),.371f,U(0,85,0));
            for(int i=0;i<3;i++)
            {
                var pt=samplePoint+U(.173f*i,-.124f,.087f*i);
                Band(irons,bronze,pt,.032f,.058f,.058f);
                Band(irons,forgeIron,pt+Vector3.up*.025f,.027f,.039f,.039f);
                if(i>0)Prop("Dagger",irons,pt+Vector3.up*.048f,.425f-.039f*i,U(0,19+34*i,0));
            }
            sampleBlade=Prop("Dagger",parent,samplePoint-Vector3.up*.078f,.491f,U(0,0,0));
            sampleBlade.name="Numune hançer";
            Prop("Jug",irons,U(-3.602f,1.055f,1.844f),.357f,U(0,-38,0));
            Prop("Bowl",irons,U(-3.552f,1.056f,2.181f),.311f,U(0,18,0));
            Prop("Mace",irons,U(3.579f,1.147f,2.239f),.941f,U(-90,-7,0));
            Prop("Weave",fixtures,U(-3.668f,.017f,2.981f),.941f,U(0,-21,0));
            for(int i=0;i<5;i++)
                Prop("Mace",irons,U(-3.52f-i*.097f,.036f,2.923f+.115f*(i%2)),1.313f-(i%2)*.181f,U(-7+i*4,0,i*7-17));

            // Narrow wool hangings over the two tool rails beside the chimney.
            for(int s=-1;s<=1;s+=2)
            {
                var mount=Group("Ocak sancağı",U(s*2.104f,3.442f,3.289f),fixtures);
                Rod(mount,U(-.544f,.012f,0),U(.544f,.012f,0),.027f,bronze);
                Vector3 Cloth(float u,float v)=>U((u-.5f)*.847f,-v*(.859f+.21f*(1-Mathf.Abs(u*2-1))),.027f*Mathf.Sin(u*27+v)-.039f*v);
                Panel(mount,"Yün",runner,28,10,Cloth);
                for(int n=0;n<2;n++)
                    Panel(mount,"İşleme",bronze,28,1,(u,v)=>Cloth(u,.831f+n*.069f+v*.032f)-Vector3.forward*.007f);
                for(int n=-1;n<=1;n+=2)
                {
                    Rod(mount,U(-.154f*n,-.573f,-.084f),U(.147f*n,-.235f,-.084f),.016f,bronze);
                    Rod(mount,U(.08f*n,-.17f,-.084f),U(.224f*n,-.301f,-.084f),.036f,bronze);
                }
            }
        }
        void HandleSample()
        {
            if(!sampleBlade)return;
            float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.412f,inspectSample));
            float lift=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.47f,1,inspectSample));
            var arm=arms[1];
            var wrist=Quaternion.Euler(-12*lift,90-31*lift,15*lift+21*lift*Mathf.Sin(Time.time*3.6f));
            var point=samplePoint+U(-.159f,.242f+.027f*Mathf.Sin(Time.time*3.15f),.069f)*lift;
            var grip=U(-.029f,0,.09f);
            if(reach>0)
            {
                var target=point-wrist*grip;
                SolveArm(arm,Vector3.Lerp(arm.palm.position,target,reach),visitor.right*.68f-Vector3.up);
                arm.palm.rotation=Quaternion.Slerp(arm.palm.rotation,wrist,reach);
                arm.grip.SetBlendShapeWeight(0,Mathf.Lerp(22,100,Mathf.InverseLerp(.31f,.46f,inspectSample)));
                buyerHead.localRotation=Quaternion.Slerp(buyerHead.localRotation,Quaternion.Euler(28-21*lift,14,4),reach);
            }
            var spin=wrist*Quaternion.Euler(0,-90,0);
            if(lift>0)point=arm.palm.position+wrist*grip;
            sampleBlade.SetPositionAndRotation(point-spin*Vector3.up*.078f,spin);
        }
    }
}
