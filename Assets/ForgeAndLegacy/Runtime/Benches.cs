using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform water, wheelCrank;
        Light[] candles=new Light[4];
        int candleCount;
        void Furnish()
        {
            var fixtures=Group("Fixtures",Vector3.zero);
            var irons=Group("Smith's stock",Vector3.zero);
            var small=Group("Offcuts",Vector3.zero);
            foreach(int i in new[]{-1,1})
            {
                float x=i*3.98f;
                var bench=Group("Carpenter's trestle",U(x,0,.4f),fixtures);
                ColliderOnly(bench,"Bench",U(0,.95f,0),U(1.38f,.21f,4));
                for(int j=-2;j<=2;j++)
                {
                    var plank=Block(bench,"Dressed boards",j%2==0?timber:chestnut,U(j*.27f,.979f,0),U(4.05f,.152f,.268f),.009f,.53f);
                    plank.localEulerAngles=U(0,90,0);
                }
                for(int j=-1;j<=1;j++)
                    Block(bench,"Lower shelf",timber,U(j*.424f,.245f,0),U(3.89f,.091f,.423f),.01f,.66f).localEulerAngles=U(0,90,0);
                foreach(int a in new[]{-1,1})
                {
                    Block(bench,"Apron",chestnut,U(a*.61f,.828f,0),U(4,.18f,.102f)).localEulerAngles=U(0,90,0);
                    foreach(int b in new[]{-1,1})
                    {
                        var peg=U(.527f*a,.451f,b*1.789f);
                        Block(bench,"Mortised leg",timber,peg,U(.222f,.909f,.202f),.014f);
                        Block(bench,"Shoe",forgeIron,peg+Vector3.down*.374f,U(.237f,.109f,.221f));
                        Block(bench,"Buckle",forgeIron,U(.614f*a,.897f,b*1.794f),U(.146f,.326f,.122f));
                        Rod(bench,U(.684f*a,.869f,b*1.794f),U(.709f*a,.869f,b*1.794f),.025f,bronze);
                        Beam(bench,peg+U(0,-.11f,0),U(a*.531f,.85f,b*1.206f),.109f,.116f,chestnut);
                    }
                }
                Prop("Crate",bench,U(0,.517f,.542f),1.018f,U(0,89*i,0),3);
                Prop("Bucket",bench,U(.015f,.608f,-1.07f),.621f,U(0,35*i,0),2);
                Prop("Stool",fixtures,U(i*3.86f,.29f,-2.071f),.839f,U(0,12*i,0),2);
                for(int k=0;k<4;k++)
                {
                    int count=4-k;
                    if(i<0 && k>1)continue;
                    for(int j=0;j<count;j++)
                    {
                        var item=Group("Stock",U(x+(j-(count-1)*.5f)*.197f,1.061f+k*.093f,1.452f),irons);
                        item.localRotation=Quaternion.Euler(0,Vary(-4,4),0);
                        Form(item,i>0?forgeIron:bronze,Vector3.zero,new[]{R(0,.09f,.26f),R(.02f,.094f,.265f),
                            R(.081f,.081f,.247f),R(.091f,.077f,.24f),R(.092f,0,0)},20,.27f);
                    }
                }
                var wall=Group("Toolboard",U(i*4.625f,0,.03f),i<0?NearWalls.transform:fixtures);
                wall.localRotation=Quaternion.Euler(0,90*i,0);

                for(int row=0;row<2;row++)
                {
                    float y=1.975f+row*.75f;
                    Block(wall,"Shelf",chestnut,U(0,y,-.058f),U(3.07f,.097f,.38f));
                    foreach(int sign in new[]{-1,1})
                    {
                        Block(wall,"Cleat",timber,U(1.247f*sign,y-.205f,.066f),U(.084f,.34f,.11f));
                        Beam(wall,U(1.247f*sign,y-.31f,.064f),U(1.247f*sign,y-.048f,-.207f),.072f,.072f,timber);
                    }
                    if(i==-1)
                    {
                        for(int j=0;j<5;j++)
                        {
                            var bottle=Group("Oil and flux",U(-1.14f+.41f*j,y+.05f,-.083f),wall);
                            Vessel(bottle,Vary(.66f,1.17f),j+row);
                        }
                        Candle(wall,U(1.104f,y+.05f,-.115f),row==1?.218f:.147f);
                    }
                    else
                    {
                        if(row==1)
                        {
                            for(int j=0;j<4;j++)
                            {
                                var o=Group("Pitch",U(-1.15f+.361f*j,y+.05f,-.078f),wall);
                                Vessel(o,Vary(.66f,1.13f),j);
                            }
                            for(int k=0;k<4;k++)
                            {
                                var book=Block(wall,"Ledger",hide,U(.764f,y+.109f+.108f*k,-.052f),U(.721f,.091f,.364f),.021f,1);
                                book.localEulerAngles=U(0,Vary(-6,6),0);
                            }
                        }
                        else
                        {
                            for(int k=0;k<4;k++)
                            {
                                var hammer=Prop("Mallet",wall,U(-1.154f+k*.355f,y+.282f,-.057f),.441f,U(7,42,0));
                                Rod(wall,U(-1.154f+k*.355f,y+.386f,.1f),U(-1.154f+k*.355f,y+.386f,-.116f),.013f,bronze);
                            }
                            Candle(wall,U(.637f,y+.05f,-.109f),.206f);
                            Candle(wall,U(.792f,y+.05f,-.062f),.116f);
                            Vessel(Group("Varnish",U(1.127f,y+.05f,-.079f),wall),.89f,1);
                        }
                    }
                }
                var rack=Group("Tool rack",U(1.997f*i,0,3.411f),irons);
                Block(rack,"Hanging rail",timber,U(0,2.27f,0),U(1.063f,.124f,.149f));
                Block(rack,"Foot rail",chestnut,U(0,1.48f,.04f),U(1.053f,.095f,.104f));
                for(int k=0;k<4;k++)
                {
                    float a=(k-1.5f)*.244f;
                    Rod(rack,U(a,2.27f,-.051f),U(a,2.311f,-.237f),.014f,bronze);
                    if(k==1 || k==2)
                    {
                        Prop(k==1?"Axe":"Mallet",rack,U(a,1.931f,-.135f),k==1?.822f:.679f,U(0,k==1?86:23,k==1?4:-4));
                    }
                    else
                    {
                        Link(rack,forgeIron,U(a,2.25f,-.147f),.064f,.014f);
                        Rod(rack,U(a,2.21f,-.147f),U(a,1.456f,-.126f),.023f,forgeIron);
                        Rod(rack,U(a,1.453f,-.126f),U(a+.083f,1.39f,-.117f),.024f,forgeIron);
                    }
                }
            }
            Workstations(fixtures,irons);
            Scatter(small);
            MerchantsTray(fixtures,irons);
            Batch(fixtures);Batch(irons);Batch(small);
        }
        void Vessel(Transform t,float scale,int type)
        {
            t.localScale=Vector3.one*scale;
            var mat=type%3==0?Surface("P4","466461",.55f):type%3==1?Surface("P8","DBB390",.17f):Surface("P4","9A593F",.38f);
            Form(t,mat,Vector3.zero,new[]{
                R(0,.094f,.094f),R(.038f,.109f,.109f),R(.114f,.133f,.133f),R(.232f,.119f,.119f),
                R(.274f,.068f,.068f),R(.321f,.056f,.056f),R(.335f,.074f,.074f),R(.347f,.072f,.072f),R(.348f,0,0)});
            Band(t,bronze,U(0,.241f,0),.016f,.113f,.113f);
            Band(t,chestnut,U(0,.371f,0),.056f,.054f,.054f);
        }
        void Candle(Transform group,Vector3 p,float height)
        {
            Band(group,bronze,p+Vector3.up*.014f,.028f,.071f,.07f);
            Band(group,Surface("","DCC492"),p+Vector3.up*(height*.5f+.022f),height,.04f,.039f);
            var top=p+Vector3.up*(height+.042f);
            var wick=Part("Wax",top.x,top.y,top.z-.01f,.019f,.082f,.019f,"*FFAE4A",false,group,PrimitiveType.Sphere);
            wick.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            PlaneFX(top+Vector3.back*.045f,new Vector2(.127f,.208f),new Color(3.7f,1.36f,.17f),1,57,group);
            var l=Glow(group.TransformPoint(top+Vector3.back*.123f),new Color(1,.524f,.219f),1.62f,.61f);
            candles[candleCount++]=l;
        }
        void Workstations(Transform fixtures,Transform irons)
        {
            var trough=Group("Quench vat",U(-3.91f,1.056f,.21f),fixtures);
            var stave=Surface("P3","AE8060",.265f,0,2);
            Form(trough,stave,Vector3.zero,new[]{R(0,.353f,.353f),R(.382f,.416f,.416f),R(.425f,.413f,.413f),
                R(.429f,.362f,.362f),R(.388f,.363f,.363f),R(.13f,.311f,.311f)},40);
            for(int i=0;i<3;i++)
            {
                float r=.363f+i*.026f;
                BandRim(trough,i==2?bronze:forgeIron,U(0,.042f+i*.166f,0),.041f,r);
            }
            water=Band(parent,Custom("Quench"),U(-3.91f,1.431f,.21f),.018f,.361f,.361f);
            var wheel=Group("Foot lathe",U(3.94f,1.39f,.18f),irons);
            foreach(float s in new[]{-1,1})
            {
                Block(wheel,"Yoke",timber,U(0,-.146f,s*.224f),U(.157f,.367f,.114f),.012f);
                Block(wheel,"Bearing",forgeIron,U(0,0,s*.224f),U(.174f,.154f,.123f),.014f);
                Block(wheel,"Foot",chestnut,U(0,-.295f,s*.224f),U(.72f,.083f,.163f),.014f);
                foreach(int i in new[]{-1,1})
                    Beam(wheel,U(.272f*i,-.273f,s*.224f),U(.052f*i,-.031f,s*.224f),.067f,.069f,timber);
            }
            Rod(wheel,U(0,0,-.352f),U(0,0,.35f),.039f,bronze);
            wheelCrank=Group("Flywheel",U(3.94f,1.39f,.18f));
            grindstone=Band(wheelCrank,Surface("P8","B2AAA0",.15f),Vector3.zero,.205f,.33f,.33f);
            grindstone.localRotation=Quaternion.Euler(90,0,0);
            Rod(wheelCrank,U(0,0,-.337f),U(-.19f,.041f,-.337f),.028f,bronze);
            Rod(wheelCrank,U(-.19f,.041f,-.357f),U(-.19f,.041f,-.524f),.039f,timber);
            for(int i=0;i<10;i++)
            {
                float a=i*Mathf.PI*.2f;
                Rod(wheelCrank,U(0,0,.107f),U(.234f*Mathf.Sin(a),.234f*Mathf.Cos(a),.107f),.014f,forgeIron);
            }
            Prop("Mallet",irons,U(3.675f,1.09f,-.892f),.454f,U(90,7,-15));
            for(int i=0;i<4;i++)
                Prop("Knife",irons,U(3.525f+i*.163f,1.081f,.843f),.503f,U(90,0,i*3));
            Prop("Bucket",irons,U(-4.053f,1.414f,-1.129f),.713f,U(0,-8,0),2);
            for(int i=0;i<4;i++)
                Rod(irons,U(-3.92f+i*.063f,1.14f,-1.08f),U(-3.92f+i*.085f,1.664f+Vary(-.1f,.12f),-1.091f),.023f,black);
            for(int i=0;i<6;i++)
                Rod(irons,U(-4.095f+i*.099f,1.103f,1.923f),U(-4.05f+i*.087f,1.113f,2.356f),.044f,i%2==1?black:bronze);
        }
        void BandRim(Transform t,Material mat,Vector3 center,float height,float radius)
        {
            Form(t,mat,center,new[]{R(-height*.5f,radius-.014f,radius-.014f),R(-height*.49f,radius,radius),
                R(height*.47f,radius,radius),R(height*.5f,radius-.013f,radius-.013f)},40);
        }
        void Scatter(Transform set)
        {
            for(int k=0;k<135;k++)
            {
                float a=Vary(0,Mathf.PI*2),radius=Vary(.493f,.923f);
                Vector3 p=k<75?U(-.68f+Mathf.Cos(a)*radius,.007f,.22f+Mathf.Sin(a)*radius):
                    U(Vary(-1.5f,1.5f),.009f,Vary(1.38f,2.12f));
                float r=Vary(.012f,.071f);
                var chip=Shape(set,"Scale",Read("Clinker"),k%8==0?forgeIron:charcoal,p);
                chip.localScale=U(r,r*.261f,r*.68f);
                chip.localEulerAngles=U(0,Vary(0,180),0);
            }
            for(int i=0;i<9;i++)
            {
                float r=.119f, z=2.62f;
                var log=Band(set,Surface("P9","A78564",.18f),U(1.78f+i%3*.255f,.119f+i/3*.236f,z),1.04f,r,r);
                log.localEulerAngles=U(90,Vary(-4,4),0);
                Band(log,Surface("P2","C69B6E"),U(0,-.524f,0),.015f,r*.916f,r*.916f);
            }
        }
    }
}
