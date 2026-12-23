using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        sealed class Citizen
        {
            public Transform root;
            public Transform[] joints;
            public Vector3 a,b;
            public float start,pace;
            public int role;
        }
        readonly List<Citizen> townfolk=new();
        void MarketDay(Transform land)
        {
            // Reuse the fitted clothes, hands and heads. No additional avatar or animator.
            string[] cloth={"902E24","B5926C","C48037","609592","73804F","ADB2B1","668AAF","B2755F","725668"};
            string[] hair={"31271D","583927","836343","B0A596","633423"};
            string[] skinColors={"E8BFAB","CF9C77","F3DCC4","C39379"};
            void Person(float x,float z,float angle,float dx=0,float dz=0)
            {
                int i=townfolk.Count;
                var anchor=Group("Cadialı",U(x,17,z),land);
                var joints=Skeleton(anchor,true);
                var jacket=Surface("P7",cloth[(7*i+3)%cloth.Length],.16f,0,7);
                var belt=Surface("P4","77533A",.28f);
                var pants=Surface("P7",i%2==0?"584F45":"765743",.19f,0,6);
                Tailor(anchor,joints,"FieldCoat",jacket);
                Tailor(anchor,joints,"Breeches",pants);
                var hips=joints[0];
                Form(hips,jacket,Vector3.zero,new[]{
                    R(-.211f,.244f,.178f,.004f,.017f),R(-.151f,.231f,.171f,.002f,.017f),
                    R(.043f,.205f,.159f,0,.016f),R(.071f,.192f,.147f,0,.018f)},24,.91f,.016f);
                Band(hips,belt,U(0,.043f,.018f),.086f,.214f,.171f);
                Band(hips,bronze,U(0,.043f,.196f),.061f,.046f,.014f);
                var head=joints[4];
                var offset=U(0,-1.542f,-.023f);
                var skinMat=Surface("Skin",skinColors[i%4],.18f);
                var brown=hair[i%hair.Length];
                Shape(head,"Yüz",Read(i%2==0?"ErenFace":"Head"),skinMat,offset);
                Shape(head,"Göz",Read("Eyes"),Surface("Eyes","FFFFFF",.49f),offset);
                Shape(head,"Kaş",Read("Brows"),Surface("Brows",brown,.1f),offset);
                Shape(head,"Saç",Read("Hair"),Surface("Hair",brown,.21f),offset+Vector3.down*.006f);
                if(i%3==0)Shape(head,"Sakal",Read("Master"),Surface("P4",brown,.15f),offset);
                if(i%4!=1)
                {
                    var cap=i%2==1?belt:jacket;
                    Form(head,cap,U(0,.222f,-.02f),new[]{R(-.032f,.128f,.144f),R(.007f,.142f,.164f),
                        R(.05f,.129f,.146f),R(.106f,.11f,.126f,.03f),R(.136f,0,0,.048f)},24,.98f,.019f);
                    Band(head,belt,U(0,.221f,-.02f),.037f,.143f,.166f);
                    if(i%4==0)Band(head,cap,U(0,.211f,-.02f),.017f,.234f,.26f);
                }
                if(i%3==1)HoodAndMantle(Group("Yaka",U(0,-.281f,0),joints[2]),head,jacket,belt,bronze);
                for(int n=0;n<2;n++)
                {
                    int k=5+8*n;
                    var hand=Hand(joints[k+3],n==0,25);
                    hand.sharedMaterial=skinMat;
                    joints[k+3].localRotation=Quaternion.Euler(90,0,0);
                    var leg=joints[k+5];var foot=joints[k+6];
                    Form(leg,belt,Vector3.zero,new[]{R(-.43f,.064f,.081f),R(-.27f,.078f,.094f),R(-.17f,.094f,.106f),R(-.15f,.092f,.105f)},14);
                    Form(foot,belt,Vector3.zero,new[]{R(-.082f,.076f,.153f,0,.063f),R(-.029f,.072f,.142f,0,.056f),
                        R(.014f,.066f,.08f),R(.08f,.058f,.06f)},16,.74f);
                }
                anchor.localRotation=Quaternion.Euler(0,angle,0);
                float tall=PickRange(.91f,1.052f);
                anchor.localScale=U(PickRange(.92f,1.18f),tall,tall);
                var person=new Citizen{root=anchor,joints=joints,a=anchor.localPosition,b=anchor.localPosition+U(dx,0,dz),
                    start=PickRange(0,90),pace=PickRange(.82f,1.18f),role=i};
                townfolk.Add(person);
                foreach(var mesh in anchor.GetComponentsInChildren<SkinnedMeshRenderer>())mesh.updateWhenOffscreen=false;
            }
            // Open paths avoid stall counters, the fountain and the workshop threshold.
            Person(-55.6f,.59f,90,48);
            Person(-54,-.96f,90,32);
            Person(-50.3f,2.31f,0);
            Person(-47.5f,-2.18f,180);
            Person(-40.4f,2.36f,0);
            Person(-30.2f,-2.36f,180);
            Person(-31.7f,-2.08f,155);
            Person(-21,1.8f,90,16);
            Person(-14.32f,7,270);
            Person(-14.2f,-7.51f,266);
            Person(14.14f,7.4f,96);
            Person(14.2f,-11.88f,62);
            Person(-8,14,13);Person(9,-14,155);
            Person(4.62f,-14,0,0,28);Person(-6.34f,-11,0,0,22);
            Person(-1.06f,-17,180,0,-61);Person(1.59f,12,0,0,39);
            Person(11.37f,-8,180);Person(10.84f,-9.4f,25);
            Person(8.6f,1.37f,90,57);Person(5.28f,-1.58f,90,46);
        }
        void Shoppers(Vector3 eye)
        {
            foreach(var person in townfolk)
            {
                var t=person.root;
                float tick=person.start+Time.time*person.pace;
                var route=person.b-person.a;
                float len=route.magnitude;
                float step=0;
                if(len>0)
                {
                    float span=Mathf.Repeat(tick,2*(len+2));
                    bool back=span>=len+2;
                    float at=Mathf.Min(back?span-len-2:span,len);
                    t.localPosition=Vector3.Lerp(person.a,person.b,back?1-at/len:at/len);
                    float turn=Mathf.SmoothStep(0,180,Mathf.Clamp01((span%(len+2)-len)*.73f));
                    t.localRotation=Quaternion.LookRotation(back?-route:route)*Quaternion.Euler(0,turn,0);
                    if(at<len)step=Mathf.PI*at/.504f;
                }
                float sq=(eye-t.position).sqrMagnitude;
                bool show=sq<100*100 && Daylight>.13f;
                if(show!=t.gameObject.activeSelf)t.gameObject.SetActive(show);
                if(!show)continue;
                var b=person.joints;
                // Same stride and two-link leg solve as the workshop visitor.
                float weight=Mathf.Sin(step),lean=Mathf.Sin(tick*1.71f);
                b[0].localPosition=U(.014f*Mathf.Cos(step),.99f-.027f*weight*weight,.004f*lean);
                b[2].localRotation=Quaternion.Euler(3+lean,weight*6,-2*weight);
                b[4].localRotation=Quaternion.Euler(4+lean*4,15*Mathf.Sin(tick*.82f),0);
                for(int j=0;j<2;j++)
                {
                    int k=5+8*j,s=j==0?-1:1;
                    float phase=step+j*Mathf.PI;
                    float stride=Mathf.Sin(phase);
                    float lift=step>0?Mathf.Pow(Mathf.Max(0,Mathf.Cos(phase)),2)*.093f:0;
                    float reach=stride*.198f;
                    float length=.847f-.027f*weight*weight-lift;
                    float knee=Mathf.Acos(Mathf.Clamp01(Mathf.Sqrt(reach*reach+length*length)/.854f));
                    float bend=-Mathf.Atan2(reach,length)-knee;
                    b[k+4].localRotation=Quaternion.Euler(Mathf.Rad2Deg*bend,0,0);
                    b[k+5].localRotation=Quaternion.Euler(Mathf.Rad2Deg*knee*2,0,0);
                    b[k+6].localRotation=Quaternion.Euler(-Mathf.Rad2Deg*(bend+knee*2)+lift*116,0,0);
                    b[k+1].localRotation=Quaternion.Euler(24*stride-4+lean*2,-s*8,10*s);
                    b[k+2].localRotation=Quaternion.Euler(-17-4*lean-(len==0&&j==1?21:0),0,-s*6);
                }
            }
        }
    }
}
