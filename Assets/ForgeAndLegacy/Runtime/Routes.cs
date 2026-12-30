using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        int headingIndex=1,discovered=1,selected;
        public bool AtlasOpen {get;private set;}
        public int Discovered=>discovered;
        Texture2D chart;
        public void PrepareValleyShot()=>room.ValleyFrame(view);
        public float Altitude(float x,float z)=>room.Height(x,z);
        public Vector3 DepositAt(int i)=>room.Sites[i]+Vector3.right*Cadia.Origin;
        public void EnterValley()
        {
            Begin();
            hud.Clock.Advance(360);
            Warp(Cadia.Start,84,3);
            Tell("Batı kapısı   •   M ile yol haritasını aç");
        }
        float Range(int j)
        {
            var d=Cadia.Places[j];
            return new Vector2(Position.x-Cadia.Origin-d.x,Position.z-d.y).magnitude;
        }
        public void VisitDistrict()
        {
            for(int i=1;i<Cadia.Places.Length;i++)
            {
                if((discovered&(1<<i))!=0 || Range(i)>19) continue;
                discovered|=1<<i;
                Sound("VillageBell",.13f);
                Tell("Keşfedildi    /    "+Cadia.Names[i]);
            }
        }
        public void Atlas(bool open)
        {
            if(!Outside || menu || intro)return;
            AtlasOpen=open;
            if(open)
            {
                illustration=false;
                if(!survey)survey=room.Survey();
                if(!chart)chart=Resources.Load<Texture2D>("Cadia/Atlas");
                selected=Mathf.Max(0,headingIndex);
            }
            Time.timeScale=open?0:1;
            Capture(!open);
        }
        public bool Ride(int place)
        {
            if(!Outside || Underground>=0 || Hitched || place<0 || place>=Cadia.Places.Length || (discovered&(1<<place))==0 ||
                Range(place)<15 || Journey.stage==Stage.Tongs || swing>0)return false;
            var p=Cadia.Places[place];
            float sec=Mathf.Ceil(Road(place)*.31f);
            float y=place==7?10.18f:room.Height(p.x,p.y);
            // The market destination stands beside the fountain.
            if(place==1)p.y-=6;
            seekPost=false;tale.tracking=0;
            headingIndex=place;
            if(AtlasOpen) Atlas(false);
            Warp(ClearLanding(Cadia.Point(p.x,y+.12f,p.y)),place==9?-63:place==0?180:place==8?-90:place==7?0:0,place==9?9:place==2||place==3?20:3);
            hud.Clock.Advance(sec);Journey.Tick(sec);Ores.Tick(sec); RefreshVeins();
            Tell(Cadia.Names[place]+"    /    "+Mathf.CeilToInt(sec*.5f)+" dk yolculuk");
            return true;
        }
        bool TrailInput()
        {
            if(Down(KeyCode.M) && swing<=0) { Atlas(true);return true; }
            if(Down(KeyCode.N))
            {
                seekPost=false;tale.tracking=0;
                if(++headingIndex==Cadia.Places.Length)headingIndex=-1;
                Tell(headingIndex<0?"Yön işareti kapalı":"Hedef    /    "+Cadia.Names[headingIndex]);
            }
            return false;
        }
        string District()
        {
            float x=Position.x-Cadia.Origin,z=Position.z;
            if(Range(9)<26)return "Derin Maden   •   Altın, gümüş ve elmas";
            if(Range(2)<35)return "Bakır Madeni   •   Damarı hedefle";
            if(Range(3)<35)return "Demir Madeni   •   Damarı hedefle";
            if(Range(7)<45)return "Taş Köprü   /   Güney ticaret yolu";
            if(Range(6)<41)return "Su Değirmeni   /   Doğu kıyısı";
            if(Range(8)<115)return "Göl Kıyısı   /   Batı ormanı";
            if(Range(4)<69)return "Cadia Kalesi";
            if(Range(1)<28)return "Pazar Meydanı   /   Batı kapısında demirci";
            if(Range(1)<103)return "Cadia   •   Batıda bakır, kuzeyde demir";
            if(z>174)return "Kuzey Sırtları";
            if(z< -208)return "Güney Yolu";
            return x<0?"Dere Ormanı":"Doğu Çiftlikleri";
        }
        void RouteSheet(float width,float height)
        {
            Panel(0,0,width,height,new Color(.018f,.019f,.018f,.86f));
            float size=Mathf.Min(height-76,width-415),x=(width-size-357)*.5f,y=(height-size)*.5f;
            MapInset(x,y,size);
            float r=x+size+28;
            Panel(r-15,y,346,size,ink);
            Label(r,y+12,308,"CADIA",gold,36,Face.Book);
            int knownCount=0;
            for(int j=0;j<Cadia.Names.Length;j++)if((discovered&(1<<j))!=0)knownCount++;
            Label(r,y+66,320,"1 km²      •      Keşif     "+knownCount+" / "+Cadia.Names.Length,muted,16);
            Panel(r,y+98,309,1,rule);
            for(int i=0;i<Cadia.Names.Length;i++)
            {
                float row=y+100+i*36;
                var box=new Rect(r,row,310,35);
                bool known=(discovered&(1<<i))!=0;
                if(i==selected || box.Contains(Event.current.mousePosition))
                    Panel(r,row,310,35,new Color(.72f,.46f,.16f,i==selected?.38f:.14f));
                Gem(r+14,row+18,known?7:4,known?gold:muted);
                Label(r+32,row+3,192,(i+1)+"    "+Cadia.Names[i],i==selected?gold:linen,19,Face.Prose);
                Label(r+221,row+6,78,Mathf.RoundToInt(Road(i))+" m",muted,16,Face.Hud,TextAnchor.MiddleRight);
                if(GUI.Button(box,GUIContent.none,GUIStyle.none))selected=i;
            }
            bool canTravel=Underground<0 && !Hitched && (discovered&(1<<selected))!=0 && Range(selected)>=15;
            string status=canTravel?"Yolculuk süresi   /   "+Mathf.CeilToInt(Mathf.Ceil(Road(selected)*.31f)*.5f)+" dk":
                Underground>=0?"Önce galeriden çık":Hitched?"Önce yük arabasını bırak":Range(selected)<15?"Buradasın":"Hızlı yolculuk için önce burayı keşfet";
            Label(r,y+470,325,status,muted,17,Face.Prose);
            if(Btn(r,y+511,canTravel?147:310,"Hedef seç",true)){seekPost=false;tale.tracking=0;headingIndex=selected;Atlas(false);return;}
            if(canTravel && Btn(r+158,y+511,152,"Yola çık")){Ride(selected);return;}
            if(Btn(r,y+562,310,"Haritayı kapat     /     M"))Atlas(false);
            Label(r,y+606,322,admin && !illustration?"TEST   /   Sağ tıkla ışınlan":"Turkuaz ok   /   Konum       A   /   Araba",muted,15);
        }
    }
}
