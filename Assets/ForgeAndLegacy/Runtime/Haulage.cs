using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        public Transform Handcart {get;private set;}
        readonly Transform[] wheels=new Transform[2], loads=new Transform[4],cargoStones=new Transform[20];
        public void Roll(float metres)
        {
            foreach(var wheel in wheels)wheel.Rotate(Vector3.right,Mathf.Rad2Deg*metres/.41f,Space.Self);
        }
        public void ShowLoad(Lots cargo)
        {
            int count=cargo.items.Count;
            for(int i=0;i<4;i++)loads[i].gameObject.SetActive(count>5*i);
            for(int i=0;i<cargoStones.Length;i++)
            {
                var stone=cargoStones[i];
                stone.gameObject.SetActive(i<count);
                if(i>=count)continue;
                var mineral=cargo.items[i].ore;
                string tint=mineral switch {
                    Ware.Copper=>"B27950",Ware.Gold=>"CC9B43",Ware.Silver=>"C0C1C1",
                    Ware.Diamond=>"78ADBB",_=>"6B7481"};
                stone.GetComponentInChildren<Renderer>(true).sharedMaterial=Surface("Rock0",tint,.36f,.24f);
            }
        }
        void BuildCart(Transform land)
        {
            Handcart=Group("Yük arabası",U(-58.5f,17.04f,-2.05f),land);
            Handcart.localRotation=Quaternion.Euler(0,90,0);
            var y=new Yard(this,Handcart);
            y.At(0,0,0);
            y.Box(ironBand,0,.412f,0,1.61f,.11f,.12f);
            for(int i=-4;i<=4;i++)y.Box(board,0,.52f,i*.17f,1.18f,.098f,.166f);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<3;i++)
                {
                    y.Box(board,s*.56f,.64f+i*.176f,0,.069f,.153f,1.53f);
                    y.Box(joist,0,.64f+i*.176f,s*.731f,1.08f,.153f,.064f);
                }
                for(int k=-1;k<=1;k+=2)y.Box(ironBand,s*.601f,.79f,k*.663f,.032f,.63f,.08f);
                y.Beam(joist,U(s*.44f,.45f,-.69f),U(s*.4f,.91f,1.76f),.083f);
                var wheel=wheels[(s+1)/2]=Group("Teker",U(s*.711f,.412f,0),Handcart);
                Link(wheel,joist,Vector3.zero,.366f,.048f).localEulerAngles=U(0,90,0);
                Link(wheel,ironBand,Vector3.zero,.403f,.017f).localEulerAngles=U(0,90,0);
                for(int j=0;j<5;j++)
                {
                    float angle=j*Mathf.PI/5;
                    var tip=U(0,Mathf.Sin(angle),Mathf.Cos(angle))*.36f;
                    Rod(wheel,-tip,tip,.026f,board);
                }
                Rod(wheel,U(-.115f,0,0),U(.115f,0,0),.092f,ironBand);
                Batch(wheel);
            }
            y.Build("El arabası");
            for(int i=0;i<loads.Length;i++)
            {
                var basePos=U((i%2-.5f)*.49f,.825f,(i/2-.5f)*.63f);
                loads[i]=Prop("Crate",Handcart,basePos,.69f,Vector3.zero,3);
                for(int j=0;j<5;j++)
                {
                    int index=i*5+j;
                    var centre=basePos+U(j==4?0:(j%2-.5f)*.24f,j==4?.414f:.267f,j==4?0:(j/2-.5f)*.286f);
                    cargoStones[index]=Prop("Rock",Handcart,centre,.30f+.033f*(index%3),U(7*index,53*index,21*index));
                }
            }
            ShowLoad(new Lots());
            var box=Handcart.gameObject.AddComponent<BoxCollider>();
            box.center=U(0,.62f,0);box.size=U(1.43f,.88f,1.54f);
        }
    }

    public sealed partial class Workshop
    {
        public bool Hitched {get;private set;}
        public Vector3 Wagon=>room.Handcart.position;
        bool AtDepot=>!Outside && Vector3.Distance(Wagon,Cadia.Start)<5.5f;
        bool CartNear=>AtDepot || Outside && Underground<0 && Vector3.Distance(Wagon,Position)<3.6f;
        Lots LocalChest=>Mine.Chest(Underground>=0 ? (Position.z<=3.25f?Underground:-1) : Entrance());
        // A parked wagon can occupy the exact fast-travel/exit point.
        Vector3 ClearLanding(Vector3 point)
        {
            if(Vector3.Distance(point,Wagon)>1.64f)return point;
            for(int i=0;i<12;i++)
            {
                var possible=point+Quaternion.Euler(0,i*30,0)*Vector3.back*2.06f;
                if(Vector3.Distance(possible,Wagon)<1.6f || !Cadia.Inside(possible.x,possible.z))continue;
                possible.y=Cadia.Deck(possible.x,possible.z)?10.18f:Altitude(possible.x-Cadia.Origin,possible.z)+.08f;
                if(Mathf.Abs(possible.y-point.y)>.86f || possible.y<Cadia.Water)continue;
                if(!Physics.CheckCapsule(possible+Vector3.up*.4f,possible+Vector3.up*1.5f,.33f))return possible;
            }
            return point;
        }
        public bool Hitch()
        {
            if(!Outside || Underground>=0 || !CartNear)return false;
            Hitched=!Hitched;
            Tell(Hitched?"Araba bağlı   •   J ile bırak":"Yük arabası park edildi");
            return true;
        }
        // The axle follows the player's path with a short drawbar. Sample the
        // actual collision deck, not the height map under bridges.
        bool Tow()
        {
            var axle=room.Handcart;
            var delta=Position-axle.position;
            delta.y=0;
            float dist=delta.magnitude;
            if(dist<=1.82f)return true;
            var dir=delta/dist;
            float travel=Mathf.Min(dist-1.82f,.26f);
            var p=axle.position+dir*travel;
            var collider=axle.GetComponent<BoxCollider>();
            collider.enabled=false;
            try
            {
                if(!Physics.Raycast(p+Vector3.up*1.05f,Vector3.down,out var road,2.2f) ||
                   road.point.y<Cadia.Water-.18f || road.normal.y<.78f ||
                   Mathf.Abs(road.point.y-axle.position.y)>.35f)return false;
                var rot=Quaternion.LookRotation(Vector3.ProjectOnPlane(dir,road.normal),road.normal);
                if(Physics.CheckBox(road.point+road.normal*.72f,new Vector3(.74f,.445f,.76f),rot))return false;
                axle.SetPositionAndRotation(road.point+road.normal*.018f,rot);
                room.Roll(travel);
                return true;
            }
            finally {collider.enabled=true;}
        }

        public enum Bin { Pack, Chest, Wagon, Depot }
        Lots Bins(Bin bin)=>bin switch {
            Bin.Pack=>Ores.Bag.Cargo, Bin.Chest=>LocalChest,
            Bin.Wagon=>CartNear?Mine.cart:null, Bin.Depot=>!Outside?Book.oreStock:null, _=>null
        };
        public bool Transfer(Bin from,Bin to,int index)
        {
            var src=Bins(from);var dst=Bins(to);
            if(src==null || dst==null || src==dst || index<0 || index>=src.items.Count)return false;
            var lot=src.items[index];
            if(to==Bin.Depot && !Book.Room(lot.ore) ||
               to==Bin.Wagon && dst.items.Count>=Mining.CartSlots ||
               to==Bin.Chest && dst.items.Count>=Mining.ChestSlots ||
               to==Bin.Pack && Ores.Bag.Weight+OreBag.PieceGrams>Ores.Bag.Capacity)return false;
            if(from==Bin.Depot)Book.stock[(int)lot.ore]--;
            if(to==Bin.Depot)Book.stock[(int)lot.ore]++;
            src.items.RemoveAt(index);dst.items.Add(lot);
            room.ShowLoad(Mine.cart);
            return true;
        }
    }
}
