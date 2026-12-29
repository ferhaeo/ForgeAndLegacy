using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        public GameObject Valley, Billet, Hammer, Pick, Held;
        public readonly GameObject[] Veins = new GameObject[Cadia.Mines.Length];

        Transform Group(string label,Vector3 pos,Transform root=null)
        {
            var t=new GameObject(label).transform;
            t.SetParent(root ? root : parent,false);
            t.localPosition=pos;
            return t;
        }
        Font signFont;
        void Ink(TextMesh label)
        {
            if(!signFont)signFont=Resources.Load<Font>("Cadia/MedievalSharp");
            label.font=signFont;
            var ink=Custom("Lettering");
            ink.mainTexture=label.font.material.mainTexture;
            label.GetComponent<MeshRenderer>().sharedMaterial=ink;
        }
        void Sign(Transform root,string title,float x,float y,float z,float turn=0)
        {
            var t=Group(title,new Vector3(x,y,z),root);
            t.localRotation=Quaternion.Euler(0,turn,0);
            Part("Oak",0,0,0,2.15f,.46f,.12f,dark,false,t);
            Part("Edge",0,.225f,0,2.17f,.038f,.14f,brass,false,t);
            var label=Group("Lettering",new Vector3(0,0,-.074f),t).gameObject.AddComponent<TextMesh>();
            label.text=title;
            label.fontSize=64;
            label.characterSize=.045f;
            label.anchor=TextAnchor.MiddleCenter;
            label.color=new Color(1,.86f,.59f);
            Ink(label);
        }
        public void BuildJourney(Camera camera)
        {
            Furnish();
            var hunter=Group("Avcı",new Vector3(2.32f,0,-1.42f));
            hunter.localRotation=Quaternion.Euler(0,-70,0);
            Smith(hunter);
            MakeBlank();
            FirstPerson(camera);
            Valley=Group("Cadia",Cadia.Point(0,0,0)).gameObject;
            var land=Valley.transform;
            Ground(land);
            Populate(land);
            BuildGalleries();
            BuildCart(land);
            for(int i=0;i<Sites.Length;i++)
            {
                var seam=i<Gallery.First?Group("Damar",Sites[i],land):
                    Group("Damar",Gallery.Site((i-Gallery.First)/Gallery.Slots,(i-Gallery.First)%Gallery.Slots),
                        galleries[(i-Gallery.First)/Gallery.Slots]);
                Veins[i]=seam.gameObject;
                var solid=seam.gameObject.AddComponent<BoxCollider>();
                solid.center=new Vector3(0,.51f,0);
                solid.size=new Vector3(1.36f,1.06f,1.09f);
                var geode=Prop("Rock",seam,new Vector3(0,.41f,0),1.73f,new Vector3(8,i*83,12));
                geode.localScale=new Vector3(1.78f,2.28f,1.6f);
                var ore=Surface("P8",Cadia.Mines[i].mineral switch {
                    Ware.Copper=>"EA8043", Ware.Gold=>"FFC13D", Ware.Silver=>"FFFFFF",
                    Ware.Diamond=>"55EDFF", _=>"94A6B6" },.48f,.36f);
                ore.EnableKeyword("_EMISSION");
                ore.SetColor("_EmissionColor",ore.color.linear*(Cadia.Mines[i].mineral==Ware.Diamond?.21f:.085f));
                for(int n=-3;n<=3;n++)
                {
                    float x=n*.173f;
                    var crystal=Form(seam,ore,new Vector3(x,.61f-.026f*n*n,-.25f+.092f*Mathf.Sin(n*8)),new[]{
                        R(0,.13f,.11f),R(.4f,.091f,.095f),R(.49f,.015f,.019f)},6);
                    crystal.localScale=U(.8f,.63f+.41f*Mathf.Sin(n*31+i*5),.87f);
                    crystal.localEulerAngles=new Vector3(-24+9*n,i*40,-13*n);
                    var fragment=Prop("Rock",seam,new Vector3(n*.18f,.12f,-.46f),.33f,new Vector3(0,n*71,i*14));
                    fragment.GetComponentInChildren<Renderer>().sharedMaterial=ore;
                }
                Batch(seam);
            }
            Valley.SetActive(false);
        }
        GameObject Tool(Transform camera,bool pick)
        {
            var t=Group(pick?"Kazma":"Çekiç",new Vector3(.32f,-.24f,.59f),camera);
            Band(t.transform,Surface("P14","C9905D"),Vector3.zero,.58f,.021f,.026f);
            for(int k=-5;k<=3;k++)Band(t.transform,hide,new Vector3(0,.024f*k-.103f,0),.023f,.023f,.029f);
            Band(t.transform,black,Vector3.up*.222f,.106f,.057f,.048f,.4f);
            foreach(int i in new[]{-1,1})
            {
                var tooth=Form(t.transform,edge,Vector3.up*.235f,new[]{
                    R(0,.037f,.039f),R(.076f,.032f,.032f),R(.17f,.026f,.023f,i*.02f),R(.25f,.018f,.014f,i*.06f),
                    R(.302f,.004f,i<0?.003f:.036f,i*.096f),R(.306f,0,0,i*.098f)},20,.54f);
                tooth.localEulerAngles=new Vector3(0,0,-90*i);
            }
            return t.gameObject;
        }
    }
}
