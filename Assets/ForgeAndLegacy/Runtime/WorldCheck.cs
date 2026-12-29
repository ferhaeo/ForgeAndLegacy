#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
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
                Expect(Application.version=="0.7.0","build version");
                EnableTools();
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
                int total=clock.Events.History.Count;
                Expect(Load(slot) && clock.Events.History.Count==total,"reload has no extra effects");
                data.world.entries[0].parent=1;
                File.WriteAllText(Slot(slot),JsonUtility.ToJson(data));
                Expect(Load(slot) && clock.Events.Pass.Remaining==4*1440,"bad journal recovers backup");
                data.version=4;
                data.world=null;
                File.WriteAllText(Slot(slot),JsonUtility.ToJson(data));
                Expect(Load(slot) && clock.Events.History.Count==1 && clock.Events.Pass.Remaining==2*1440,"v4 migration at saved minute");
                hud.Purse.Credit(1000);
                Grant(Ware.LongSword,1);
                ExitTools();
                Expect(!admin && original==clock.Elapsed && before==JsonUtility.ToJson(clock.Events.Capture()),"admin rollback restores clock and journal");
                Expect(hud.Purse.Balance==balance && Book.Count(Ware.LongSword)==stock,"rollback restores money and items");
                Expect(Save(slot) && Load(slot) && before==JsonUtility.ToJson(clock.Events.Capture()),"normal round trip");
                Expect(Slot("quick").Contains("Chronicles"),"old slots preserved");
                Debug.Log("CADIA WORLD CHECK PASS");
                Application.Quit(0);
            }
            catch(Exception ex){Debug.LogException(ex);Application.Quit(1);}
        }
    }
}
#endif
