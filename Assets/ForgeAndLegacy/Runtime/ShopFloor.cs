using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        TextMesh innerSign,outerSign;
        bool? shownOpen;
        public Vector3 BoardPoint(bool outside)=>(outside?outerSign:innerSign).transform.position;
        TextMesh ShopBoard(Transform holder,Vector3 place,Quaternion turn)
        {
            var board=Group("Dükkân tabelası",place,holder);
            board.localRotation=turn;
            Block(board,"Meşe",Surface("Timber","462A1B",.16f),Vector3.zero,U(1.11f,.397f,.098f),.024f);
            var trim=Surface("","BF8846",.34f);
            foreach(int side in new[]{-1,1})
            {
                Block(board,"Pirinç",trim,U(0,.163f*side,.05f),U(1.03f,.014f,.008f),.002f);
                Block(board,"Askı",ironBand,U(.401f*side,.24f,0),U(.043f,.173f,.03f),.006f);
                var nail=Block(board,"Perçin",trim,U(.489f*side,0,.053f),U(.044f,.044f,.013f),.004f);
                nail.localRotation=Quaternion.Euler(0,0,45);
            }
            Batch(board);
            var text=Group("Vakit",U(0,0,.057f),board);
            text.localRotation=Quaternion.Euler(0,180,0);
            var label=text.gameObject.AddComponent<TextMesh>();
            label.fontSize=64;label.characterSize=.034f;
            label.anchor=TextAnchor.MiddleCenter;
            Ink(label);
            return label;
        }
        public void ShopFittings()
        {
            var wood=Surface("Timber","795234",.16f);
            var frame=Group("Dükkân kapısı",U(0,0,-3.62f),NearWalls.transform);
            Block(frame,"Tabela desteği",wood,U(1.615f,1.886f,0),U(1.28f,.092f,.174f));
            Block(frame,"Sergi",wood,U(-1.62f,1.04f,.137f),U(1.484f,.076f,.472f));
            for(int i=-2;i<=2;i++)
                Prop("Mace",frame,U(-1.62f+i*.232f,1.078f,.27f),.78f,U(-14,3*i,0));
            Batch(frame);
            innerSign=ShopBoard(NearWalls.transform,U(1.615f,1.56f,-3.55f),Quaternion.identity);
            PaintBoard(false);
        }
        void PaintBoard(bool open)
        {
            if(shownOpen==open)return;
            shownOpen=open;
            innerSign.text=outerSign.text=open?"AÇIK":"KAPALI";
            innerSign.color=outerSign.color=open?new Color(.65f,1,.66f):new Color(1,.8f,.49f);
        }
        public bool AimedAtBoard(Camera cam,bool outside)
        {
            var board=(outside?outerSign:innerSign).transform;
            var ray=cam.transform.forward;
            var delta=board.position-cam.transform.position;
            float dot=Vector3.Dot(ray,board.forward);
            if(dot<.24f || delta.sqrMagnitude>6.76f)return false;
            float distance=Vector3.Dot(delta,board.forward)/dot;
            if(distance<=0 || distance>2.64f)return false;
            var local=board.InverseTransformVector(ray*distance-delta);
            return Mathf.Abs(local.x)<.6f && Mathf.Abs(local.y)<.29f;
        }

        // Borrow existing residents only while the valley is hidden. Return their original poses on exit.
        sealed class Shopper
        {
            public Citizen person;
            public Transform home;
            public Vector3 position;
            public Quaternion facing;
            public bool visible;
            public int key;
            public Transform badge;
        }
        readonly Shopper[] floor=new Shopper[ShopVisits.Capacity];
        static readonly Vector3[] aisles={new(1.8f,0,.49f),new(-2.49f,0,-.68f),new(-1.52f,0,-2.47f)};
        static readonly Vector3[] inspecting={Vector3.right,Vector3.left,Vector3.back};
        static readonly Vector3 threshold=new(0,0,-3.32f);
        void ReturnPerson(int i)
        {
            var loan=floor[i];
            if(loan==null)return;
            var body=loan.person.root;
            body.SetParent(loan.home,false);
            body.localPosition=loan.position;
            body.localRotation=loan.facing;
            if(loan.badge)loan.badge.gameObject.SetActive(true);
            body.gameObject.SetActive(loan.visible);
            floor[i]=null;
        }
        void Admit(int slot,ShopGuest guest)
        {
            int id=ShopVisits.Actor(guest);
            var body=townfolk[id].root;
            var loan=new Shopper{person=townfolk[id],home=body.parent,position=body.localPosition,
                facing=body.localRotation,visible=body.gameObject.activeSelf,key=guest.Stranger?~guest.appearance:id};
            if(guest.Stranger)
            {
                loan.badge=loan.person.joints[0].Find("Kemer arması");
                if(loan.badge)loan.badge.gameObject.SetActive(false);
            }
            floor[slot]=loan;
            body.SetParent(parent,false);
            body.rotation=Quaternion.LookRotation(aisles[slot]-threshold);
            body.gameObject.SetActive(true);
        }
        public Vector3 GuestPosition(int slot)=>floor[slot].person.root.position;
        public void FrameGuest(Camera cam,int slot)=>FramePerson(cam,floor[slot].person.root);
        public int LookAtGuest(Camera cam,ShopVisits shop,long now)
        {
            float best=.932f;
            int hit=-1;
            for(int i=0;i<floor.Length;i++)
            {
                if(floor[i]==null || shop.guests[i].Phase(now) is not (VisitStage.Browsing or VisitStage.Waiting or VisitStage.Calling))continue;
                var delta=GuestPosition(i)-cam.transform.position;
                float h=Mathf.Clamp(-delta.y+cam.transform.forward.y*delta.magnitude,.78f,1.68f);
                delta.y+=h;
                float score=Vector3.Dot(delta.normalized,cam.transform.forward);
                if(delta.sqrMagnitude>6.25f || score<=best || Physics.Raycast(cam.transform.position,delta,delta.magnitude-.16f))continue;
                best=score;
                hit=i;
            }
            return hit;
        }
        public void DisplayShop(ShopVisits shop,double minute,bool outside,Vector3 eye)
        {
            PaintBoard(shop.open);
            for(int i=0;i<floor.Length;i++)
            {
                if(floor[i]==null)continue;
                var g=shop.guests[i];
                if(outside || !g.Present || floor[i].key!=(g.Stranger?~g.appearance:g.local))ReturnPerson(i);
            }
            if(outside || !shop.open)return;
            for(int i=0;i<floor.Length;i++)
            {
                var g=shop.guests[i];
                if(!g.Present)continue;
                if(floor[i]==null)Admit(i,g);
                var person=floor[i].person;
                var body=person.root;
                if(talkingTo==body)continue;
                bool leaving=minute>=g.depart;
                float t=leaving?1-(float)(minute-g.depart)/3:(float)(minute-g.arrived)/3;
                Vector3 path=aisles[i]-threshold;
                body.position=Vector3.Lerp(threshold,aisles[i],t);
                var direction=leaving?-path:t<1?path:inspecting[i];
                Vector3 toward=eye-body.position;toward.y=0;
                if(!leaving && t>=1 && (minute>=g.call || toward.sqrMagnitude<1.82f))direction=toward;
                if(direction.sqrMagnitude>.001f)
                    body.rotation=Quaternion.RotateTowards(body.rotation,Quaternion.LookRotation(direction),Time.deltaTime*225);
                float distance=path.magnitude*Mathf.Clamp01(t);
                float cycle=(leaving?-distance:distance)/person.stride;
                StreetMotion(person,Time.time+person.start,cycle,t<1?Mathf.Clamp01(4*(1-t)):0);
            }
        }
    }
}
