#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        void CheckNewsAndSettings(Action<bool,string> expect)
        {
            const string slot="test";
            var clock=hud.Clock;
            clock.Restore(720);
            clock.Events.Relations.RecordDelivery(0);
            var legacy=SnapshotNow();
            legacy.version=6;legacy.world.schema=2;
            File.WriteAllText(Slot(slot),JsonUtility.ToJson(legacy));
            expect(Load(slot) && clock.Events.News.Reports.Count==0 && clock.Events.Relations.DeliveredToday(0),
                "0.7.1 schema migrates without retrospective couriers");
            expect(Save(slot) && Load(slot) && clock.Events.Capture().beforeNews==2,"legacy news boundary persists");
            var eren=transform.Find("Avcı/Eren");
            expect(eren && room.HunterSees(eren.position+eren.forward*1.0f),"Eren sees a nearby exchange");
            expect(!room.HunterSees(eren.position-eren.forward) && !room.HunterSees(eren.position+eren.forward*6),"Eren cannot see behind him or beyond range");
            expect(clock.Events.Relations.RecordDelivery(2),"new castle order after migration");
            OpenNews();
            expect(sheet==Sheet.News && Time.timeScale==0 && clock.Events.News.Reports.Count==1,"P opens paused records");
            int source=clock.Events.News.Reports[0].Id;
            expect(clock.Events.News.Disclose(source,true) && !clock.Events.News.Publish(source),"private choice excludes public receipt");
            ShowSheet(Sheet.None);
            clock.Advance(88);
            expect(Save(slot) && Load(slot) && clock.Events.News.Pending==4,"restore minute before witness report");
            clock.Advance(2);
            expect(clock.Events.Relations.Value(Party.Guard,Party.Smith)==-4 &&
                clock.Events.Relations.Value(Party.Draven,Party.Smith)==74,"only informed guard acts");
            clock.Advance(90);
            expect(clock.Events.Relations.Value(Party.Draven,Party.Smith)==66,"Draven learns after guard");
            expect(Save(slot) && Load(slot) && Load(slot) && clock.Events.Relations.Value(Party.Draven,Party.Smith)==66,"secret effects applied once");
            string current=JsonUtility.ToJson(clock.Events.Capture());
            EnableTools();
            AdvanceWorld(7);
            ExitTools();
            expect(JsonUtility.ToJson(clock.Events.Capture())==current && clock.Events.News.Pending==1,"admin isolation preserves pending letter");

            var standard=new CadiaOptions();
            expect(standard.Valid() && CadiaOptions.Titles.Length==CadiaOptions.Actions.Length,"every default action has a title and unique key");
            expect(prefsSandbox && SettingsPath.StartsWith(Path.GetFullPath("Logs")),"isolated settings file");
            OpenSettings();
            expect(draft!=null && Time.timeScale==0 && !captured,"settings pause simulation and release cursor");
            expect(!draft.Rebind(0,KeyCode.S,out var why) && why.Contains("Geri") && draft.keys[0]==KeyCode.W,
                "conflicting key leaves both assignments intact");
            expect(!draft.Rebind(0,KeyCode.Escape,out _) && !draft.Rebind(0,KeyCode.Mouse0,out _),"cancel and primary click reserved");
            for(int i=0;i<CadiaOptions.Actions.Length;i++)
            {
                var key=standard.Copy();
                expect(key.Rebind(i,KeyCode.Y,out _) && key.Valid(),"rebind "+CadiaOptions.Actions[i]);
            }
            listening=0;
            CaptureBinding(KeyCode.UpArrow);
            draft.Rebind(Array.IndexOf(CadiaOptions.Actions,KeyCode.B),KeyCode.I,out _);
            draft.Rebind(Array.IndexOf(CadiaOptions.Actions,KeyCode.F1),KeyCode.F3,out _);
            draft.Rebind(Array.IndexOf(CadiaOptions.Actions,KeyCode.P),KeyCode.Y,out _);
            draft.Rebind(Array.IndexOf(CadiaOptions.Actions,KeyCode.R),KeyCode.O,out _);
            draft.Rebind(Array.IndexOf(CadiaOptions.Actions,KeyCode.E),KeyCode.Alpha1,out _);
            draft.sensitivity=150;draft.invert=true;draft.shake=0;draft.fov=83;draft.quality=1;
            draft.master=70;draft.environment=0;draft.effects=35;draft.music=0;draft.fps=75;
            SaveSettings();
            expect(draft==null && Time.timeScale==1 && Bound(KeyCode.W)==KeyCode.UpArrow && Bound(KeyCode.E)==KeyCode.Alpha1,"bound inputs apply");
            var saved=CadiaOptions.Read(SettingsPath);
            expect(saved!=null && JsonUtility.ToJson(saved)==JsonUtility.ToJson(options),"JSON round trip includes every preference");
            expect(Hint("B Defter   U İlişki   P Haber")=="I Defter   U İlişki   Y Haber" &&
                Hint("F1  Menü")=="F3  Menü" && Hint("E ile al, R ile teslim et.")=="1 ile al, O ile teslim et." &&
                Hint("WASD ile yürü").StartsWith("Yukarı ok A S D"),"HUD, menu, tutorial and movement hints follow keys");
            expect(Look(new Vector2(2,4))==new Vector2(3,-6),"inverted calibrated mouse");
            BodyCamera();
            expect(SteadyCamera && view.fieldOfView==83,"steady 83 degree view");
            Effects(0);
            expect(Mathf.Approximately(AudioListener.volume,.7f) && Mathf.Approximately(effect.volume,.35f) &&
                Mathf.Approximately(footAudio.volume,.35f) && birds.volume==0 && hearthLoop.volume==0 && score.volume==0,"independent volume settings");
            expect(Load(slot) && Bound(KeyCode.B)==KeyCode.I && view.fieldOfView==83,"game saves do not overwrite controls or FOV");
            OpenSettings();draft.master=0;ApplySound(draft);CancelSettings();
            expect(Mathf.Approximately(AudioListener.volume,.7f),"cancel sound preview");
            var invalid=saved.Copy();invalid.keys[0]=invalid.keys[1];
            expect(!invalid.Write(SettingsPath),"reject duplicate bindings on disk");
            invalid=saved.Copy();invalid.fps=-5;
            expect(!invalid.Valid(),"invalid frame limit rejected");
            invalid=saved.Copy();invalid.shake=-1;invalid.fov=199;
            expect(!invalid.Valid(),"invalid camera values rejected");
            expect(standard.Write(SettingsPath),"persist restored defaults");
            File.WriteAllText(SettingsPath,"{");
            expect(CadiaOptions.Read(SettingsPath)?.fov==83,"settings fall back to intact backup");
            expect(standard.Write(SettingsPath) && CadiaOptions.Read(SettingsPath)?.keys[0]==KeyCode.W,"repair and restore factory binding");
            ApplyOptions(standard,false);
        }

        // Opt in only with -cadiaCheck -worldCheck. Never open a user's save slots.
        IEnumerator CheckWorld(string output)
        {
            const string slot="test";
            var report=Path.Combine(output,"WorldChecks.txt");
            File.WriteAllText(report,"");
            void Expect(bool ok,string label)
            {
                File.AppendAllText(report,(ok?"OK ":"FAILED ")+label+"\n");
                if(!ok)throw new InvalidDataException(label);
            }
            Begin();
            yield return new WaitForSecondsRealtime(.4f);
            var clock=hud.Clock;
            long balance=hud.Purse.Balance;
            double original=clock.Elapsed;
            int stock=Book.Count(Ware.LongSword);
            string before=JsonUtility.ToJson(clock.Events.Capture());
            try
            {
                Expect(Application.version==Cadia.Build,"build version");
                autoTime=42;
                EnableTools();
                MeetMember(9);
                Ask(Question.History);
                DiscussWork();
                ChooseTerms(Terms.Gift);
                ConfirmWork();
                Expect(personal[9].order.Open && personal[9].order.payment==0,"admin made its own promise");
                Expect((tale.contacts.stories&(1<<9))!=0 && Slot("quick").Contains("Admin076"),"isolated test encounter");
                adminTab=3;
                ShowSheet(Sheet.Admin);
                Expect(admin && sheet==Sheet.Admin && Time.timeScale==0,"isolated admin panel");
                Expect(clock.Events.Pass.Phase==EventPhase.Decision,"initial dispute");
                Expect(clock.Events.Pass.Mediate() && !clock.Events.Pass.Blocked,"peaceful outcome");
                ChangePass(-75,true);
                Expect(clock.Events.Pass.Phase==EventPhase.Decision,"new incident");
                AdvanceWorld(1);
                Expect(clock.Events.Pass.Remaining==1440,"one day left to negotiate");
                AdvanceWorld(1);
                Expect(clock.Events.Pass.Blocked && clock.Events.Pass.Remaining==7*1440,"embargo starts");
                for(int i=0;i<3;i++)AdvanceWorld(1);
                Expect(clock.Events.Pass.Remaining==4*1440,"three days elapsed");
                Expect(clock.Events.Relations.Adjust(Party.Miners,Party.Smith,10),"independent admin trust");
                Expect(Save(slot) && Save(slot),"real JSON and backup");
            }
            catch(Exception ex){Debug.LogException(ex);Application.Quit(1);yield break;}
            yield return new WaitForSecondsRealtime(.45f);
            try
            {
                Expect(sheet==Sheet.Admin && adminTab==3 && clock.Events.Pass.Remaining==4*1440,"panel open and clock paused");
                AdvanceWorld(7);
                Expect(!clock.Events.Pass.Blocked && clock.Events.Pass.Phase==EventPhase.Cooldown,"expiry");
                AdvanceWorld(30);
                Expect(clock.Events.Pass.CanInitiate,"cooldown ends");
                ShowSheet(Sheet.None);
                Expect(Load(slot) && clock.Events.Pass.Remaining==4*1440 && clock.Events.Pass.Blocked,"four days after restore");
                var data=JsonUtility.FromJson<Snapshot>(File.ReadAllText(Slot(slot)));
                Expect(clock.Events.Relations.Value(Party.Miners,Party.Smith)==10,"admin relation survives reload");
                int total=clock.Events.History.Count;
                Expect(Load(slot) && clock.Events.History.Count==total,"reload has no extra effects");
                data.world.entries[0].parent=1;
                File.WriteAllText(Slot(slot),JsonUtility.ToJson(data));
                Expect(Load(slot) && clock.Events.Pass.Remaining==4*1440,"bad journal recovers backup");
                string spare=File.ReadAllText(Slot(slot)+".bak");
                Expect(Save(slot) && File.ReadAllText(Slot(slot)+".bak")==spare,"corrupt primary cannot replace backup");
                data.version=4;
                data.world=null;
                File.WriteAllText(Slot(slot),JsonUtility.ToJson(data));
                Expect(Load(slot) && clock.Events.History.Count==1 && clock.Events.Pass.Remaining==2*1440,"v4 migration at saved minute");
                hud.Purse.Credit(1000);
                Grant(Ware.LongSword,1);
                ExitTools();
                Expect(!personal[9].order.Open && !personal[9].HasHistory && personal[9].trust==0,"admin promise and penalty rolled back");
                Expect(tale.contacts.met==0 && tale.contacts.stories==0 && !tale.notes.Exists(m=>m.key=="past9"),"admin encounters rolled back");
                Expect(!admin && autoTime==42 && original==clock.Elapsed && before==JsonUtility.ToJson(clock.Events.Capture()),"admin rollback restores clock and journal");
                Expect(hud.Purse.Balance==balance && Book.Count(Ware.LongSword)==stock,"rollback restores money and items");
                Expect(Save(slot) && Load(slot) && before==JsonUtility.ToJson(clock.Events.Capture()),"normal round trip");
                Expect(Slot("quick").Contains("Shop") && Slot("quick",9).Contains("Promises") && Slot("quick",8).Contains("Townfolk") && Slot("quick",7).Contains("Couriers") && Slot("quick",6).Contains("Bonds") && Slot("quick",5).Contains("Chronicles"),"old slots preserved");
                Expect(clock.Events.Relations.Value(Party.Miners,Party.Smith)==0,"admin trust rolled back");
                var legacy=SnapshotNow();
                legacy.version=5;
                legacy.world.schema=1;
                legacy.world.entries[0].title="Metin değişti";
                string oldPath=Slot("quick",5);
                Directory.CreateDirectory(Path.GetDirectoryName(oldPath));
                File.WriteAllText(oldPath,JsonUtility.ToJson(legacy));
                string oldText=File.ReadAllText(oldPath);
                string path=Slot("quick");
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path,"{");
                File.WriteAllText(path+".bak","{");
                Expect(Summary("quick").Contains("Eski sürüm") && !Load("quick"),"explicit consent for old generation");
                Expect(Load("quick") && clock.Events.Pass.Latest.title!="Metin değişti","v5 timeline restored with current text");
                ShowSheet(Sheet.Relations);
                Expect(Time.timeScale==0 && !clock.Events.Relations.Decide(Deed.Accord),"paused panel, no free mediation");
                ShowSheet(Sheet.None);
                Expect(clock.Events.Relations.RecordSale() && clock.Events.Relations.Decide(Deed.Accord),"normal sale unlocks accord");
                Expect(Save("quick") && Load("quick") && File.ReadAllText(oldPath)==oldText,"migration preserves old file");
                Expect(clock.Events.Pass.Trust==-60 && clock.Events.Relations.Value(Party.Valen,Party.Smith)==50 &&
                    !clock.Events.Relations.RecordSale() && !clock.Events.Relations.Pending,"social rewards once after load");
                Expect(hud.Purse.Balance==balance,"replay never pays again");
                Expect(clock.Events.Relations.RecordDelivery(1) && !clock.Events.Relations.Preview(1),"first guard order");
                clock.Advance(2880);
                Expect(clock.Events.Relations.RecordDelivery(1) && Save(slot) && Load(slot) && clock.Events.Relations.Preview(1) &&
                    !clock.Events.Relations.Preview(0) && !clock.Events.Relations.RecordDelivery(1),"guard forecast survives reload without unlocking caravan");
                CheckNewsAndSettings(Expect);
                var display=options.Copy();
                display.quality=0;
                display.fps=60;
                ApplyOptions(display,true);
                var urp=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
                Expect(urp && urp.renderScale<standardScale && urp.shadowDistance<standardShadows && Application.targetFrameRate==60,"URP scale, shadows and FPS cap");
                ApplyOptions(new CadiaOptions(),true);
                Expect(Mathf.Approximately(urp.renderScale,standardScale) && Mathf.Approximately(urp.shadowDistance,standardShadows) &&
                    Application.targetFrameRate==-1,"restore high quality and uncap");
                OpenSettings();
                draft.width=960;draft.height=540;
                SaveSettings();
                Expect(confirmDisplay>0 && Time.timeScale==0 && CadiaOptions.Read(SettingsPath).width==1280,"preview is not committed");
            }
            catch(Exception ex){Debug.LogException(ex);Application.Quit(1);yield break;}
            float waitUntil=Time.realtimeSinceStartup+4;
            do {yield return null;} while(Time.realtimeSinceStartup<waitUntil && (Screen.width!=960 || Screen.height!=540));
            try
            {
                File.AppendAllText(report,$"DISPLAY preview {Screen.width}x{Screen.height} / {Screen.fullScreenMode} / focus {Application.isFocused} / confirmation {confirmDisplay>0}\n");
                bool previewSize=Screen.width==960 && Screen.height==540;
                confirmDisplay=Time.realtimeSinceStartup-.1f;
                SettingsInput();
                Expect(draft==null && confirmDisplay==0 && Time.timeScale==1,"expired confirmation reverts");
                Expect(previewSize,"preview at 960 by 540");
            }
            catch(Exception ex){Debug.LogException(ex);Application.Quit(1);yield break;}
            waitUntil=Time.realtimeSinceStartup+4;
            do {yield return null;} while(Time.realtimeSinceStartup<waitUntil && (Screen.width!=1280 || Screen.height!=720));
            try
            {
                File.AppendAllText(report,$"DISPLAY rollback {Screen.width}x{Screen.height} / {Screen.fullScreenMode}\n");
                Expect(Screen.width==1280 && Screen.height==720 && CadiaOptions.Read(SettingsPath).width==1280,"restore 1280 by 720");
                Debug.Log("CADIA WORLD CHECK PASS");
                Application.Quit(0);
            }
            catch(Exception ex){Debug.LogException(ex);Application.Quit(1);}
        }
    }
}
#endif
