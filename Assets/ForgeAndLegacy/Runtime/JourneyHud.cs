using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        bool intro;
        public bool Intro => intro || sheet==Sheet.Hunter;
        public Vector3 ImpactPosition => contactPoint;
        readonly string[] slots={"slot1","slot2","slot3","quick","auto"};
        readonly string[] titles={"I","II","III","Hızlı","Otomatik"};
        string[] summaries;
        float nextSummary;
        static readonly Color gold=new Color(.94f,.74f,.43f);
        static readonly Color linen=new Color(.985f,.935f,.82f);
        static readonly Color muted=new Color(.77f,.75f,.68f);
        static readonly Color ink=new Color(.044f,.042f,.038f,.89f);
        static readonly Color rule=new Color(.93f,.74f,.46f,.47f);
        enum Face { Hud, Logo, Menu, Book, Prose, Hand }
        GUIStyle[] styles;
        readonly GUIContent measure=new GUIContent();
        Texture2D curtain;
        public void AimForPreview() { intro=true;AimTitle();UpdateTools();intro=false; }
        void AimTitle()
        {
            var p=new Vector3(1.68f+.24f*Mathf.Sin(Time.unscaledTime*.158f),1.505f+.039f*Mathf.Sin(Time.unscaledTime*.31f),-1.74f+.142f*Mathf.Cos(Time.unscaledTime*.158f));
            view.transform.SetPositionAndRotation(p,Quaternion.LookRotation(new Vector3(-1.07f,1.36f,1.19f)-p));
        }
        public void Begin()
        {
            if(portraitIndex>=0)ShowPortrait(-1);
            intro=false;ShowSmith(false,true);SetMenu(false);Aim();Sound("Ring",.2f);
        }
        void SetMenu(bool active)
        {
            menu=active;
            nextSummary=0;
            Time.timeScale=active && !intro ? 0 : 1;
            Capture(!active && !intro && !Isometric);
        }
        void Prepare()
        {
            if(styles!=null)return;
            GUIStyle Style(string name)=>new GUIStyle(GUI.skin.label)
            {
                font=Resources.Load<Font>("Cadia/"+name), padding=new RectOffset(),
                wordWrap=false,richText=false,clipping=TextClipping.Clip
            };
            styles=new GUIStyle[(int)Face.Hand+1];
            styles[(int)Face.Hud]=Style("AlegreyaSans-Regular");
            styles[(int)Face.Logo]=Style("PirataOne");
            styles[(int)Face.Menu]=Style("GrenzeGotisch");
            styles[(int)Face.Book]=Style("Texturina");
            styles[(int)Face.Prose]=Style("Caudex");
            styles[(int)Face.Hand]=Style("JimNightshade");
            curtain=new Texture2D(256,1,TextureFormat.RGBA32,false);
            curtain.wrapMode=TextureWrapMode.Clamp;
            for(int i=0;i<256;i++) curtain.SetPixel(i,0,new Color(.027f,.022f,.017f,.97f*(1-Mathf.SmoothStep(0,1,(i-32)/188f))));
            curtain.Apply();
        }
        void Panel(float x,float y,float w,float h,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Label(float x,float y,float width,string text,Color color,int size=18,Face face=Face.Hud,TextAnchor align=TextAnchor.MiddleLeft)
        {
            var original=text;
            text=Hint(text);
            var style=styles[(int)face];
            style.fontSize=size;
            style.alignment=align;
            // Fit longer names without moving the control or its hit area.
            if(face!=Face.Hud || original!=text || draft!=null)
            {
                measure.text=text;
                float needed=style.CalcSize(measure).x;
                if(needed>width)
                {
                    style.fontSize=Mathf.Max(12,Mathf.FloorToInt(size*(width-2)/needed));
                    while(style.fontSize>12 && style.CalcSize(measure).x>width)style.fontSize--;
                }
            }
            style.normal.textColor=color;
            GUI.Label(new Rect(x,y,width,size*1.55f),text,style);
        }
        // Rotate in local HUD coordinates before applying the global screen scale.
        static void Pivot(float angle,Vector2 anchor)
        {
            var offset=new Vector3(anchor.x,anchor.y,0);
            GUI.matrix=GUI.matrix*Matrix4x4.Translate(offset)*
                Matrix4x4.Rotate(Quaternion.AngleAxis(angle,Vector3.forward))*Matrix4x4.Translate(-offset);
        }
        void Gem(float x,float y,float size,Color color)
        {
            var old=GUI.matrix;
            Pivot(45,new Vector2(x,y));
            Panel(x-size/2,y-size/2,size,size,color);GUI.matrix=old;
        }
        bool Btn(float x,float y,float width,string label,bool primary=false)
        {
            var box=new Rect(x,y,width,37);
            bool hot=box.Contains(Event.current.mousePosition);
            Panel(x,y,width,37,hot?gold:primary?new Color(.62f,.36f,.14f,.8f):new Color(.94f,.76f,.48f,.09f));
            Panel(x,y,width,1,rule);Panel(x,y+36,width,1,rule);
            Label(x,y+1,width,label,hot?Color.black:linen,22,Face.Menu,TextAnchor.MiddleCenter);
            return GUI.Button(box,GUIContent.none,GUIStyle.none);
        }
        void Title(float width,float height)
        {
            GUI.DrawTexture(new Rect(0,0,width,height),curtain);
            float x=width*.074f,y=height*.5f-282;
            Panel(x,y+12,47,1,rule);Gem(x+56,y+12,6,gold);
            var identity=GameIdentity.Current;
            Label(x+75,y-2,320,identity.subtitle,gold,15,Face.Prose);
            if(identity.logo)
                GUI.DrawTexture(new Rect(x,y+35,440,185),identity.logo,ScaleMode.ScaleToFit,true);
            else
            {
                bool single=string.IsNullOrWhiteSpace(identity.secondLine);
                Label(x-2,y+(single?58:10),510,identity.firstLine,linen,95,Face.Logo);
                if(!single)Label(x,y+115,510,identity.secondLine,gold,73,Face.Logo);
            }
            Panel(x,y+241,320,1,rule);Gem(x+322,y+241,5,gold);
            Label(x,y+255,450,"İlk kez oynuyorsan Hikâye’yi seç.",linen,20,Face.Prose);
            if(Btn(x,y+303,296,"Hikâye   /   "+identity.chapterTitle,true)) StartTale();
            if(Btn(x,y+352,144,"Serbest oyun")) Begin();
            if(Btn(x+152,y+352,144,"Vadiye çık")) EnterValley();
            if(Btn(x,y+401,296,"Kayıtları yükle")) SetMenu(true);
            if(Btn(x,y+450,144,"Karakterler")) ShowPortrait(0);
            if(Btn(x+152,y+450,144,"Vadi turu"))StartTour();
            if(Btn(x,y+499,144,"Ayarlar"))OpenSettings();
            if(Btn(x+152,y+499,144,"Çıkış")) Application.Quit();
            Label(x,height-51,420,BuildCaption,muted,14,Face.Hud);
        }
        void Destination(float width)
        {
            if(Isometric || !captured)return;
            Vector3 goal;float meters=-1;
            string title;
            if(Underground>=0)
            { goal=Gallery.Origin(Underground);title="Çıkış"; }
            else if(seekPost && !Hitched)
            {
                goal=Outside?room.PostPoint:new Vector3(0,0,-3.5f);
                title=Outside?"Sabah ilanı":"Atölyeden çık";
            }
            else if(SeekingGuild && !Hitched && (!Outside || headingIndex==1))
            {
                if(Outside)
                {
                    int guild=tale.tracking-1;
                    int targetId=tale.contacts.follow>0?tale.contacts.follow-1:Guilds.FirstHost+guild;
                    goal=room.MemberPoint(targetId);
                    title=room.MemberPresent(targetId) || Range(1)>40
                        ?(tale.contacts.follow>0?Guilds.Name(targetId):GameIdentity.Current.Group(guild).sign):"Gündüz gel";
                }
                else {goal=new Vector3(0,0,-3.5f);title="Pazara çıkış";}
            }
            else if(Outside)
            {
                if(target>=0 || headingIndex<0 || (headingIndex==0 && Door))return;
                int mine=headingIndex switch {2=>0,3=>1,9=>2,_=>-1};
                if(mine>=0 && Range(headingIndex)<16)
                {goal=Mouth(mine);title="Galeri girişi";}
                else
                {
                    meters=Road(headingIndex);
                    var pt=tracing[1];
                    goal=Cadia.Point(pt.x,0,pt.y);title=Cadia.Names[headingIndex];
                }
            }
            else if(Story && !tale.quiet && Chapter==1)
            {goal=BuyerPosition;title="Eren";}
            else if(Story && !tale.quiet && Chapter==3 && Book.Count(Ware.IronBar)==0 &&
                Book.Count(Ware.Iron)==0 && Ores.FirstStock(Position,out var stock,out bool bar))
            {goal=stock;title=bar?"Külçe":"Demir cevheri";}
            else if(Story && !tale.quiet && (Chapter==8 || (Chapter==9 && !HasSwordCargo && NeedOre)))
            {goal=new Vector3(0,0,-3.5f);title="Çıkış";}
            else if(Journey.stage==Stage.Tongs || Journey.stage==Stage.Anvil)
            {goal=new Vector3(-.68f,0,.22f);title="Örs";}
            else if(Journey.stage==Stage.Shaped)
            {goal=new Vector3(-3.91f,0,.21f);title="Su teknesi";}
            else if(Journey.stage==Stage.Quenched)
            {goal=new Vector3(3.94f,0,.18f);title="Bileme taşı";}
            else if(Journey.stage==Stage.Finished || (Ores.Bag.Copper>0 && Ores.Bag.Count==0 && Ores.Bag.Ingots==0 && Journey.stage==Stage.Empty && Ores.Forge.State==HeatState.Idle))
            {goal=BuyerPosition;title=Story?"Eren":"Avcı";}
            else if(Journey.stage!=Stage.Empty || Ores.Bag.Count>0 || Ores.Bag.Ingots>0 || Ores.Forge.State!=HeatState.Idle)
            {goal=new Vector3(0,0,2.25f);title="Ocak";}
            else if(Ores.GroundCount==0 && !Door)
            {goal=new Vector3(0,0,-3.5f);title="Çıkış";}
            else return;
            Vector3 delta=goal-Position;
            delta.y=0;
            float angle=Vector3.SignedAngle(Quaternion.Euler(0,yaw,0)*Vector3.forward,delta,Vector3.up);
            float mid=width*.5f;
            Panel(mid-119,25,238,37,ink);
            string distance=(meters<0?delta.magnitude:meters).ToString(Outside?"0":"0.0",System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));
            Label(mid-94,29,188,title+"    /    "+distance+" m",linen,18,Face.Hud,TextAnchor.MiddleCenter);
            if(Mathf.Abs(angle)<16)Gem(mid,64,7,gold);
            else Label(angle<0?mid-117:mid+89,25,28,angle<0?"<":">",gold,22,Face.Hud,TextAnchor.MiddleCenter);
        }
        void PlayHud(float width,float height)
        {
            if(HideHud)return;
            if(Resting)
            {
                float mid=width*.5f;
                Panel(mid-158,height-115,316,74,ink);
                Label(mid-154,height-109,308,"OCAK BAŞINDA",gold,16,Face.Hud,TextAnchor.MiddleCenter);
                Label(mid-154,height-84,308,$"Gün {hud.Clock.Day}   •   {hud.Clock.Hour:00}.{hud.Clock.Minute:00}",linen,22,Face.Hud,TextAnchor.MiddleCenter);
                return;
            }
            Destination(width);
            NewsNotice(width);
            var bag=Ores.Bag;
            var c=hud.Clock;
            Panel(27,25,235,72,ink);Panel(27,25,3,72,gold);
            Label(44,32,127,$"Gün {c.Day}   •   {c.Hour:00}.{c.Minute:00}",linen,19);
            Label(44,62,203,$"{hud.Purse.Gold} altın    {hud.Purse.Silver} gümüş",gold,17);
            Label(188,33,70,"F1  Menü",muted,15);
            float r=width-295;
            Panel(r,25,268,72,ink);
            Label(r+14,32,238,$"Demir {bag.Count}     Bakır {bag.Copper}     Külçe {bag.Ingots}",linen,18);
            Label(r+14,62,238,$"Yük    {bag.Weight/1000} / {bag.Capacity/1000} kg",gold,16);
            Panel(r+130,74,120,4,rule);Panel(r+130,74,120*bag.Weight/bag.Capacity,4,gold);
            Panel(r,104,268,35,ink);
            Label(r+14,108,247,Book.pinned>=0?"B   /   "+Catalog.All[Book.pinned].Name+"    •    "+Book.stock[Book.pinned]:Story && !tale.readEnding?"B   Çanta     /     L   Günlük":"B   Defter     /     L   Günlük",gold,17);
            if(bag.Silver+bag.Gold+bag.Diamond>0)
            {
                Panel(r,142,268,32,ink);
                Label(r+14,145,245,$"Gümüş {bag.Silver}    Altın {bag.Gold}    Elmas {bag.Diamond}",linen,16);
            }
            if(!Story && !Outside && Book.made==0 && Book.expenses==0 && Journey.sold==0 && Journey.stage==Stage.Empty)
            {
                Panel(r,bag.Silver+bag.Gold+bag.Diamond>0?181:146,268,62,ink);
                float line=bag.Silver+bag.Gold+bag.Diamond>0?184:149;
                Label(r+14,line,244,"İlk işin    /    Eren’le konuş",linen,17);
                Label(r+14,line+26,244,"L ile şehir rehberine bak.",muted,16);
            }
            if(energy<99)
            {
                Panel(27,105,235,5,ink);Panel(27,105,2.35f*energy,5,new Color(.52f,.8f,.58f));
            }
            if(!Isometric && captured)
            {
                Gem(width/2,height/2,5,ink);Gem(width/2,height/2,3,linen);
            }
            float x=width/2-246,y=height-102;
            townTarget=captured?ContactNow():-1;
            MemberHint(width,height);
            string guide=Guide();
            if(!captured && !Isometric) guide="Sağ tık    •    Fareyi yakala";
            else if(Journey.stage==Stage.Empty && !Isometric && Ores.Pickup(Position)!="" && bag.Count==0)
                guide=Ores.Pickup(Position)+(Door?"      /      R   Keşfe çık":"");
            if(AtStool && captured && Journey.stage==Stage.Empty)guide=Guide();
            if(captured && Story && !tale.quiet && !Outside && Journey.stage==Stage.Empty)
            {
                if(Chapter==1)guide="Avcı Eren’e yaklaş";
                else if(Chapter==2)guide="B    Çantanı kontrol et";
                else if(Chapter==8)guide=Door?"R   Vadiye çık":"Atölye kapısına git";
                else if(Chapter==9 || Chapter==10)guide=Door?"R   Vadiye çık     /     B   Usta Defteri":"B   Usta Defteri";
            }
            if(captured && !Isometric && ((Story && !tale.accepted && Buyer) || CanAskEren))guide=Story && Chapter==2?"B    Çantanı kontrol et     /     R    Eren":"R   Eren ile konuş";
            if(captured && !Isometric && SeekingGuild && !Outside)guide=Door?"R    Pazara çık":"Atölye kapısından dışarı çık";
            if(Ores.AtForge(Position) && Ores.Forge.State==HeatState.Smelting)
                guide=$"{Ores.Forge.Temperature} °C   •   {Ores.Forge.Remaining:0.0} sn    V  Körük {Ores.Forge.Air}/5    X  İptal";
            if(LookingAtPost)guide=LatestIssue>0?"R    Sabah ilanını oku":"İlk ilan saat 07.00’de asılacak";
            else if(seekPost && !Outside)guide=Door?"R    İlana bakmak için dışarı çık":"Atölye kapısına git";
            if(AtShopSign)guide=shop.open?"R    Dükkânı kapat":"R    Dükkânı aç";
            else {int customer=CustomerInView();if(customer>=0)guide="R    "+VisitorName(shop.guests[customer]) + " ile konuş";}
            Panel(x,y,492,70,ink);
            Panel(x+12,y,468,1,rule);Gem(x+246,y,7,gold);
            Label(x,y+8,492,guide,linen,20,Face.Prose,TextAnchor.MiddleCenter);
            if(Journey.stage==Stage.Anvil && !Isometric)
            {
                Panel(x+56,y+47,380,7,rule);
                Panel(x+185,y+47,122,7,new Color(.53f,.82f,.49f));
                Gem(x+56+380*Journey.Needle,y+50,10,linen);
            }
            else
            {
                string detail=Time.unscaledTime<noticeTime ? notice : Ores.Message;
                if(detail=="" && Door && !AtShopSign && !LookingAtPost)
                    detail=shop.open?"Dükkân açık   ·   Uzaklaşırsan kapanır":"Dükkân kapalı   ·   Kapının yanındaki tabelaya bak";
                if(detail=="" && Outside && Underground<0 && Range(0)<6 && !CartNear)
                    detail="B   Madencilik    /    J   Arabaya yaklaş";
                if(detail=="" && Outside)detail=$"Z   Kazma {Mine.active+1}   {Mine.Life}/{Mine.Capacity}    •    B   Yük    •    "+(Underground>=0?"M   Harita":Hitched?"J   Bırak":CartNear?"J   Arabayı çek":"M   Harita");
                if(detail=="") detail=Isometric?"F5   Kaydet     /     F9   Yükle": "WASD   Yürü     /     Tab   Yönetim     /     Esc   Fare";
                Label(x,y+40,492,detail,gold,16,Face.Hud,TextAnchor.MiddleCenter);
            }
        }
        void Records(float width,float height)
        {
            if(summaries==null || Time.unscaledTime>=nextSummary)
            {
                summaries=System.Array.ConvertAll(slots,Summary);nextSummary=Time.unscaledTime+2;
            }
            Panel(0,0,width,height,new Color(.02f,.015f,.01f,.62f));
            float x=width/2-300,y=height/2-247;
            Panel(x,y,600,494,new Color(.069f,.057f,.044f,.98f));
            Panel(x,y,600,2,gold);Gem(x+300,y,10,gold);
            Label(x+26,y+18,230,admin?"Test kayıtları":GameIdentity.Current.Title,gold,26,Face.Logo);
            if(!intro && Btn(x+237,y+17,141,"Amacım ne?")){SetMenu(false);ShowSheet(Sheet.StoryBook);return;}
            if(Btn(x+384,y+17,190,"Ayarlar"))OpenSettings();
            Label(x+27,y+67,564,"E   Al     F   Erit     H   Isıt / Maşa     R   Etkileşim     Sol tık   Vur",linen);
            Label(x+27,y+94,555,"Q   Cevher bırak      G   Külçe bırak      F5   Kaydet      F9   Yükle",muted,17);
            for(int i=0;i<slots.Length;i++)
            {
                float line=y+145+i*49;
                Label(x+26,line+5,86,titles[i],gold);
                Label(x+110,line+5,248,summaries[i],linen,17);
                if(!intro && i<3 && Btn(x+362,line,97,"Kaydet")){ Save(slots[i]); nextSummary=0; }
                if(Btn(x+469,line,105,"Yükle")) {Load(slots[i]);GUIUtility.ExitGUI();}
            }
            Label(x+27,y+385,544,Time.unscaledTime<noticeTime?notice:ControlsHint,gold,17);
            if(Btn(x+26,y+428,261,intro?"Geri":"Devam et",true))SetMenu(false);
            if(!intro && Btn(x+306,y+428,268,"Kaydet ve çık") && Save("auto")) Application.Quit();
        }
        public void DrawJourney()
        {
            Prepare();
            float scale=Mathf.Min(Screen.height/720f,Screen.width/1100f);
            if(scale<=0)return;
            var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float width=Screen.width/scale,height=Screen.height/scale;
            if(draft!=null)SettingsPanel(width,height);
            else if(sheet!=Sheet.None)DrawSheet(width,height);
            else if(LedgerOpen)LedgerView(width,height);
            else if(InTour)TourHud(width,height);
            else if(AtlasOpen) RouteSheet(width,height);
            else if(menu) Records(width,height);
            else if(intro && portraitIndex>=0) PortraitPage(width,height);
            else if(intro) Title(width,height);
            else
            {
                if(!flying)PlayHud(width,height);
                if(!HideHud && !Resting && !flying)ChapterTracker();
                AdminHud(width,height);
            }
            GUI.matrix=old;
        }
    }
}
