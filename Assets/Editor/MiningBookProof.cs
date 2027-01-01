using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using ForgeAndLegacy;
using System.Reflection;
using Page=ForgeAndLegacy.Workshop.Page;

static class MiningBookProof
{
    public static void Run(Workshop w)
    {
        var flags=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
        var begin=typeof(GUIUtility).GetMethod("BeginContainer",flags);
        var end=typeof(GUIUtility).GetMethod("Internal_EndContainer",flags);
        var args=Array.ConvertAll(begin.GetParameters(),p=>p.ParameterType==typeof(int)?(object)0:Activator.CreateInstance(p.ParameterType,true));
        var old=RenderTexture.active;
        var ev=Event.current;
        var cam=Camera.main;
        var money=w.GetComponent<PrototypeHud>().Purse;
        var book=w.Book;
        var adminPanel=typeof(Workshop).GetMethod("AdminPanel",BindingFlags.Instance|BindingFlags.NonPublic);
        bool worldPanel=false,social=false;
        MethodInfo extraPanel=null;
        var socialPanel=typeof(Workshop).GetMethod("SocialPanel",BindingFlags.Instance|BindingFlags.NonPublic);
        try
        {
            void Snap(string name,Page page,Ware id,int width=1280,int height=720,EventType kind=EventType.Repaint,Vector2 mouse=default)
            {
                if(name!=null && !worldPanel)w.Browse(page,id);
                var hud=RenderTexture.GetTemporary(width,height,24);
                var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
                if(name!=null){cam.targetTexture=hud;cam.Render();}
                RenderTexture.active=hud;
                GL.PushMatrix();
                GL.LoadPixelMatrix(0,width,height,0);
                var evGUI=new Event{type=kind,mousePosition=mouse};
                Event.current=evGUI;

                begin.Invoke(null,args);
                try
                {
                    Event.current=evGUI;GUI.skin=null;
                    float scale=Mathf.Min(height/720f,width/1100f);
                    float k=scale/EditorGUIUtility.pixelsPerPoint;
                    GUI.matrix=Matrix4x4.Scale(new Vector3(k,k,1));
                    float clip=extraPanel?.Name=="Folio"?Mathf.Min(width/scale/1672f,height/scale/1009f):1f;
                    GUI.BeginGroup(new Rect(-mouse.x/clip,-mouse.y/clip,width/scale/clip,height/scale/clip));
                    if(worldPanel)(extraPanel??(social?socialPanel:adminPanel)).Invoke(w,new object[]{width/scale,height/scale});
                    else w.LedgerView(width/scale,height/scale);
                    GUI.EndGroup();
                }
                finally {end.Invoke(null,null);}
                GL.PopMatrix();
                RenderTexture.active=hud;
                if(name!=null) { frame.ReadPixels(new Rect(0,0,width,height),0,0);frame.Apply();
                File.WriteAllBytes("Logs/Book"+name+".png",frame.EncodeToPNG()); }
                cam.targetTexture=null;RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(hud);UnityEngine.Object.Destroy(frame);
            }
            void Click(float x,float y)
            {
                var mouse=new Vector2(x,y);
                foreach(var kind in new[]{EventType.MouseDown,EventType.MouseUp,EventType.Repaint})
                {
                    if(extraPanel?.Name=="CustomerPage" && typeof(Workshop).GetField("sheet",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w).ToString()!="Customer")break;
                    if(extraPanel?.Name=="SettingsPanel" && typeof(Workshop).GetField("draft",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==null)break;
                    Snap(null,Page.Store,Ware.Hammer,1280,720,kind,mouse);
                }
            }
            void Verify(bool ok,string step)
            {
                if(!ok)throw new Exception("Book click failed "+step+" k "+EditorGUIUtility.pixelsPerPoint+" active "+GUIUtility.hotControl);
                File.AppendAllText("Logs/WorkshopChecks.txt","click "+step+" OK\n");
            }
            w.Warp(new Vector3(0,.03f,-2.65f),0,12);
            var pack=w.Ores.Bag;
            pack.Restore(0,0,0,false);
            pack.Pack(new Parcel(Ware.Iron,2430));
            pack.Pack(new Parcel(Ware.Copper,2010));
            pack.Pack(new Parcel(Ware.Iron,1500));
            w.Mine.durability[1]=0;
            w.Mine.active=0;
            w.OpenLedger(true);
            w.Browse(Page.Catalog,Ware.Hammer);
            Click(1060,118);
            Verify((Page)typeof(Workshop).GetField("page",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==Page.Mining,"open mining");
            Snap("Mining",Page.Mining,Ware.Iron);
            Snap("Mining1080",Page.Mining,Ware.Iron,1920,1080);
            Click(208,285);
            Verify(w.Mine.active==1,"equip spare");
            long before=money.Balance;
            Click(211,356);
            Verify(w.Mine.Life==18 && money.Balance==before-6,"repair spare");
            Click(1032,435);
            Verify(pack.Cargo.Peek(Ware.Iron).grams==1965 && pack.Cargo.Peek(Ware.Iron,1).grams==1965,"blend");
            Click(520,339);
            Click(875,437);
            Verify(pack.Cargo.items[0].ore==Ware.Copper,"prioritize");
            int was=book.Count(Ware.Copper);
            Click(1045,575);
            Verify(book.Count(Ware.Copper)==was+1 && pack.Copper==0 && book.Valid(),"transfer");
            Click(711,183);
            Snap("OreStore",Page.Mining,Ware.Iron);
            Click(867,530);
            Verify(pack.Weight==9000 && book.Valid(),"withdraw");
            Click(231,538);
            Verify(!w.AtlasOpen && w.LedgerOpen &&
                (int)typeof(Workshop).GetField("headingIndex",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==3,
                "set waypoint");
            w.OpenLedger(false);
#if !CADIA_NO_ADMIN
            const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
            object Field(string name)=>typeof(Workshop).GetField(name,hidden).GetValue(w);
            object Act(string name,params object[] values)=>typeof(Workshop).GetMethod(name,hidden).Invoke(w,values);
            void PageView(string method)=>extraPanel=typeof(Workshop).GetMethod(method,hidden);
            void ClosePage()
            {
                extraPanel=null;
                Act("ShowSheet",Enum.Parse(Field("sheet").GetType(),"None"));
            }
            var clock=w.GetComponent<PrototypeHud>().Clock;
            clock.Restore(720);
            worldPanel=true;
            Click(630,515); // Enter the isolated admin session.
            Click(935,208);
            Verify((int)typeof(Workshop).GetField("adminTab",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==3,"world simulation tab");
            Snap("WorldTalks",Page.Store,Ware.Iron);
            Click(550,249);
            Verify(Field("sheet").ToString()=="Council","open pass explanation");
            PageView("CouncilPage");
            Snap("AdminHelp",Page.Store,Ware.Iron);
            Click(338,560);
            Verify(Field("sheet").ToString()=="Admin" && clock.Events.Relations.Pending,"return without simulation");
            extraPanel=null;
            Click(326,443);
            Verify(clock.Events.Pass.Trust==-60 && !clock.Events.Pass.Blocked,"mediate");
            Click(518,443);
            Verify(clock.Events.Pass.Remaining==2880,"launch new dispute");
            Click(301,499);
            Click(301,499);
            Verify(clock.Events.Pass.Blocked && clock.Events.Pass.Remaining==7*1440,"two daily jumps start embargo");
            Click(300,499);
            Snap("WorldEmbargo",Page.Store,Ware.Iron,1920,1080);
            Click(716,499);
            Verify((int)typeof(Workshop).GetField("eventOffset",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==1,"read previous event");
            Click(970,499);
            Click(432,499);
            Verify(clock.Events.Pass.Phase==EventPhase.Cooldown,"seven day jump");
            Click(570,499);
            Verify(clock.Events.Pass.Phase==EventPhase.Waiting,"thirty day jump");
            Click(537,395);
            Verify(!clock.Events.Pass.Permit,"toggle permit");
            Click(257,395);
            Verify(clock.Events.Pass.Trust==-85,"lower trust");
            Click(942,585);
            Verify(clock.Elapsed==720 && clock.Events.History.Count==1 && clock.Events.Pass.Permit,"return to normal timeline");
            social=true;
            Snap("Social",Page.Store,Ware.Iron);
            Click(951,140);
            Click(572,141);
            Verify((Party)typeof(Workshop).GetField("trustSource",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==Party.Ravencroft,"reverse trust");
            Click(560,449);
            Verify(clock.Events.Relations.Pending,"no mediation without delivery");
            clock.Events.Relations.RecordHunter();
            Click(560,449);
            Verify(clock.Events.Relations.Pending && Field("sheet").ToString()=="Council","preview before committing");
            PageView("CouncilPage");
            Snap("Council",Page.Store,Ware.Iron);
            Click(339,560);
            Verify(clock.Events.Relations.Pending && Field("sheet").ToString()=="Relations","back preserves decision");
            extraPanel=null;
            Click(560,449);
            PageView("CouncilPage");
            Click(905,563);
            ClosePage();
            Verify(clock.Events.Pass.Trust==-60 && !clock.Events.Relations.Pending,"normal mediation");
            Snap("SocialAccord",Page.Store,Ware.Iron,1920,1080);
            Click(944,516);
            Verify((int)typeof(Workshop).GetField("trustOffset",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==1,"older trust change");
            clock.Restore(720);
            Click(565,356);
            PageView("CouncilPage");
            Click(905,563);
            ClosePage();
            Verify(clock.Events.Relations.Preview(2) && !clock.Events.Relations.Pending,"garrison unlocks early castle order");
            social=worldPanel=false;
            w.OpenLedger(true);
            Snap("Forecast",Page.Requests,Ledger.Request(clock.Day,2));
            w.OpenLedger(false);
            clock.Restore(720);
            worldPanel=true;
            PageView("Title");
            w.AimForPreview();
            Snap("Main072",Page.Store,Ware.Iron);
            Click(161,591);
            Verify(Field("draft")!=null && Time.timeScale==0,"open settings via title");
            PageView("SettingsPanel");
            Snap("Keys072",Page.Store,Ware.Iron);
            Click(521,247);
            Verify((int)Field("listening")==0,"listen for first movement binding");
            Act("CaptureBinding",KeyCode.S);
            Verify((int)Field("listening")==0 && ((CadiaOptions)Field("draft")).keys[0]==KeyCode.W,"block movement collision");
            Snap("Conflict072",Page.Store,Ware.Iron);
            Act("CaptureBinding",KeyCode.UpArrow);
            Verify(((CadiaOptions)Field("draft")).keys[0]==KeyCode.UpArrow,"bind forward to arrow");
            Click(1051,199);
            Verify((int)Field("keyPage")==1,"second key page");
            Click(1051,199);
            Verify((int)Field("keyPage")==2,"third key page");
            Click(521,247);
            Act("CaptureBinding",KeyCode.Escape);
            Verify((int)Field("listening")==-1,"escape cancels key capture");
            Click(520,140);
            Click(703,290);
            Click(1050,222);
            Verify(((CadiaOptions)Field("draft")).invert && ((CadiaOptions)Field("draft")).sensitivity==105,"mouse invert and sensitivity");
            Snap("Camera072",Page.Store,Ware.Iron,1920,1080);
            Click(738,138);
            Click(1050,435);
            Verify(((CadiaOptions)Field("draft")).fps==30,"FPS selector");
            Snap("Display072",Page.Store,Ware.Iron);
            Click(990,141);
            Click(514,217);
            Verify(((CadiaOptions)Field("draft")).master==95,"master volume");
            Snap("Sound072",Page.Store,Ware.Iron);
            Click(773,626);
            Verify(Field("draft")==null && Mathf.Approximately(AudioListener.volume,1) && Time.timeScale==1,"discard changes restores audio and time");
            Act("SetMenu",true);
            PageView("Records");
            Snap("Pause072",Page.Store,Ware.Iron);
            Click(790,146);
            Verify(Field("draft")!=null,"open settings from pause menu");
            PageView("SettingsPanel");
            Click(273,624);
            Verify(((CadiaOptions)Field("draft")).Valid(),"restore factory settings");
            Click(744,628);
            Verify(Field("draft")==null && Time.timeScale==0,"return to paused game");
            Act("SetMenu",false);
            void Turn(float x,float y)=>Click(43.45f+x*720f/1009,y*720f/1009);
            void Read(string sheet)
            {
                Act("ShowSheet",Enum.Parse(Field("sheet").GetType(),sheet));
                PageView("Folio");
            }
            Read("Dispatches");
            Snap("NoNews072",Page.Store,Ware.Iron);
            clock.Events.Relations.RecordDelivery(0);
            Snap("Order072",Page.Store,Ware.Iron);
            Turn(970,763);
            Verify(clock.Events.News.Reports[0].Decision>0,"send original receipt");
            clock.Advance(240);
            Verify(clock.Events.Relations.Value(Party.Aldren,Party.Smith)==12,"arrival affects correct house");
            Snap("Receipt072",Page.Store,Ware.Iron,1920,1080);
            clock.Restore(720);
            clock.Advance(2*2880+240);
            Snap("Rumor072",Page.Store,Ware.Iron);
            Turn(970,763);
            clock.Advance(180);
            Verify(clock.Events.News.Reports[0].Corrected,"resolve unverified rumor");
            Snap("Cleared072",Page.Store,Ware.Iron);
            clock.Restore(720);
            clock.Events.Relations.RecordDelivery(2);
            Turn(1230,763);
            Verify(clock.Events.News.Reports.Count==2 && clock.Events.News.Reports[1].Kind==NewsKind.Secret,"covert copy via news panel");
            Snap("Secret072",Page.Store,Ware.Iron);
            clock.Restore(720);
            Act("StartTale");
            PageView("Letter");
            Snap("Arrival",Page.Store,Ware.Iron);
            Click(830,572);
            Verify(Field("sheet").ToString()=="None","read father's letter");
            w.Warp(w.BuyerPosition+Vector3.left*1.1f,90,0);
            Verify((bool)Act("UseAction") && Field("sheet").ToString()=="Hunter","speak with Eren");
            PageView("Dialogue");
            Snap("Eren",Page.Store,Ware.Iron);
            Click(233,462);
            Verify((int)Field("erenTopic")==1,"kingdom background");
            Snap("Kingdom",Page.Store,Ware.Iron);
            Click(238,418);
            Click(230,515);
            Verify((int)Field("erenTopic")==2,"current road dispatch");
            Snap("Dispatch",Page.Store,Ware.Iron);
            Click(236,418);
            Click(217,410);
            Verify((int)typeof(Workshop).GetProperty("Chapter",hidden).GetValue(w)==2,"bag after first job");
            Act("OpenCity");
            PageView("Folio");
            Snap("Guide",Page.Store,Ware.Iron);
            Turn(464,436);
            Verify((int)Field("guideIndex")==1,"recognise miner banner");
            Turn(973,766);
            Verify((bool)typeof(Workshop).GetProperty("SeekingGuild",hidden).GetValue(w),"follow standard");
            Act("OpenCity");
            Verify((int)Field("guideIndex")==1,"return to tracked standard");
            ClosePage();
            var town=(WorkshopArt)Field("room");
            var inside=w.Position;
            void OutsideTalk(int id,Vector3 dir)
            {
                w.Warp(town.MemberPoint(id)+dir*2.1f+Vector3.up*.04f,Quaternion.LookRotation(-dir).eulerAngles.y,5);
                town.TimeOfDay(1440,true,false);
                w.PrepareValleyShot();
                Act("MeetMember",id);
                Act("UpdateTools");
                PageView("MemberPage");
            }
            void BackInside()
            {
                w.Warp(inside,0,12);
                town.TimeOfDay(clock.Elapsed,false,false);
                Act("UpdateTools");
            }
            OutsideTalk(Guilds.FirstHost,Vector3.right);
            Verify((bool)typeof(Workshop).GetProperty("SeekingGuild",hidden).GetValue(w),"other introductions keep target");
            PageView("MemberPage");
            Snap("Rauf",Page.Store,Ware.Iron);
            Click(814,454);
            Verify(Field("question").ToString()=="History","ask Rauf about history");
            Click(1080,454);
            Verify(Field("question").ToString()=="Plan","ask Rauf about hopes");
            Click(814,504);
            Verify(Field("question").ToString()=="Friend" && (int)Field("referral")==9,"Rauf introduces Kaya");
            Snap("RaufBag",Page.Store,Ware.Iron);
            Click(802,392);
            Verify((int)Field("referral")!=9,"continue to another acquaintance");
            Click(1080,504);
            Verify(Field("question").ToString()=="Guild","guild advice is still accessible");
            Snap("RaufLonca",Page.Store,Ware.Iron);
            Click(831,626);
            Verify(Field("sheet").ToString()=="City","view learned guild");
            BackInside();
            PageView("Folio");
            Snap("Known",Page.Store,Ware.Iron);
            Read("Relations");
            Snap("Haneler",Page.Store,Ware.Iron);
            Read("StoryBook");
            Snap("Hikaye",Page.Store,Ware.Iron);
            Read("Press");
            Snap("IlkIlan",Page.Store,Ware.Iron);
            clock.Advance(120);
            ClosePage();
            Act("ReadPost");
            PageView("Folio");
            Snap("Sabah",Page.Store,Ware.Iron);
            Turn(165,832);
            Verify(Field("sheet").ToString()=="Journal","copy lead into private journal");
            Snap("Gunluk",Page.Store,Ware.Iron,1920,1080);
            var position=(int)Field("leaf");
            Verify(position==Math.Max(0,((System.Collections.IList)Field("lines")).Count-3),"latest page contains both newspaper notes");
            Turn(372,764);
            Verify((int)Field("leaf")<position,"turn back in diary");
            Turn(692,764);
            Verify((int)Field("leaf")==position,"turn forward in diary");
            var notes=(System.Collections.IList)Field("lines");
            int copied=notes.Count;
            Turn(173,973);
            Turn(165,832);
            Verify(Field("sheet").ToString()=="Journal" && copied==notes.Count,"read clipping without duplicate notes");
            Turn(1240,764);
            Verify((bool)Field("writing"),"activate quill");
            typeof(Workshop).GetField("draftNote",hidden).SetValue(w,"İlk notum. Şehirde bir anlaşmazlık var.");
            Turn(1235,765);
            Verify(!(bool)Field("writing") && Field("draftNote").ToString().StartsWith("İlk"),"save Turkish handwriting");
            Turn(1281,974);
            Verify(Field("sheet").ToString()=="News","open chronicles tab");
            Snap("Kronikler",Page.Store,Ware.Iron);
            Turn(980,478);
            Verify((Deed)Field("offer")==Deed.Garrison && clock.Events.Relations.Pending,"preview before committing");
            Snap("Karar",Page.Store,Ware.Iron);
            Turn(971,758);
            Verify((Deed)Field("offer")==Deed.None && clock.Events.Relations.Pending,"cancel without decision");
            Turn(980,548);
            Turn(1214,764);
            Verify(!clock.Events.Relations.Pending && !clock.Events.Pass.Blocked,"seal on agreed toll");
            Read("Press");
            Verify(((Gazette)Field("edition")).Head.Contains("kavgası"),"issued news survives a sealed decision");
            clock.Advance(2880);
            ClosePage();
            Act("ReadPost");
            PageView("Folio");
            Verify(((Gazette)Field("edition")).Head.Contains("kabul etti"),"next issue contains the decision");
            Snap("ErtesiSabah",Page.Store,Ware.Iron);
            clock.Restore(720);
            clock.Advance(5880);
            ClosePage();
            Act("ReadPost");
            PageView("Folio");
            Snap("Arbede",Page.Store,Ware.Iron);
            var unattended=(Gazette)Field("edition");
            Verify(unattended.Day==3 && unattended.Local.Extra==6 && clock.Events.Pass.Blocked,"unattended city, simultaneous events");
            ClosePage();
            OutsideTalk(10,Vector3.left);
            Click(815,554);
            Verify(Field("question").ToString()=="Bridge" && (string)Field("answer")==Workshop.LoadTown()[10].lines[2],"Cem hears the public rumor");
            Click(1088,554);
            Verify(Field("question").ToString()=="Quay","independent dockside news");
            Snap("Cem",Page.Store,Ware.Iron);
            Click(967,391);
            Verify(Field("question").ToString()=="Local" && ((string)Field("answer")).Contains("6 gümüş"),"Cem quotes the live supplement");
            ClosePage();
            OutsideTalk(25,Vector3.forward);
            Click(815,554);
            Verify(((string)Field("caption")).Contains("tanık"),"Narin gives a first-hand account");
            Snap("Narin",Page.Store,Ware.Iron);
            ClosePage();
            OutsideTalk(9,Vector3.right);
            Click(942,625);
            Verify((bool)Field("workTalk") && !clock.Personal[9].order.Open,"preview Kaya without making a promise");
            Snap("KayaIs",Page.Store,Ware.Iron);
            Click(790,535);
            Verify((bool)Field("quoting") && !clock.Personal[9].order.Open,"gift requires confirmation");
            Click(810,624);
            Verify(!(bool)Field("quoting") && clock.Personal[9].trust==0,"changing terms is free");
            Click(925,477);
            Click(925,555);
            Verify(clock.Personal[9].order.Open && clock.Personal[9].order.payment==80,"agree to make a pick");
            Snap("KayaSoz",Page.Store,Ware.Iron);
            ClosePage();
            OutsideTalk(23,Vector3.forward);
            Click(949,620);
            Click(777,535);
            Click(924,555);
            Verify(clock.Personal[23].order.amount==2 && clock.Personal[23].order.payment==0,"two bars promised as a gift");
            ClosePage();
            Act("Grant",Ware.Pick,1);
            var oldFunds=money.Balance;
            int startPicks=w.Book.Count(Ware.Pick);
            w.OpenLedger(true);
            worldPanel=false;
            Click(783,64);
            Verify((bool)Field("promisesOpen"),"promises inside B");
            Click(1001,563);
            Verify(clock.Personal[9].order.Open && money.Balance==oldFunds,"no remote delivery");
            w.OpenLedger(false);
            BackInside();
            w.OpenLedger(true);
            Click(781,66);
            Snap("Sozler",Page.Store,Ware.Iron);
            Click(614,563);
            Verify(!(bool)Field("promisesOpen") && (Ware)Field("focus")==Ware.Pick,"promise opens exact recipe");
            Click(775,66);
            Click(1000,565);
            Verify(!clock.Personal[9].order.Open && clock.Personal[9].kept==1 && clock.Personal[23].order.Open &&
                money.Balance==oldFunds+80 && w.Book.Count(Ware.Pick)==startPicks-1,"paid promise consumes one pick");
            Snap("KayaTeslim",Page.Store,Ware.Iron);
            w.OpenLedger(false);
            worldPanel=true;
            OutsideTalk(9,Vector3.right);
            Verify(((string)Field("answer")).Contains("Sözünü tuttun"),"Kaya remembers delivery on return");
            Snap("KayaHatira",Page.Store,Ware.Iron);
            ClosePage();
            OutsideTalk(10,Vector3.left);
            Click(946,621);
            Click(1068,535);
            Snap("CemFiyat",Page.Store,Ware.Iron);
            Click(892,555);
            Verify(!clock.Personal[10].order.Open && clock.Personal[10].refused==1 &&
                   clock.Personal[10].trust<0 && clock.Personal[9].trust>0 && clock.Personal[23].order.Open,
                   "Cem refuses double without resetting peers");
            ClosePage();
            OutsideTalk(8,Vector3.right);
            Click(936,623);
            Click(795,631);
            ClosePage();
            OutsideTalk(8,Vector3.right);
            Verify((string)Field("caption")=="Yarım kalan konuşma" && clock.Personal[8].trust==0,"Rauf remembers a question, no promise or penalty");
            Click(815,554);
            Verify(Field("question").ToString()=="Bridge","personal greeting still permits bridge discussion");
            Click(1088,554);
            Verify(Field("question").ToString()=="Quay","personal greeting still permits dockside discussion");
            ClosePage();
            var raufSpot=town.MemberPoint(8);
            var walkingSpot=town.MemberPoint(0);
            town.TimeOfDay(1440,true,false);
            w.Warp(raufSpot+Vector3.forward*210f,0,0);
            w.PrepareValleyShot();
            Verify(!town.MemberPresent(8) && town.Meetable(raufSpot,Vector3.forward)==-1,
                "remote market sleeps and cannot be addressed");
            Verify((walkingSpot-town.MemberPoint(0)).sqrMagnitude<.001f,"distant route remains addressable at the same tick");
            w.Warp(raufSpot+Vector3.right*2f,270,5);
            w.PrepareValleyShot();
            Verify(town.MemberPresent(8),"market wakes on the first frame after a warp");
            // Try real, unobstructed player-height interaction rays, including non-hosts.
            for(int id=0;id<town.MemberCount;id++)
            {
                var target=town.MemberPoint(id);
                bool found=false;
                for(int i=0;i<16 && !found;i++)
                {
                    var feet=target+Quaternion.Euler(0,i*22.5f,0)*Vector3.forward*1.55f;
                    var eye=feet+Vector3.up*1.65f;
                    if(Physics.CheckCapsule(feet+Vector3.up*.42f,feet+Vector3.up*1.44f,.31f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                    found=town.Meetable(eye,(target+Vector3.up*1.37f-eye).normalized)==id;
                }
                Verify(found,"clear talking position for "+Guilds.Name(id));
            }
            BackInside();
            clock.Restore(720);
            Act("MeetMember",Guilds.FirstHost+1);
            Verify(!(bool)typeof(Workshop).GetProperty("SeekingGuild",hidden).GetValue(w),"meet target clears tracking");
            ClosePage();
            w.Ores.Bag.Restore(0,0,0,false);
            w.Ores.Bag.Pack(new Parcel(Ware.Copper,2010));
            Verify((bool)Act("UseAction") && Field("sheet").ToString()=="Hunter" && w.Ores.Bag.Copper==1,"talk without selling copper");
            PageView("Dialogue");
            long beforeCopper=money.Balance;
            Click(253,621);
            Verify(w.Ores.Bag.Copper==0 && money.Balance==beforeCopper+12,"explicit copper sale");
            ClosePage();
            Act("ShowSheet",Enum.Parse(Field("sheet").GetType(),"Hunter"));
            PageView("Dialogue");
            Click(253,621);
            Verify((int)Field("erenTopic")==3,"Eren teaches how to open for visitors");
            ClosePage();
            // Walk in, read the sign, meet a stranger, then speak to a resident.
            clock.Restore(1200);
            w.SetMode(false);
            void LookAt(Vector3 feet,Vector3 point)
            {
                w.Warp(feet,0,0);
                cam.transform.LookAt(point);
                Act("Capture",true);
            }
            Vector3 inDoor=new Vector3(.13f,.025f,-2.48f);
            LookAt(new Vector3(.3f,.025f,-1.65f),town.BoardPoint(false));
            Verify((bool)Act("UseAction") && clock.Shop.open,"wooden sign opens store");
            Act("ShopFrame");
            void Scene(string name)
            {
                var texture=RenderTexture.GetTemporary(1280,720,24);
                var frame=new Texture2D(1280,720,TextureFormat.RGB24,false);
                cam.targetTexture=texture;cam.Render();RenderTexture.active=texture;
                frame.ReadPixels(new Rect(0,0,1280,720),0,0);frame.Apply();
                File.WriteAllBytes("Logs/Book"+name+".png",frame.EncodeToPNG());
                cam.targetTexture=null;RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(texture);UnityEngine.Object.Destroy(frame);
            }
            Scene("Tabela");
            var visitors=clock.Shop;
            var visit=new ShopGuest{local=-1,appearance=1,wanted=Ware.Dagger,units=1,budget=84,arrived=592,call=606,depart=625};
            visitors.guests[0]=visit;
            visitors.next=623;
            Act("ShopFrame");
            void TalkTo(int slot)
            {
                var customer=town.GuestPosition(slot);
                var stand=slot==0?new Vector3(-1.52f,.025f,-.65f):slot==1?new Vector3(1.48f,.025f,-.54f):new Vector3(.69f,.025f,1.47f);
                LookAt(customer+stand,customer+Vector3.up*1.38f);
                Verify((bool)Act("UseAction") && Field("sheet").ToString()=="Customer","greet in shop "+slot);
                PageView("CustomerPage");
            }
            TalkTo(0);
            Snap("Visitor",Page.Store,Ware.Iron);
            Click(820,570);
            Verify(visitors.guests[0].delayed && visitors.guests[0].depart==640 && Field("sheet").ToString()=="None","extend patience from conversation");
            TalkTo(0);
            Click(1080,570);
            Verify(visitors.guests[0].served && visitors.guests[0].depart==600,"bid farewell to a stranger");
            clock.Advance(8);
            var shelfLedger=w.Book;
            shelfLedger.stock[(int)Ware.Dagger]=1;
            Verify(shelfLedger.Move(Ware.Dagger,true),"stock the sales shelf");
            long purseBefore=money.Balance;
            int remainingStock=shelfLedger.Offered(Ware.Dagger);
            int salePrice=CityCalendar.Price(clock.Events.Minute,Ware.Dagger,false);
            visit.budget=1;
            visitors.guests[0]=visit;
            Act("ShopFrame");
            TalkTo(0);
            Verify(!(bool)Act("ServeTraveller") && money.Balance==purseBefore && shelfLedger.Offered(Ware.Dagger)==remainingStock,"unaffordable item stays on shelf");
            ClosePage();
            visitors.guests[0].budget=salePrice;
            TalkTo(0);
            Snap("RaftanSatis",Page.Store,Ware.Dagger);
            Click(934,513);
            Verify(visitors.guests[0].served && !(bool)Act("ServeTraveller") && money.Balance==purseBefore+salePrice &&
                shelfLedger.Offered(Ware.Dagger)==remainingStock-1,"explicit traveller sale pays once");
            clock.Advance(8);
            visit.local=9;visit.wanted=Ware.Pick;
            var offer=clock.Personal.Offer(Workshop.LoadTown()[visit.local],clock.Events);
            visit.budget=offer.payment;
            visitors.guests[1]=visit;
            var escort=visit;
            escort.local=-1;escort.appearance=5;escort.wanted=Ware.Round;
            visitors.guests[2]=escort;
            var scout=escort;
            scout.appearance=0;scout.wanted=Ware.Dagger;
            visitors.guests[0]=scout;
            Act("ShopFrame");
            LookAt(new Vector3(2.55f,.025f,2.32f),new Vector3(0,1.08f,-1.28f));
            Scene("Dukkan");
            TalkTo(2);
            ClosePage();
            TalkTo(1);
            Snap("Resident",Page.Store,Ware.Iron);
            Click(934,513);
            Verify(Field("sheet").ToString()=="Member" && (int)Field("speaker")==9,"visitor opens the right personal order");
            ClosePage();
            LookAt(inDoor,Vector3.back*3.6f+Vector3.up*1.6f);
            Verify(!w.Travel() && Field("sheet").ToString()=="Closing","exit asks about customers");
            PageView("ClosingPage");
            Snap("Closing",Page.Store,Ware.Iron);
            Click(793,431);
            Verify(clock.Shop.open && clock.Shop.Count==3 && !w.Outside,"cancel keeps all three visitors");
            w.Travel();
            Click(531,432);
            Verify(w.Outside && !clock.Shop.open && clock.Shop.Count==0,"confirm closes and exits");
            Act("ShopFrame");
            LookAt(Cadia.Start,town.BoardPoint(true));
            Scene("DisTabela");
            ClosePage();
#endif
        }
        finally {cam.targetTexture=null;RenderTexture.active=old;Event.current=ev;}
    }
}
