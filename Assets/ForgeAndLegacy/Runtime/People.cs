using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform buyerHead,buyerTorso,smithTorso;
        SkinnedMeshRenderer Hand(Transform holder,bool left,float grip)
        {
            var palm=Shape(holder,"Palm",Read("Hand"),skin,Vector3.zero);
            palm.localScale=new Vector3(left?-.91f:.91f,.91f,.91f);
            var renderer=palm.GetComponent<SkinnedMeshRenderer>();
            renderer.SetBlendShapeWeight(0,grip);
            return renderer;
        }
        public GameObject Smith(Transform t)
        {
            bool hunter=t.name=="Avcı";
            if(hunter)visitor=t;
            var root=Group(hunter?"Eren":"Demirci",Vector3.zero,t);
            var body=Group("Body",Vector3.up*.99f,root);
            var coat=Surface("P7",hunter?"8DAF80":"E7BD8B",.09f,0,3);
            var trouser=Surface("P7","777065",.1f,0,4);
            var straps=Surface("P4","855D40");
            if(hunter) buyerTorso=body;else smithTorso=body;
            var neck=Group("Head joint",Vector3.up*.48f,body);
            if(hunter)buyerHead=neck;
            var face=Shape(neck,"Head",Read(hunter?"ErenFace":"Head"),skin,Vector3.down*1.47f);
            if(hunter) expression=face.GetComponent<SkinnedMeshRenderer>();
            foreach(var id in new[]{"Hair","Brows","Eyes"})
            {
                var part=Shape(neck,id,Read(id),Surface(id,id=="Hair"?"805637":id=="Brows"?"523224":"FFFFFF"),Vector3.down*1.47f);
                if(hunter && id=="Brows")eyebrows=part;
            }
            Form(body,coat,Vector3.zero,new[]{
                R(-.27f,.214f,.164f),R(-.22f,.218f,.169f),R(-.02f,.188f,.148f),
                R(.045f,.163f,.13f),R(.086f,.189f,.143f),R(.119f,.176f,.134f),
                R(.247f,.206f,.153f),R(.31f,.219f,.162f),R(.386f,.241f,.14f),
                R(.416f,.222f,.124f),R(.458f,.116f,.106f),R(.478f,.08f,.084f)},48,1,.026f);
            Form(body,hide,Vector3.zero,new[]{R(.366f,.24f,.167f),R(.40f,.255f,.161f),R(.455f,.165f,.12f),R(.49f,.114f,.1f),R(.516f,.114f,.119f)},36,1,.025f);
            for(int n=-2;n<=2;n++)
                Band(body,gold,new Vector3(-n*.041f,.214f+n*.05f,.171f),.009f,.008f,.008f).localEulerAngles=new Vector3(90,0,0);
            Band(body,gold,new Vector3(0,.40f,.16f),.014f,.031f,.031f).localEulerAngles=new Vector3(90,0,0);
            for(int i=0;i<5;i++)Band(body,gold,new Vector3(0,.14f+i*.045f,.158f),.011f,.009f,.009f);
            Band(body,straps,Vector3.up*.033f,.082f,.19f,.154f);
            Band(body,gold,new Vector3(0,.034f,.156f),.065f,.056f,.012f,.2f);
            Band(body,black,new Vector3(0,.034f,.162f),.046f,.041f,.011f,.2f);
            Band(body,hide,new Vector3(.156f,-.052f,.111f),.162f,.064f,.043f,.55f);
            Band(body,gold,new Vector3(.156f,-.02f,.154f),.013f,.009f,.008f);
            var sling=Band(body,hide,new Vector3(0,.217f,.158f),.531f,.031f,.009f,.25f);
            sling.localEulerAngles=new Vector3(0,0,39);
            if(!hunter)Band(body,hide,new Vector3(0,-.14f,.165f),.34f,.168f,.02f,.25f);
            else
            {
                var quiver=Group("Quiver",new Vector3(.1f,.29f,-.154f),body);
                quiver.localEulerAngles=new Vector3(7,0,-28);
                Band(quiver,hide,Vector3.zero,.57f,.07f,.07f);
                Band(quiver,gold,Vector3.up*.265f,.02f,.073f,.073f);
                for(int k=0;k<6;k++)
                {
                    var arrow=Group("Arrow",new Vector3(.033f*Mathf.Cos(k),.43f+.026f*(k%3),.033f*Mathf.Sin(k)),quiver);
                    arrow.localEulerAngles=new Vector3(0,0,k*3-7);
                    Band(arrow,hide,Vector3.zero,.38f,.005f,.005f);
                    Band(arrow,coat,Vector3.up*.148f,.078f,.016f,.008f);
                }
            }
            foreach(int i in new[]{-1,1})
            {
                if(hunter)WalkingLeg(root,i,trouser,straps);
                else
                {
                    var leg=Group("Leg",new Vector3(i*.11f,0,i*.054f),root);
                    Form(leg,trouser,Vector3.zero,new[]{R(.29f,.066f,.07f),R(.43f,.081f,.09f),R(.48f,.075f,.079f),R(.502f,.079f,.098f),R(.55f,.074f,.088f),R(.72f,.103f,.115f),R(.94f,.101f,.134f)},28,1,.022f);
                    Form(leg,straps,Vector3.zero,new[]{R(.01f,.082f,.155f,0,.055f),R(.056f,.083f,.158f,0,.055f),R(.096f,.078f,.145f,0,.047f),R(.157f,.067f,.083f),R(.26f,.071f,.079f),R(.365f,.091f,.099f),R(.404f,.086f,.096f)},26,.75f);
                    Band(leg,hide,Vector3.up*.38f,.052f,.097f,.104f);
                    Band(leg,black,new Vector3(0,.024f,.055f),.04f,.086f,.165f,.66f);
                }
                var arm=Group("Arm",new Vector3(i*.207f,.4f,0),body);
                arm.localEulerAngles=new Vector3(-7,0,i*9);
                Form(arm,coat,Vector3.zero,new[]{R(-.41f,.06f,.06f),R(-.35f,.073f,.078f),R(-.315f,.081f,.084f),R(-.274f,.072f,.08f),R(-.241f,.08f,.083f),R(-.10f,.082f,.085f),R(0,.079f,.094f),R(.04f,.05f,.067f),R(.052f,0,0)},30,1,.044f);
                var forearm=Group("Elbow",U(0,-.313f,0),arm);
                Form(forearm,hide,Vector3.zero,new[]{R(-.285f,.044f,.043f),R(-.219f,.049f,.05f),R(-.126f,.059f,.064f),R(-.046f,.074f,.079f),R(.022f,.066f,.076f),R(.042f,.01f,.02f)});
                for(int k=0;k<3;k++)
                {
                    float r=.076f-k*.013f;
                    Band(forearm,black,Vector3.down*(.063f+k*.095f),.027f,r,r+.003f);
                    Band(forearm,bronze,Vector3.down*(.067f+k*.095f),.009f,r+.001f,r+.004f);
                }
                var hand=Group("Grip",U(0,-.274f,0),forearm);
                hand.localRotation=Quaternion.Euler(90,0,0);
                var fingers=Hand(hand,i<0,24);
                arms[(hunter?0:2)+(i+1)/2]=new Limb{upper=arm,lower=forearm,palm=hand,grip=fingers};
            }
            if(hunter)Clothes(body,neck);
            return root.gameObject;
        }
    }
}
