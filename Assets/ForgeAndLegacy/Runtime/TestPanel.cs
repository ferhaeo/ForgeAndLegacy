using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // Define CADIA_NO_ADMIN in a shipping build to remove all entry points.
        bool admin, flying, endless, stats=true;
        float clockRate=1, flightRate=16, frameSeconds;
        public float ClockRate=>clockRate;
        string adminNote="";
        int adminTab;
        Ware adminItem=Ware.Iron;
        struct Mark
        {
            public Vector3 point;
            public float heading, tilt;
            public Mark(Vector3 p,float h,float t){point=p;heading=h;tilt=t;}
        }
        Mark? bookmark, previous;
        Mark takeoff;
        Mark CurrentMark=>new Mark(Position,yaw,pitch);
        string returnState;
        int oldHeading;
        float oldAutoTime;
        void ExitTools()
        {
            if(!admin || string.IsNullOrEmpty(returnState))return;
            var snapshot=JsonUtility.FromJson<Snapshot>(returnState);
            ShowSheet(Sheet.None);
            admin=false;
            clockRate=1;
            endless=false;
            previous=bookmark=null;
            RestoreSnapshot(snapshot);
            headingIndex=oldHeading;
            autoTime=oldAutoTime;
            nextSummary=0;
            returnState=null;
            Tell("Test bitti. Normal oyununa döndün.");
        }
        void EnableTools()
        {
            if(admin)return;
            if(Underground>=0 && Gallery.Index(Position)<0)
            {
                ShowSheet(Sheet.None);
                Tell("Testi başlatmak için galeri zeminine in.");
                return;
            }
            // Clone mutable ore lots, ledger, and quest progress before the first cheat.
            returnState=JsonUtility.ToJson(SnapshotNow());
            oldHeading=headingIndex;
            oldAutoTime=autoTime;
            admin=true;
            nextSummary=0;
            adminNote="Test oturumu açıldı. Normal kayıtların korunuyor.";
            Tell("Test oturumu    /    Kayıtlar ayrı tutulur");
        }
        bool CanTravelTest()
        {
            if(Underground>=0 && Gallery.Index(Position)<0)
            {
                adminNote="Önce galeride güvenli bir zemine in.";
                Tell(adminNote);
                return false;
            }
            if(!Hitched)return true;
            adminNote="Önce J ile arabayı bırak.";
            Tell(adminNote);
            return false;
        }
        void ToggleFlight()
        {
            if(flying){StopFlight();return;}
            if(!CanTravelTest())return;
            EnableTools();
            if(Isometric)SetMode(false);
            ShowSheet(Sheet.None);
            takeoff=CurrentMark;
            flying=true;
            player.enabled=false;
            ShowSmith(false,false);
            ResetMotion();
            Stance(Standing);
            crouchHeld=false;
            Capture(true);
        }
        void FlightInput()
        {
            if(Down(KeyCode.Escape)){StopFlight();return;}
            if(!captured || Cursor.lockState!=CursorLockMode.Locked)
            {
                Capture(Down(KeyCode.Mouse1));
                return;
            }
            var mouse=UnityEngine.InputSystem.Mouse.current;
            if(mouse!=null)
            {
                var d=Look(mouse.delta.ReadValue());
                yaw+=d.x*.11f; pitch=Mathf.Clamp(pitch-d.y*.11f,-80,80);
            }
            flightRate=Mathf.Clamp(flightRate*Mathf.Pow(1.22f,Input.mouseScrollDelta.y),1,90);
            var dir=Quaternion.Euler(pitch,yaw,0)*new Vector3(Axis(KeyCode.D,KeyCode.A),0,Axis(KeyCode.W,KeyCode.S));
            dir.y+=(Held(KeyCode.Space)?1:0)-(ControlHeld?1:0);
            float speed=flightRate*(Held(KeyCode.LeftShift)?3:1);
            FlyTo(Position+Vector3.ClampMagnitude(dir,1)*speed*Mathf.Min(.06f,Time.unscaledDeltaTime));
        }
        void FlyTo(Vector3 p)
        {
            if(Underground>=0)
            {
                var origin=Gallery.Origin(Underground);
                p.x=Mathf.Clamp(p.x,origin.x-12,origin.x+12);
                p.y=Mathf.Clamp(p.y,origin.y-4,origin.y+12);
                p.z=Mathf.Clamp(p.z,-5,Gallery.Length(Underground)+6);
            }
            else if(Outside)
            {
                p.x=Mathf.Clamp(p.x,Cadia.Origin-499,Cadia.Origin+499);
                p.y=Mathf.Clamp(p.y,-12,340);p.z=Mathf.Clamp(p.z,-499,499);
            }
            else
            {
                p.x=Mathf.Clamp(p.x,-12,12);p.y=Mathf.Clamp(p.y,-4,14);p.z=Mathf.Clamp(p.z,-12,12);
            }
            player.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
            Aim();
        }
        void StopFlight()
        {
            if(!flying)return;
            flying=false;
            ShowSmith(false,true);
            var here=CurrentMark;
            if(Underground<0 && Outside)here.point=SurfacePoint(Position.x-Cadia.Origin,Position.z);
            else here.point.y=Underground>=0?20.06f:.06f;
            if(!Land(here))
            {
                Warp(takeoff.point,takeoff.heading,takeoff.tilt);
                Tell("İniş güvenli değil. Başladığın yere döndün.");
            }
            else previous=takeoff;
            Capture(true);
        }
        Vector3 SurfacePoint(float x,float z)
        {
            float y=Cadia.Deck(x+Cadia.Origin,z)?10.18f:room.Height(x,z)+.12f;
            return ClearLanding(Cadia.Point(x,y,z));
        }
        // Validate after switching the active collider set. A blocked map click
        // must never strand the player under the terrain or inside a wall.
        bool Land(Mark dest)
        {
            var p=dest.point;
            bool outdoors=Cadia.Inside(p.x,p.z);
            bool shop=Mathf.Abs(p.x)<4.6f && Mathf.Abs(p.z)<3.65f;
            if(!outdoors && !shop && Gallery.Index(p)<0)return false;
            if(outdoors && p.y<=Cadia.Water+.05f)return false;
            Warp(p,dest.heading,dest.tilt);
            const int mask=Physics.DefaultRaycastLayers;
            var up=Vector3.up;
            for(int i=0;i<=32;i++)
            {
                Vector3 test=p;
                if(i!=0)
                {
                    test+=Quaternion.Euler(0,i*45,0)*Vector3.forward*(1+(i-1)/8)*.8f;
                    if(outdoors)
                    {
                        if(!Cadia.Inside(test.x,test.z))continue;
                        test=SurfacePoint(test.x-Cadia.Origin,test.z);
                    }
                    else if(shop && (Mathf.Abs(test.x)>4.5f || Mathf.Abs(test.z)>3.6f))continue;
                    else if(!shop && Gallery.Index(test)<0)continue;
                }
                if(!Physics.Raycast(test+up*1.25f,Vector3.down,out var hit,2.65f,mask,QueryTriggerInteraction.Ignore))continue;
                if(hit.normal.y<.71f || (outdoors && hit.point.y<Cadia.Water) || (!outdoors && Mathf.Abs(hit.point.y-test.y)>.32f))continue;
                var feet=hit.point+up*.08f;
                if(Physics.CheckCapsule(feet+up*.38f,feet+up*1.5f,.32f,mask,QueryTriggerInteraction.Ignore))continue;
                Warp(feet,dest.heading,dest.tilt);
                return true;
            }
            return false;
        }
        bool Go(Mark targetSpot)
        {
            if(!admin || !CanTravelTest())return false;
            Mark old=CurrentMark;
            if(Isometric)SetMode(false);
            if(!Land(targetSpot))
            {
                Warp(old.point,old.heading,old.tilt);
                adminNote="Güvenli zemin bulunamadı. Yakındaki başka bir nokta seç.";
                Tell(adminNote);
                return false;
            }
            previous=old;
            if(AtlasOpen){AtlasOpen=false;}
            ShowSheet(Sheet.None);
            Tell("Işınlandın   /   F10 ile geri dönebilirsin");
            return true;
        }
        bool ToRegion(int i)
        {
            if(i<0)return Go(new Mark(new Vector3(0,.05f,-2.65f),0,16));
            var p=Cadia.Places[i];
            if(i==1)p.y-=6;
            bool ok=Go(new Mark(SurfacePoint(p.x,p.y),i==0?180:i==9?-63:0,6));
            if(ok){seekPost=false;tale.tracking=0;headingIndex=i;}
            return ok;
        }
        bool AdminMap(Rect rect)
        {
            var e=Event.current;
            if(!admin || e.type!=EventType.MouseDown || e.button!=1 || !rect.Contains(e.mousePosition))return false;
            var uv=Rect.PointToNormalized(rect,e.mousePosition);
            e.Use();
            var pos=SurfacePoint((uv.x-.5f)*1000,(.5f-uv.y)*1000);
            if(!Go(new Mark(pos,yaw,7)))Atlas(false);
            return true;
        }
        void Grant(Ware id,int n)
        {
            if(!Book.Room(id,n)){adminNote="Depoda yeterli yer yok.";return;}
            Book.stock[(int)id]+=n;
            if(Parcel.IsOre(id))
                for(int i=0;i<n;i++)Book.oreStock.items.Add(new Parcel(id,Parcel.Legacy));
            adminNote=$"Depoya eklendi   /   {n} × {Catalog.Get(id).Name}";
        }
        void ClockAt(int h)
        {
            double target=(hud.Clock.Day-1)*2880d+h*120;
            // Earlier hours mean the next occurrence. Never rewind a live event journal.
            if(target<hud.Clock.Elapsed)target+=2880;
            hud.Clock.Advance(target-hud.Clock.Elapsed);
            adminNote="Gün "+hud.Clock.Day+"   /   Saat ayarlandı. İş emirlerinin süreleri korunuyor.";
        }
        void AdminHud(float width,float height)
        {
            if(!admin || HideHud)return;
            float x=27,y=height-79;
            Panel(x,y,293,56,ink);
            Label(x+12,y+3,269,flying?$"F8   UÇUŞ    /    {flightRate:0} m/sn     •    F10": "TEST KAYDI     /     F10   Admin Modu",rust,16);
            var p=Position;
            if(Outside && Underground<0)p.x-=Cadia.Origin;
            Label(x+12,y+28,269,stats?$"{1/Mathf.Max(.001f,frameSeconds):0} FPS     X {p.x:0}   Y {p.y:0.0}   Z {p.z:0}":"F10   /   Testi bitir",muted,15);
            if(!flying)return;
            Panel(width/2-219,height-89,438,58,ink);
            Label(width/2-218,height-83,436,captured?"WASD   Uç      Boşluk   Yüksel      Ctrl   Alçal":"Sağ tıklayarak fareyi yakala",linen,18,Face.Hud,Center);
            Label(width/2-218,height-55,436,"Shift   Hızlan     /     Tekerlek   Hız     /     F8   İn",gold,16,Face.Hud,Center);
        }
        void AdminPanel(float w,float h)
        {
            float x=(w-862)/2,y=(h-556)/2;
            Panel(0,0,w,h,new Color(.02f,.016f,.01f,.61f));
            Panel(x,y,862,556,charcoal);Panel(x,y,862,2,gold);
            Label(x+30,y+15,400,"Admin Modu",linen,36,Face.Book);
            Label(x+418,y+33,254,admin?"AYRI TEST KAYDI":"GELİŞTİRİCİ ARAÇLARI",rust,15,Face.Hud,Right);
            if(Press(x+699,y+23,132,39,"Kapat   F10")){ShowSheet(Sheet.None);return;}
            Panel(x+30,y+87,800,1,rule);
            if(!admin)
            {
                Icon(Catalog.Get(Ware.Hammer).Icon,x+377,y+110,108);
                Label(x,y+142,862,"Hedefini bulmak için oyunda L tuşuna bas.",gold,23,Face.Book,Center);
                Label(x,y+184,862,"Buradaki araçlar yalnızca deneme içindir. Hikâyede ilerlemek için kullanman gerekmez.",linen,18,Face.Prose,Center);
                Label(x,y+234,862,"Test oturumuna geç",linen,31,Face.Menu,Center);
                Label(x,y+307,862,"Bu noktadan sonra tüm kayıtlar ayrı bir klasöre yazılır.",linen,20,Face.Prose,Center);
                Label(x,y+342,862,"Testi bitirdiğinde bu ana geri döneceksin.",muted,20,Face.Prose,Center);
                if(Btn(x+248,y+413,366,"Araçları etkinleştir",true))EnableTools();
                Label(x,y+479,862,"F8 ile doğrudan uçuşa geçmek de test oturumu açar.",gold,17,Face.Hud,Center);
                return;
            }
            string[] tabs={"Işınlanma","Zaman ve oyuncu","Envanter","Dünya Simülasyonu"};
            for(int i=0;i<tabs.Length;i++)if(Press(x+30+i*203,y+107,191,44,tabs[i],adminTab==i)){adminTab=i;adminNote="";}
            if(adminTab==0)
            {
                Label(x+30,y+167,800,"BÖLGELER    /    M haritasında yol görünümüne sağ tıklayarak da ışınlanabilirsin.",gold,16);
                for(int i=0;i<10;i++)
                    if(Press(x+30+i%5*162,y+206+i/5*48,152,41,i==0?"Batı kapısı":Cadia.Names[i]))
                    {ToRegion(i);return;}
                if(Press(x+30,y+309,191,40,"Atölye içi",true)){ToRegion(-1);return;}
                for(int i=0;i<3;i++)
                    if(Press(x+233+i*203,y+309,192,40,i==0?"Bakır galerisi":i==1?"Demir galerisi":"Derin galeri"))
                    {Go(new Mark(Gallery.Origin(i)+new Vector3(.45f,.06f,1.58f),0,8));return;}
                Panel(x+30,y+372,800,1,hairline);
                if(Press(x+30,y+396,191,46,"Uçuş   F8",true)){ToggleFlight();return;}
                if(Press(x+233,y+396,192,46,"Konumu kaydet")){bookmark=CurrentMark;adminNote="Konum bu oturum için saklandı.";}
                if(Press(x+436,y+396,192,46,"Konuma git",false,bookmark.HasValue)){Go(bookmark.Value);return;}
                if(Press(x+639,y+396,192,46,"Geri dön",false,previous.HasValue)){Go(previous.Value);return;}
            }
            else if(adminTab==1)
            {
                Label(x+30,y+168,794,$"GÜN {hud.Clock.Day}     /     {hud.Clock.Hour:00}.{hud.Clock.Minute:00}         •         Saat hızı   ×{clockRate}",gold,17);
                int[] hours={6,12,18,23};
                int[] speeds={0,1,5,20};
                for(int i=0;i<4;i++)
                {
                    if(Press(x+30+i*203,y+207,191,39,hours[i].ToString("00")+".00"))ClockAt(hours[i]);
                    if(Press(x+30+i*203,y+254,191,39,i==0?"Saati durdur":"Saat   ×"+speeds[i],clockRate==speeds[i]))clockRate=speeds[i];
                }
                Label(x+30,y+307,794,"OYUNCU     /     Geçmiş saatler ertesi güne ilerler.",gold,16);
                if(Press(x+30,y+346,260,40,"Sonsuz dayanıklılık",endless)){endless=!endless;energy=100;}
                if(Press(x+300,y+346,260,40,"Yüksüz hız   /   240 kg",Ores.Bag.Expanded))
                {
                    if(Ores.Bag.Weight>12000)adminNote="Önce çantayı 12 kg altına indir.";
                    else Ores.Bag.Expanded=!Ores.Bag.Expanded;
                }
                if(Press(x+570,y+346,260,40,"FPS ve koordinatlar",stats))stats=!stats;
                if(Press(x+30,y+399,260,40,"+ 100 altın",false,hud.Purse.Balance<=long.MaxValue-10000))
                {hud.Purse.Credit(10000);adminNote="Bakiye   /   "+hud.Purse.Balance+" gümüş";}
                if(Press(x+300,y+399,260,40,"Kazmaları onar")){Mine.durability[0]=36;Mine.durability[1]=18;adminNote="İki kazma da onarıldı.";}
                if(Press(x+570,y+399,260,40,"Damarları yenile"))
                {System.Array.Clear(returns,0,returns.Length);System.Array.Clear(hits,0,hits.Length);RefreshVeins();adminNote="Tüm damarlar yenilendi.";}
            }
            else if(adminTab==3)WorldPanel(x+30,y+161);
            else
            {
                int index=(int)adminItem;
                int count=Catalog.All.Length;
                var item=Catalog.Get(adminItem);
                Label(x+30,y+166,800,$"KATALOG      /      {index+1}   –   {count}",gold,16);
                Icon(item.Icon,x+39,y+218,108);
                Label(x+173,y+204,440,item.Name,linen,28,Face.Book);
                Label(x+173,y+260,453,"Depoda   "+Book.Count(adminItem)+"     /     Çantada   "+Ores.Bag.Amount(adminItem),muted,19);
                if(Press(x+566,y+224,125,42,"Önceki"))adminItem=(Ware)((index+count-1)%count);
                if(Press(x+701,y+224,130,42,"Sonraki"))adminItem=(Ware)((index+1)%count);
                if(Press(x+30,y+339,191,41,"Depoya +1"))Grant(item.Id,1);
                if(Press(x+233,y+339,192,41,"Depoya +10"))Grant(item.Id,10);
                if(Press(x+436,y+339,192,41,"Çantaya +1",false,Parcel.IsOre(item.Id)||item.Id==Ware.IronBar))
                {
                    bool ok=item.Id==Ware.IronBar?Ores.Bag.TryAddIngot():Ores.Bag.Pack(new Parcel(item.Id,Parcel.Legacy));
                    adminNote=ok?item.Name+" çantaya eklendi.":"Çanta dolu.";
                }
                if(Press(x+639,y+339,192,41,"Depoyu doldur",true))
                {
                    foreach(var it in Catalog.All)if(Book.Count(it.Id)<10 && Book.Room(it.Id,10-Book.Count(it.Id)))Grant(it.Id,10-Book.Count(it.Id));
                    adminNote="Depo her üründen en az 10 adet olacak şekilde tamamlandı.";
                }
                Ware[] quick={Ware.LongSword,Ware.Wood,Ware.Coal,Ware.Copper,Ware.Iron,Ware.Silver,Ware.Gold,Ware.Diamond};
                string[] names={"Kılıç","Odun","Kömür","Bakır","Demir","Gümüş","Altın","Elmas"};
                for(int i=0;i<8;i++)if(Press(x+30+i*101,y+401,94,39,names[i],adminItem==quick[i]))adminItem=quick[i];
            }
            Panel(x+30,y+469,800,1,rule);
            string hint=adminTab==3?WorldHint(x+30,y+161):null;
            Label(x+30,y+488,585,hint??(adminNote!=""?adminNote:"Testi bitirince önceki oyununa dönersin."),gold,17,Face.Prose);
            if(Press(x+632,y+483,199,43,"Testi bitir ve dön"))ExitTools();
        }
    }
}