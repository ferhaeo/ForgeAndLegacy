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
            public float start,pace,length,stride;
            public Quaternion facing;
            public Bounds route;
            public int interval=1;
            public int role;
        }
        readonly List<Citizen> townfolk=new();
        // Each sculpt appears twice with different skin and grooming.
        static readonly string[] TownSkins={"Skin","Tanner","Carver","Elder","Freckles"};
        static readonly (int face,int skin,bool beard,string tint,string hair)[] TownLooks={
            (0,0,true, "FBE5CF","493125"), (4,4,false,"FFF1DB","853F20"),
            (2,2,true, "FFEDDA","302021"), (3,3,true, "FFE7D7","BAAD9E"),
            (7,0,false,"DDB69A","271E16"), (1,4,true, "E7C7A6","674F3D"),
            (6,2,false,"E7C6B3","201B18"), (8,4,true, "FFE8CD","7D4D2D"),
            (9,3,false,"FFECDF","BBB1A9"), (5,0,true, "DAB9A4","372318"),
            (10,0,false,"FCE1D2","4B2F1B"),
            (2,4,false,"F2D6BE","A46638"), (6,0,true, "E7C8AE","5D3E32"),
            (9,1,true, "D8AE8F","3F342E"), (0,3,false,"ECD7C3","8A8179"),
            (4,0,true, "FADBBD","543217"), (3,2,false,"F7D5BC","564940"),
            (8,3,false,"FBDFBD","997E67"), (7,4,true, "E6BE99","8C5538"),
            (1,3,false,"F6E6D7","ADA097"), (10,2,true,"FFE7D2","282321"),
            (5,4,false,"FFEDDE","53392A")
        };

        void MarketDay(Transform land)
        {
            // Reuse the fitted clothes, hands and heads. No additional avatar or animator.
            string[] cloth={"902E24","B5926C","C48037","609592","73804F","ADB2B1","668AAF","B2755F","725668"};
            void Person(float x,float z,float angle,float dx=0,float dz=0,int dress=-1,bool merchant=false)
            {
                int i=townfolk.Count;
                bool gown=dress>=0;
                var anchor=Group(merchant?"Usta":gown?"Pazarcı":"Cadialı",U(x,17,z),land);
                var joints=Skeleton(anchor,true);
                var jacket=Surface(i%2==0?"Linen":"Wool",cloth[(7*i+3)%cloth.Length],.16f,0,5);
                if(gown)jacket=Surface("Linen",dress%2==0?"FFE7BC":"D6BF9B",.13f,0,4);
                var belt=Surface("P4","77533A",.28f);
                var pants=Surface("P7",i%2==0?"584F45":"765743",.19f,0,6);
                Tailor(anchor,joints,gown?"LinenBlouse":"FieldCoat",jacket);
                if(gown)
                {
                    var dye=dress switch {0=>"943D34",1=>"335963",2=>"5D6848",_=>"663653"};
                    Tailor(anchor,joints,"FullSkirt",Surface("Wool",dye,.14f,0,3));
                    jacket=Surface("P4",dress%2==1?"603B27":"6C3221",.2f);
                }
                else Tailor(anchor,joints,"Breeches",pants);
                var hips=joints[0];
                if(gown)
                {
                    Form(hips,jacket,Vector3.zero,new[]{
                        R(-.043f,.207f,.157f,0,.02f),R(.07f,.187f,.148f,0,.02f),
                        R(.18f,.185f,.158f,0,.017f),R(.224f,.194f,.168f,0,.014f)},32);
                    for(int row=0;row<4;row++)
                    {
                        float at=.079f+row*.032f;
                        for(int side=-1;side<=1;side+=2)
                            Rod(hips,U(-side*.031f,at,.17f+row*.004f),U(side*.031f,at+.031f,.175f+row*.004f),.004f,bronze);
                    }
                }
                else Form(hips,jacket,Vector3.zero,new[]{
                    R(-.211f,.244f,.178f,.004f,.017f),R(-.151f,.231f,.171f,.002f,.017f),
                    R(.043f,.205f,.159f,0,.016f),R(.071f,.192f,.147f,0,.018f)},24,.91f,.016f);
                Band(hips,belt,U(0,.043f,.018f),.086f,.214f,.171f);
                Band(hips,bronze,U(0,.043f,.196f),.061f,.046f,.014f);
                var head=joints[4];
                var offset=U(0,-1.542f,-.023f);
                var look=TownLooks[i%TownLooks.Length];
                if(merchant)
                {
                    look=i==26?(3,0,true,"E1BDA1","74543D"):(1,2,true,"FFF1E4","3D2723");
                    var apron=Surface("P4",i==26?"915F44":"815741",.24f);
                    var harness=Group("Önlük",Vector3.zero,joints[2]);
                    Panel(harness,"Deri",apron,18,9,(u,v)=>
                    {
                        float x=u*2-1;
                        return U(x*(.176f-.066f*v),-.227f+.321f*v,.209f-.047f*x*x-.012f*v+.004f*Mathf.Cos(13*x));
                    });
                    for(int side=-1;side<=1;side+=2)
                    {
                        Rod(harness,U(.093f*side,.078f,.18f),U(.123f*side,.213f,.035f),.015f,apron);
                        Band(harness,bronze,U(.09f*side,.073f,.177f),.012f,.012f,.011f);
                    }
                }
                var sculpt=look.face.ToString("D2",System.Globalization.CultureInfo.InvariantCulture);
                var skinMat=Surface(TownSkins[look.skin],look.tint,.18f);
                if(gown)skinMat=Surface("Matron",dress==1?"E4B99E":"FFE4CC",.19f);
                var brown=gown?(dress switch {0=>"A56341",1=>"6D4632",2=>"895631",_=>"3B2721"}):look.hair;
                Shape(head,"Yüz",Read(gown?"Matron"+(dress%2):"TownFace"+sculpt),skinMat,offset);
                string eyes=look.skin==2 ? "Eyes" : (i%5) switch {1=>"greenIris",2=>"bluegreenIris",_=>"Eyes"};
                Shape(head,"Göz",Read("Eyes"),Surface(eyes,eyes=="Eyes" ? "F6EDE7" : "BFA592",.32f),offset);
                Shape(head,"Kaş",Read("Brows"),Surface("Brows",brown,.1f),offset);
                // Reserve the loose hairstyles for uncovered heads.
                string cut=i switch {5=>"HairCrop",9=>"HairLayer",17=>"HairTie",21=>"HairCrop",_=>"Hair"};
                if(gown)cut=dress switch {2=>"HairBraid",1=>"HairBob",_=>"HairTie"};
                Shape(head,"Saç",Read(cut),Surface(cut,brown,.15f),offset+Vector3.up*.0015f);
                if(gown)
                {
                    var wool=Surface("Wool",dress switch{0=>"9D3026",1=>"365769",2=>"46553B",_=>"754335"},.11f,0,2.6f);
                    var shoulder=Group("Omuz şalı",Vector3.zero,joints[2]);
                    Vector3 Scarf(float u,float v)
                    {
                        float theta=(u-.5f)*Mathf.PI*2;
                        float d=Mathf.Cos(theta),side=Mathf.Sin(theta);
                        float fold=.005f*Mathf.Cos(v*23+Mathf.Sin(theta*5))+.003f*Mathf.Sin(13*theta);
                        float width=.318f-.224f*Mathf.Pow(v,3.4f);
                        float drop=.125f*Mathf.Pow(Mathf.Abs(d),2.3f);
                        float height=.079f+.164f*v-drop*(1-v)-.050f*v*Mathf.Max(d,0);
                        return U((width+fold)*side,height+fold,.016f+d*(.208f-.112f*v*v*v+fold));
                    }
                    Panel(shoulder,"Keten yaka",wool,54,22,Scarf);
                    Panel(shoulder,"Kenar",Surface("Linen","E5AB55",.18f),42,1,(u,v)=>
                    {
                        var p=Scarf(u,.061f+v*.037f);
                        return p+U(p.x,0,p.z).normalized*.004f;
                    });
                    Band(joints[3],wool,U(0,-.023f,0),.067f,.095f,.103f);
                    Panel(shoulder,"Biye",Surface("P4","EEAF60",.2f),42,2,(u,v)=>
                    {
                        var p=Scarf(u,.646f+v*.051f);
                        return p+U(p.x,0,p.z).normalized*.009f;
                    });
                    Band(shoulder,bronze,U(-.037f,.043f,.217f),.015f,.022f,.022f).localRotation=Quaternion.Euler(90,0,0);
                }
                else Band(joints[3],jacket,U(0,-.008f,-.003f),.050f,.092f,.083f);
                if(!gown && look.beard)Shape(head,"Sakal",Read("Whiskers"+sculpt),Surface("P4",brown,.15f),offset);
                if(!gown && i%4!=1 && i%3!=1)
                {
                    var cap=i%2==1?belt:jacket;
                    Form(head,cap,U(0,.157f,.030f),new[]{R(-.030f,.086f,.112f),R(.007f,.097f,.119f),
                        R(.049f,.080f,.101f),R(.079f,.058f,.072f,.012f),R(.092f,0,0,.026f)},24,.98f,.019f);
                    Band(head,belt,U(0,.144f,.03f),.034f,.097f,.119f);
                    if(i%4==0)Band(head,cap,U(0,.134f,.033f),.013f,.148f,.173f);
                }
                if(!gown && !merchant && i%3==1)HoodAndMantle(Group("Yaka",U(0,-.281f,0),joints[2]),head,jacket,belt,bronze);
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
                if(gown)anchor.localScale=U(.858f+.022f*dress,.975f+.009f*dress,.964f);
                var person=new Citizen{root=anchor,joints=joints,a=anchor.localPosition,b=anchor.localPosition+U(dx,0,dz),
                    start=PickRange(0,90),pace=PickRange(.82f,1.18f),role=i};
                person.length=(person.b-person.a).magnitude;
                if(person.length>0)person.facing=Quaternion.LookRotation(person.b-person.a);
                person.stride=1.475f*anchor.localScale.z;
                person.route=new Bounds(person.a,Vector3.zero);
                person.route.Encapsulate(person.b);
                if(i==0)marketArea=person.route;
                else marketArea.Encapsulate(person.route);
                townfolk.Add(person);
                DressMember(person);
                foreach(var mesh in anchor.GetComponentsInChildren<SkinnedMeshRenderer>())mesh.updateWhenOffscreen=false;
            }
            // Open paths avoid stall counters, the fountain and the workshop threshold.
            Person(-55.6f,.59f,90,48);
            Person(-54,-.96f,90,32);
            Person(-50.3f,2.31f,0);
            Person(-47.5f,-2.18f,180);
            Person(-40.4f,2.36f,0);
            Person(-28.19f,-2.287f,194);
            Person(-32.004f,-2.19f,112);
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
            Person(-48.386f,-4.916f,4,dress:0);
            Person(-38.47f,4.96f,176,dress:1);
            Person(-53.8f,1.45f,90,21.05f,dress:2);
            Person(-30.95f,-2.064f,163,dress:3);
            Person(-28.341f,-4.976f,-6,merchant:true);
            Person(-49.46f,4.918f,191,merchant:true);
        }
        Bounds marketArea;
        bool sleeping;
        Vector3 lastEye;
        bool FarFromMarket(Vector3 eye,float range,out Vector3 local)
        {
            local=townfolk[0].root.parent.InverseTransformPoint(eye);
            return marketArea.SqrDistance(local)>range*range;
        }

        // Reconstruct position from absolute time so waking, teleporting and skipping
        // animation frames never accumulate path drift. Used by the compass too.
        static Vector3 WalkAt(Citizen p,float tick,out float at,out float span,out bool back)
        {
            float len=p.length;
            span=Mathf.Repeat(tick,2*(len+2));
            back=span>=len+2;
            at=Mathf.Min(back?span-len-2:span,len);
            return Vector3.Lerp(p.a,p.b,back?1-at/len:at/len);
        }

        void Shoppers(Vector3 eye)
        {
            if(townfolk.Count==0 || talkingTo!=null)return;
            if(Daylight<=.13f || FarFromMarket(eye,100,out var here))
            {
                if(!sleeping)
                    foreach(var p in townfolk)p.root.gameObject.SetActive(false);
                sleeping=true;
                return;
            }
            float now=Time.time;
            int frame=Time.frameCount;
            bool jump=sleeping || (eye-lastEye).sqrMagnitude>9;
            lastEye=eye;
            sleeping=false;
            foreach(var p in townfolk)
            {
                if(!jump && (frame+p.role)%p.interval!=0)continue;
                var t=p.root;
                if(p.route.SqrDistance(here)>=10000)
                {
                    if(t.gameObject.activeSelf)t.gameObject.SetActive(false);
                    p.interval=12;
                    continue;
                }
                float tick=p.start+now*p.pace;
                float at=0,span=0;
                bool back=false;
                var position=p.length>0?WalkAt(p,tick,out at,out span,out back):p.a;
                float sq=(here-position).sqrMagnitude;
                p.interval=sq>80*80?12:sq>32*32?4:1;
                bool show=sq<10000;
                if(show!=t.gameObject.activeSelf)t.gameObject.SetActive(show);
                if(!show)continue;
                float cycle=0,moving=0;
                if(p.length>0)
                {
                    t.localPosition=position;
                    float turn=Mathf.SmoothStep(0,180,Mathf.Clamp01((span%(p.length+2)-p.length)*.73f));
                    t.localRotation=p.facing*Quaternion.Euler(0,back?180+turn:turn,0);
                    cycle=at/p.stride;
                    moving=Mathf.SmoothStep(0,1,Mathf.Min(at,p.length-at)*2.9f);
                }
                StreetMotion(p,tick,cycle,moving);
            }
        }
    }
}
