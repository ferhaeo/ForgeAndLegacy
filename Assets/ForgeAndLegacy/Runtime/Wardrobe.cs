using UnityEngine;
using System;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        // One surface per panel, with its selvage and seams sampled from the same drape.
        Transform Panel(Transform parent,string name,Material mat,int cols,int rows,Func<float,float,Vector3> point)
        {
            var pos=new Vector3[(cols+1)*(rows+1)];var uv=new Vector2[pos.Length];
            var tri=new int[6*cols*rows];int q=0;
            for(int y=0;y<=rows;y++)
            for(int x=0;x<=cols;x++)
            {
                int k=y*(cols+1)+x;
                float u=(float)x/cols,v=(float)y/rows;
                pos[k]=point(u,v);uv[k]=new Vector2(u,v);
                if(x==0||y==0)continue;
                tri[q++]=k-cols-2;tri[q++]=k-cols-1;tri[q++]=k;
                tri[q++]=k-cols-2;tri[q++]=k;tri[q++]=k-1;
            }
            var mesh=new Mesh{name=name,vertices=pos,uv=uv,triangles=tri};
            mesh.RecalculateNormals();mesh.RecalculateTangents();generated.Add(mesh);
            return Shape(parent,name,mesh,mat,Vector3.zero);
        }
        void Boots(Transform shin,Transform foot,int s)
        {
            var leather=Surface("P4","997966",.3f);
            Form(shin,leather,Vector3.zero,new[]{
                R(-.435f,.058f,.073f),R(-.37f,.064f,.073f),R(-.36f,.072f,.081f),
                R(-.33f,.067f,.078f),R(-.25f,.088f,.104f,0,-.012f),R(-.165f,.094f,.11f,0,-.011f),
                R(-.122f,.093f,.11f,0,-.01f),R(-.11f,.086f,.101f),R(-.108f,0,0)},32,.88f,.021f);
            Band(shin,hide,U(0,-.134f,-.01f),.056f,.101f,.116f);
            Band(shin,leather,U(0,-.172f,-.01f),.012f,.099f,.115f);
            Band(shin,hide,U(0,-.324f,0),.027f,.073f,.084f);
            Form(foot,leather,Vector3.zero,new[]{R(-.067f,.071f,.145f,0,.058f),R(-.03f,.074f,.144f,0,.056f),
                R(.001f,.068f,.126f,0,.04f),R(.033f,.062f,.093f,0,.017f),R(.099f,.061f,.077f),R(.104f,0,0)},32,.68f);
            Band(foot,black,U(0,-.067f,.056f),.033f,.076f,.15f,.64f);
            Link(shin,bronze,U(s*.07f,-.326f,.018f),.012f,.0025f,.86f).localRotation=Quaternion.Euler(0,s*72,0);
        }
        void Bracer(Transform arm,int side,bool hunter)
        {
            var leather=Surface("P4",hunter?"AC7450":"6A4A39",.37f);
            Form(arm,leather,Vector3.zero,new[]{R(-.29f,.036f,.039f),R(-.279f,.049f,.046f),
                R(-.19f,.055f,.059f),R(-.13f,.069f,.067f),R(-.067f,.076f,.078f),R(-.048f,.061f,.069f)},32,.91f);
            for(int i=0;i<2;i++)
            {
                float y=-.075f-i*.171f,r=.079f-i*.025f;
                Band(arm,hide,U(0,y,0),.032f,r,r+.002f);
                Band(arm,bronze,U(0,y+.012f,0),.003f,r+.001f,r+.003f);
                Band(arm,bronze,U(0,y-.012f,0),.003f,r+.001f,r+.003f);
                Band(arm,gold,U(side*.018f,y,r+.001f),.008f,.006f,.004f);
            }
        }
        void Outfit(Transform chest,Transform hips,Transform neck,bool hunter)
        {
            var leather=Surface("P4","DEAF85",.27f);
            var wool=hunter?Surface("Wool","597875",.14f,0,3):Surface("P7","FDE1B0",.12f,0,2);
            var hem=Surface("P7",hunter?"644432":"CBA47D",.1f,0,2);
            var braid=Surface("","D8AD5D",.31f,.17f);
            // Full skirt under the belt covers the two fabric weights where they meet.
            Form(hips,wool,Vector3.zero,new[]{
                R(hunter?-.26f:-.18f,.233f,.163f,0,.018f),R(hunter?-.232f:-.158f,.232f,.16f,0,.018f),R(-.11f,.214f,.167f,0,.02f),
                R(-.02f,.204f,.162f,0,.026f),R(.037f,.189f,.15f,0,.025f),R(.086f,.184f,.15f,0,.026f),
                R(.119f,.191f,.146f,0,.03f),R(.154f,.171f,.139f,0,.026f)},56,1,.031f);
            if(hunter) Band(hips,hem,U(0,-.247f,.018f),.035f,.259f,.183f);
            Band(hips,leather,U(0,.047f,.023f),.088f,.205f,.163f);
            foreach(float y in new[]{.009f,.085f})Band(hips,hide,U(0,y,.023f),.008f,.207f,.165f);
            var buckle=Group("Buckle",U(0,.049f,.191f),hips);
            Link(buckle,gold,Vector3.zero,.049f,.006f,.77f);
            Rod(buckle,U(-.05f,0,0),U(.023f,0,.009f),.004f,gold);
            for(int j=1;j<5;j++)
            {
                float angle=j*.309f;
                Band(hips,bronze,U(-.207f*Mathf.Sin(angle),.048f,.023f+.163f*Mathf.Cos(angle)),.012f,.007f,.008f);
            }
            var pouch=Group("Purse",U(.156f,-.025f,.137f),hips);
            pouch.localRotation=Quaternion.Euler(0,38,-7);
            Form(pouch,hide,Vector3.zero,new[]{R(-.103f,0,0),R(-.096f,.065f,.04f),R(-.066f,.079f,.051f),R(.023f,.068f,.04f),R(.058f,.054f,.029f),R(.058f,0,0)},32,.66f);
            Band(pouch,leather,U(0,.02f,.011f),.065f,.074f,.043f,.58f);
            Band(pouch,gold,U(0,.004f,.056f),.013f,.008f,.008f);
            if(!hunter)
            {
                Form(chest,hem,U(0,0,.023f),new[]{R(.416f,.177f,.159f),R(.46f,.147f,.14f),R(.49f,.113f,.117f),R(.518f,.107f,.113f),R(.518f,.063f,.064f)},48,1,.018f);
                Band(chest,hide,U(0,.494f,.024f),.018f,.116f,.12f);
                // Split front leather apron, crossed straps and a smith's ring.
                Panel(chest,"Apron",leather,28,24,(u,v)=>{
                    float x=2*u-1,fold=Mathf.Sin(x*12+v*2);
                    return U(x*Mathf.Lerp(.239f,.148f,v),-.406f+.734f*v+.014f*fold*(1-v),
                        .211f+.096f*(1-v)-.041f*x*x+.006f*fold);
                });
                foreach(int s in new[]{-1,1})
                {
                    Panel(chest,"Yoke",hide,7,18,(u,v)=>{
                        float a=v*2.17f;
                        return U(s*(.086f+.063f*v)+(u-.5f)*.036f,.308f+.198f*Mathf.Sin(a),.197f*Mathf.Cos(a)+.01f);
                    });
                    Link(chest,gold,U(s*.087f,.313f,.21f),.016f,.003f);
                }
                Band(chest,hide,U(0,.039f,.067f),.072f,.215f,.194f);
                Link(chest,bronze,U(0,.039f,.267f),.044f,.006f,.72f);
                Rod(chest,U(-.039f,.039f,.267f),U(.017f,.039f,.274f),.004f,gold);
                return;
            }
            Vector3 Strap(float u,float v)
            {
                float x=Mathf.Lerp(-.144f,.002f,v)+(u-.5f)*.056f;
                return U(x,.046f+v*.172f-(u-.5f)*.049f,.197f-1.12f*x*x+.009f*Mathf.Sin(v*3.14f)-.035f*v*v*v);
            }
            Panel(chest,"Baldric",leather,8,22,Strap);
            foreach(float edge in new[]{.074f,.904f})
                Panel(chest,"Waxed seam",braid,1,21,(u,v)=>Strap(edge+.025f*u,v)+Vector3.forward*.0014f);
            for(int j=0;j<3;j++)
                Link(chest,bronze,Strap(.5f,.22f+j*.044f)+U(0,0,.003f),.006f,.0014f);
            HoodAndMantle(chest,neck,wool,hem,braid);
            var quiver=Group("Quiver",U(.098f,.272f,-.17f),chest);
            quiver.localRotation=Quaternion.Euler(8,0,-25);
            Band(quiver,hide,Vector3.zero,.54f,.072f,.072f);
            foreach(float y in new[]{-.239f,.231f,.259f})Band(quiver,bronze,U(0,y,0),.012f,.075f,.075f);
            for(int i=0;i<6;i++)
            {
                var shaft=Group("Ash arrow",U(.035f*Mathf.Cos(i),.397f+.018f*(i%3),.035f*Mathf.Sin(i)),quiver);
                shaft.localEulerAngles=U(0,i*36,i*2.8f-7);
                Band(shaft,leather,Vector3.zero,.36f,.004f,.004f);
                for(int j=0;j<3;j++)
                    Panel(shaft,"Flight",i%3==0?wool:braid,1,3,(u,v)=>U(.015f*u,.071f+.088f*v+.021f*u,0)).localEulerAngles=U(0,120*j,0);
            }
        }
        void HoodAndMantle(Transform chest,Transform neck,Material wool,Material hem,Material braid)
        {
            Vector3 Cape(float u,float v)
            {
                float a=(u-.5f)*Mathf.PI*2,front=Mathf.Cos(a);
                float f=.017f*Mathf.Sin(a*13+v*2)+.011f*Mathf.Sin(a*21-v*3);
                float x=(.324f-.222f*Mathf.Pow(v,5)+f*(1-v))*Mathf.Sin(a);
                float z=(.218f-.119f*Mathf.Pow(v,3)+f*(1-v))*front+.011f;
                float y=.214f+.309f*v-.036f*Mathf.Cos(a*2)*(1-v)+.049f*Mathf.Abs(Mathf.Sin(a))*(1-v)
                    -.59f*Mathf.Pow(Mathf.Max(0,-front),2)*(1-v)*(1-v)+.48f*f;
                return U(x,y,z);
            }
            Panel(chest,"Pine mantle",wool,112,26,Cape);
            foreach(float h in new[]{.012f,.052f,.095f})
                Panel(chest,"Woven border",h==.052f?braid:hem,112,2,(u,v)=>{
                    var p=Cape(u,h+v*(h==.052f?.012f:.034f));return p+U(p.x,0,p.z).normalized*.003f;
                });
            // Gathered cowl, with the rim lifted clear of the chin.
            Vector3 Collar(float u,float v)
            {
                float a=(u-.5f)*2*Mathf.PI;
                float front=Mathf.Cos(a);
                float folds=Mathf.Sin(v*17+1.2f*Mathf.Sin(a*2)+.3f*Mathf.Sin(6*a));
                float r=.244f-.109f*v*v+.006f*folds;
                float y=.384f+.132f*v-.094f*Mathf.Max(front,0)*(1-.28f*v)+.009f*Mathf.Cos(3*a+.42f*v);
                return U(Mathf.Sin(a)*r*1.11f,y,.016f+front*r*(front>0?1.016f:.84f));
            }
            Panel(chest,"Folded cowl",wool,86,32,Collar);
            Panel(chest,"Cowl binding",hem,86,4,(u,v)=>{
                var p=Collar(u,.021f*v);return p+U(p.x,0,p.z).normalized*.003f;
            });
            var rows=new[]{U(.146f,-.106f,.17f),U(.124f,-.031f,.146f),U(.116f,.038f,.145f),
                U(.112f,.105f,.145f),U(.107f,.15f,.139f),U(.099f,.182f,.129f),U(.083f,.208f,.111f),
                U(.055f,.225f,.079f),U(.023f,.233f,.039f),U(.0001f,.236f,.0001f)};
            Vector3 Hood(float u,float v)
            {
                float t=v*(rows.Length-1);
                int i=Mathf.Min((int)t,rows.Length-2);
                var r=Vector3.Lerp(rows[i],rows[i+1],t-i);
                float a=(u-.5f)*Mathf.Lerp(4.76f,Mathf.PI*2,Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.4f,7,t)));
                float ripple=.004f*Mathf.Cos(a*11+v*5)*(1-v);
                return U(Mathf.Sin(a)*(r.x+ripple),r.y+.006f*Mathf.Cos(a*4+v*2)*(1-v),
                    .055f-Mathf.Cos(a)*(r.z+ripple)-.088f*v*v);
            }
            Panel(neck,"Hood",wool,68,36,Hood);
            foreach(float edge in new[]{0f,1f})
            {
                float sign=1-2*edge;
                Panel(neck,"Hood facing",hem,4,28,(u,v)=>Hood(edge+sign*.038f*u,v*.758f)+U(-.002f*sign,0,.003f));
                Panel(neck,"Hood piping",braid,1,28,(u,v)=>Hood(edge+sign*(.013f+.004f*u),v*.744f)+U(-.003f*sign,0,.004f));
            }
            var pin=Group("Cadia star",U(-.091f,.316f,.265f),chest);
            pin.localEulerAngles=U(6,-12,0);
            Band(pin,black,Vector3.zero,.012f,.043f,.043f).localEulerAngles=U(90,0,0);
            Link(pin,gold,U(0,0,.007f),.04f,.004f);
            Link(pin,bronze,U(0,0,.008f),.031f,.0016f);
            for(int i=0;i<8;i++)
            {
                float a=i*.785398f;
                Rod(pin,U(0,0,.012f),U(Mathf.Cos(a),Mathf.Sin(a),.3f)*(i%2==0?.029f:.02f),.0026f,gold);
            }
            Band(pin,Surface("","348B76",.78f,.3f),U(0,0,.014f),.012f,.011f,.011f).localEulerAngles=U(90,0,0);
        }
    }
}
