using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // Reuses the live characters without advancing simulation or opening a save.
        int portraitIndex=-1;
        float orbit,desiredOrbit,framing,desiredFraming;
        Light portraitKey;
        Transform sitter;
        public void ShowPortrait(int index)
        {
            if((!intro && sheet!=Sheet.Hunter) || menu) return;
            portraitIndex=index;
            ShowSmith(true,index==1);
            if(index<0)
            {
                if(portraitKey) portraitKey.enabled=false;
                view.fieldOfView=67;
                AimTitle();
                return;
            }
            sitter=index==0?transform.Find("Avcı/Eren"):marker.transform;
            orbit=desiredOrbit=index==0?-11:16;
            framing=desiredFraming=.147f;
            if(!portraitKey)
            {
                var lamp=new GameObject("Portrait bounce");
                lamp.transform.SetParent(transform,false);
                portraitKey=lamp.AddComponent<Light>();
                portraitKey.type=LightType.Point;
                portraitKey.range=2.65f;
                portraitKey.intensity=1.38f;
                portraitKey.color=new Color(.85f,.913f,1);
            }
            portraitKey.enabled=true;
            FramePortrait();
        }
        void FramePortrait()
        {
            var aim=sitter.TransformPoint(new Vector3(0,Mathf.Lerp(1.535f,.943f,framing),.025f));
            var dir=sitter.rotation*Quaternion.Euler(0,orbit,0);
            float range=Mathf.Lerp(.88f,2.06f,framing);
            var pos=aim+dir*Vector3.forward*range+Vector3.up*Mathf.Lerp(.084f,.27f,framing);
            view.fieldOfView=Mathf.Lerp(35,54,framing);
            var rot=Quaternion.LookRotation(aim-pos);
            float halfHeight=Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f)*range;
            view.transform.SetPositionAndRotation(pos-rot*Vector3.right*(halfHeight*.57f),rot);
            portraitKey.transform.position=sitter.TransformPoint(new Vector3(-.63f,1.96f,.89f));
        }
        void PortraitInput()
        {
            if(!Testing)
            {
                if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.K)){ShowPortrait(-1);return;}
                if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.RightArrow))ShowPortrait(1-portraitIndex);
                if(Input.GetKeyDown(KeyCode.Space))desiredFraming=desiredFraming<.5f?1:0;
                if(Input.GetMouseButton(0) && Input.mousePosition.x>Screen.width*.35f)
                    desiredOrbit+=Input.GetAxisRaw("Mouse X")*3;
                desiredOrbit=Mathf.Clamp(desiredOrbit,-42,42);
                desiredFraming=Mathf.Clamp01(desiredFraming-Input.mouseScrollDelta.y*.14f);
            }
            float k=1-Mathf.Exp(-10*Time.unscaledDeltaTime);
            orbit=Mathf.Lerp(orbit,desiredOrbit,k);
            framing=Mathf.Lerp(framing,desiredFraming,k);
            FramePortrait();
        }
        void PortraitPage(float width,float height)
        {
            GUI.DrawTexture(new Rect(0,0,width*.81f,height),curtain);
            float x=width*.065f,y=height*.5f-162;
            bool tracker=portraitIndex==0;
            Label(x,y-38,370,tracker?"C A D I A     /     01   /   02":"C A D I A     /     02   /   02",gold,16);
            Panel(x,y+1,292,1,rule);Gem(x+296,y+1,6,gold);
            Label(x-3,y+14,450,tracker?"Eren":"Usta",linen,67,Face.Menu);
            Label(x,y+110,416,tracker?"Orman avcısı":"Kasaba demircisi",gold,25,Face.Prose);
            Label(x,y+166,448,tracker?"Sabah sisinde iz sürer.":"Atölyenin ateşini gün doğmadan yakar.",linen,19,Face.Prose);
            Label(x,y+195,448,tracker?"Bugün yeni bir hançere ihtiyacı var.":"İlk siparişi bir avcı hançeri.",linen,19,Face.Prose);
            if(Btn(x,y+261,292,tracker?"Demirciyi gör":"Avcıyı gör",true))ShowPortrait(1-portraitIndex);
            if(Btn(x,y+310,292,"Ana menü"))ShowPortrait(-1);
            Label(x,height-64,640,"Sürükle   Çevir       Tekerlek   Yakınlaştır       Boşluk   Kadraj",muted,16);
        }
    }
}
