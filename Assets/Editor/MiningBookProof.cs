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
                    GUI.BeginGroup(new Rect(-mouse.x,-mouse.y,width/scale,height/scale));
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
            var clock=w.GetComponent<PrototypeHud>().Clock;
            clock.Restore(720);
            worldPanel=true;
            Click(630,515); // Enter the isolated admin session.
            Click(935,208);
            Verify((int)typeof(Workshop).GetField("adminTab",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==3,"world simulation tab");
            Snap("WorldTalks",Page.Store,Ware.Iron);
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
            Verify(clock.Events.Pass.Trust==-60 && !clock.Events.Relations.Pending,"normal mediation");
            Snap("SocialAccord",Page.Store,Ware.Iron,1920,1080);
            Click(944,516);
            Verify((int)typeof(Workshop).GetField("trustOffset",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==1,"older trust change");
            clock.Restore(720);
            Click(565,356);
            Verify(clock.Events.Relations.Preview(2) && !clock.Events.Relations.Pending,"garrison unlocks early castle order");
            social=worldPanel=false;
            w.OpenLedger(true);
            Snap("Forecast",Page.Requests,Ledger.Request(clock.Day,2));
            w.OpenLedger(false);
            clock.Restore(720);
            const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
            object Field(string name)=>typeof(Workshop).GetField(name,hidden).GetValue(w);
            object Act(string name,params object[] values)=>typeof(Workshop).GetMethod(name,hidden).Invoke(w,values);
            void PageView(string method)=>extraPanel=typeof(Workshop).GetMethod(method,hidden);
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
            PageView("NewsPanel");
            Snap("NoNews072",Page.Store,Ware.Iron);
            clock.Events.Relations.RecordDelivery(0);
            Snap("Order072",Page.Store,Ware.Iron);
            Click(555,599);
            Verify(clock.Events.News.Reports[0].Decision>0,"send original receipt");
            clock.Advance(240);
            Verify(clock.Events.Relations.Value(Party.Aldren,Party.Smith)==12,"arrival affects correct house");
            Snap("Receipt072",Page.Store,Ware.Iron,1920,1080);
            clock.Restore(720);
            clock.Advance(2*2880+240);
            Snap("Rumor072",Page.Store,Ware.Iron);
            Click(600,598);
            clock.Advance(180);
            Verify(clock.Events.News.Reports[0].Corrected,"resolve unverified rumor");
            Snap("Cleared072",Page.Store,Ware.Iron);
            clock.Restore(720);
            clock.Events.Relations.RecordDelivery(2);
            Click(993,596);
            Verify(clock.Events.News.Reports.Count==2 && clock.Events.News.Reports[1].Kind==NewsKind.Secret,"covert copy via news panel");
            Snap("Secret072",Page.Store,Ware.Iron);
            clock.Restore(720);
#endif
        }
        finally {cam.targetTexture=null;RenderTexture.active=old;Event.current=ev;}
    }
}
