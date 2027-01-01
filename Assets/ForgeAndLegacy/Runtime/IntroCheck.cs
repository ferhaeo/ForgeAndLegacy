#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        IEnumerator CheckIntro(string output)
        {
            bool success=true;
            void Verify(bool pass,string label)
            {
                success&=pass;
                File.AppendAllText(Path.Combine(output,"IntroChecks.txt"),label+(pass?" OK":" FAILED")+"\n");
            }
            File.WriteAllText(Path.Combine(output,"IntroChecks.txt"),"");
            StartTale();
            Verify(Chapter==1 && sheet==Sheet.Letter,"New arrival");
            ShowSheet(Sheet.None);
            Warp(BuyerPosition+Vector3.left*1.1f,90,0);
            Verify(UseAction() && sheet==Sheet.Hunter && !tale.accepted,"Talk before accepting");
            AcceptJob();
            Verify(Chapter==2 && tale.accepted,"Bag lesson follows meeting");
            StoryLedger();
            Verify(Chapter==3 && LedgerOpen && Ores.FirstStock(Position,out var iron,out bool bar) && !bar && iron.z<0,"Stock direction after bag");
            OpenLedger(false);
#if CADIA_FIRST_DAY
            Verify(Slot("auto").Contains("Cadia-IlkGun"),"Separate preview saves");
#endif
            hud.Clock.Restore(1440);
            Verify(room.MemberCount==Guilds.People,"Citizen count "+room.MemberCount);
            for(int i=0;i<Guilds.Count;i++)
            {
                int id=Guilds.FirstHost+i;
                var place=room.MemberPoint(id);
                var dir=i<2?Vector3.right:i<4?Vector3.left:Vector3.back;
                float angle=Quaternion.LookRotation(-dir).eulerAngles.y;
                Warp(place+dir*4.4f+Vector3.Cross(Vector3.up,dir)*.49f+Vector3.up*.05f,angle,-4);
                Capture(true);
                PrepareValleyShot();
                yield return new WaitForSecondsRealtime(.45f);
                CaptureFrame(Path.Combine(output,"Sancak"+i+".png"));
                Warp(place+dir*2.05f+Vector3.up*.04f,angle,5);
                PrepareValleyShot();
                yield return null;
                int near=ContactNow();
                Verify(near==id && room.MemberPresent(id),"Host "+id+" near "+near+" at "+place);
                float lens=view.fieldOfView;
                var look=view.transform.rotation;
                Verify(near==id && UseAction() && sheet==Sheet.Member && Guilds.Met(tale.introductions,i),"Introduction "+i);
                Verify(answer==roster[id].lines[0] && Time.timeScale==0,"First line "+id);
                if(i==0)
                {
                    yield return null;
                    CaptureFrame(Path.Combine(output,"PortraitRauf.png"));
                    Ask(Question.History);
                    Ask(Question.History);
                    Ask(Question.Plan);
                    Verify(tale.notes.FindAll(m=>m.key=="past8").Count==1,"No duplicate backstory");
                    Ask(Question.Friend);
                    FollowMember();
                    Verify(tale.contacts.follow==10 && Save("test") && Load("test") && tale.contacts.follow==10,"Restore directed meeting");
                    MeetMember(23);
                    Verify(tale.contacts.follow==10,"Wrong miner does not cancel Kaya");
                }
                ShowSheet(Sheet.None);
                if(i>0)Verify(Mathf.Abs(view.fieldOfView-lens)<.01f && Quaternion.Angle(look,view.transform.rotation)<.1f,"Restored view "+id);
                if(i==1)Verify(!SeekingGuild && tale.contacts.follow==0,"Found Kaya");
            }
            Verify(Guilds.Known(tale.introductions)==Guilds.Count,"Known groups");
            OpenCity();
            guideIndex=1;
            TrackGuild();
            var identity=GameIdentity.Current;
            Verify(identity==Resources.Load<GameIdentity>(GameIdentity.ResourceName) && identity.Problem()==null,"Identity resource loaded");
            var miners=identity.miners;
            var display=miners.title;
            var shortName=miners.shortName;
            var original=identity.firstLine;
            var sign=miners.sign;
            hud.Clock.Events.Relations.RecordHunter();
            int trust=hud.Clock.Events.Relations.Value(Party.Adventurers,Party.Smith);
            Verify(SeekingGuild && Save("test"),"Save guide");
            tale.tracking=tale.introductions=0;
            try
            {
                identity.firstLine="Test";
                miners.title="Deneme Loncası";
                miners.shortName="";
                miners.sign="Deneme sancağı";
                Verify(Load("test") && tale.tracking==2 && Guilds.Known(tale.introductions)==5,"Restore guide after rename");
                Verify(GameIdentity.NameFor(Party.Miners)==miners.title && Lesson().Item2.Contains(miners.sign),"Current title and sign after load");
                Verify(hud.Clock.Events.Relations.Value(Party.Adventurers,Party.Smith)==trust && Chapter==3,"Trust and chapter after rename");
            }
            finally
            {
                identity.firstLine=original;
                miners.title=display;
                miners.shortName=shortName;
                miners.sign=sign;
            }
            hud.Clock.Restore(838);
            var post=room.PostPoint;
            Warp(new Vector3(post.x,17.07f,post.z+2f),180,3);
            Capture(true);
            PrepareValleyShot();
            yield return new WaitForSecondsRealtime(.45f);
            CaptureFrame(Path.Combine(output,"BosPano.png"));
            Verify(LookingAtPost && !room.PaperVisible && LatestIssue==0,"Blank board 06.59 "+post+" eye "+view.transform.position);
            Verify(UseAction() && sheet==Sheet.None && tale.lastIssue==0,"No preview of future issue");
            hud.Clock.Advance(2);
            yield return null;
            CaptureFrame(Path.Combine(output,"Pano.png"));
            Verify(room.PaperVisible && LookingAtPost && UseAction() && sheet==Sheet.Press && edition.Day==1 && Time.timeScale==0,"Read posted paper at 07.00");
            ShowSheet(Sheet.Journal);
            draftNote="Şafakta öğrendim. Çınar, İlya ve Kül.";
            EndWriting(true);
            ShowSheet(Sheet.None);
            Verify(Save("test"),"Save personal journal");
            tale.notes.Clear();tale.lastIssue=0;
            Verify(Load("test") && tale.lastIssue==1 && tale.notes.Exists(m=>m.key=="own" && m.text.Contains("Şafakta")),"Reload Turkish personal writing");
            hud.Clock.Advance(2880);
            ShowSheet(Sheet.Press);
            Verify(edition?.Day==1 && LatestIssue==2,"Unread news cannot be seen remotely");
            ShowSheet(Sheet.None);
            Warp(Cadia.Start,180,4);
            Capture(true);
            yield return null;
            Verify(!LookingAtPost && Door,"Door not intercepted by paper");
            ReadPost();
            Verify(edition.Day==2 && edition.Local.Title.Contains("tartı"),"Next paper after visiting board");
            ShowSheet(Sheet.Journal);
            Verify(openDay==2 && draftNote=="" && lines.Count==0,"Town news not in private diary by default");
            ReadDay(1);
            Verify(draftNote.StartsWith("Şafakta"),"Keep handwritten notes across days");
            draftNote="Vazgeç";
            EndWriting(false);
            Verify(draftNote.StartsWith("Şafakta"),"Discard a partial edit");
            ShowSheet(Sheet.None);
            MeetMember(8);
            Verify(answer==roster[8].again && (tale.contacts.wishes&(1<<8))!=0,"Return greeting and memories");
            ShowSheet(Sheet.None);
            for(int i=0;i<Guilds.People;i++)
            {
                MeetMember(i);
                Ask(Question.History);
                Ask(Question.Plan);
                Ask(Question.Friend);
                Verify(answer.Length>0 && referral!=i && roster[i].name==Guilds.Name(i),"Profile and introduction "+i);
            }
            ShowSheet(Sheet.None);
            int all=(1<<Guilds.People)-1;
            Verify(Save("test") && Load("test") && tale.contacts.met==all && tale.contacts.stories==all &&
                tale.contacts.wishes==all,"All 28 personal histories round trip");
            var v8=SnapshotNow();
            v8.version=8;
            v8.people=null;
            File.WriteAllText(Slot("test"),JsonUtility.ToJson(v8));
            Verify(Load("test") && tale.contacts.met==all && personal[9].trust==0 &&
                !personal[9].order.Open && personal[9].recent.Count==0,"v8 contacts kept, personal state starts empty");
            MeetMember(9);
            DiscussWork();
            ChooseTerms(Terms.Gift);
            ConfirmWork();
            ShowSheet(Sheet.None);
            long expires=personal[9].order.due;
            Verify(Save("test") && Load("test") && personal[9].order.Open && personal[9].order.payment==0 &&
                personal[9].order.due==expires,"restore a sealed gift with deadline");
            hud.Clock.Advance((expires-minuteNow)*2);
            Verify(personal[9].order.Open && Save("test") && Load("test"),"deadline still open at the promised minute");
            hud.Clock.Advance(2);
            Verify(!personal[9].order.Open && personal[9].missed==1 && personal[9].trust<0 && personal[8].trust==0,
                "late gift affects Kaya only");
            Verify(Save("test") && Load("test") && personal[9].missed==1 && personal[9].past.Count==1 &&
                personal[9].Last.what==Impression.Missed,"missed deadline round trip without second penalty");
            MeetMember(9);
            Verify(answer.Contains("Vardiya"),"Kaya reacts to broken promise");
            ShowSheet(Sheet.None);
            MeetMember(8);
            DiscussWork();ChooseTerms(Terms.Standard);ConfirmWork();
            ShowSheet(Sheet.None);
            var insideForDelivery=new Vector3(0,.03f,-2.65f);
            Warp(insideForDelivery,0,0);
            Grant(Ware.Hammer,1);
            long beforeMoney=hud.Purse.Balance;
            int price=personal[8].order.payment;
            Verify(price>0 && SendOrder(8) && !SendOrder(8) && Save("test") && Load("test") &&
                hud.Purse.Balance==beforeMoney+price && personal[8].kept==1 && !SendOrder(8),
                "workshop pays once through repeated load");
            Verify(Save("test"),"personal backup");
            var invalid=SnapshotNow();
            invalid.people[8].trust=120;
            File.WriteAllText(Slot("test"),JsonUtility.ToJson(invalid));
            Verify(Load("test") && personal[8].trust<100 && personal[8].kept==1,"invalid memory falls back to healthy backup");
            hud.Clock.Restore(3720);
            // Real v7 shape with journal notes but no separate contacts.
            var old=SnapshotNow();
            old.version=7;
            old.story.notes.RemoveAll(m=>m.key!="meet8");
            string seven=System.Text.RegularExpressions.Regex.Replace(JsonUtility.ToJson(old),@"""contacts""\s*:\s*\{[^}]*\},","");
            File.WriteAllText(Slot("test"),seven);
            Verify(!seven.Contains("\"contacts\"") && Load("test") && tale.contacts.met==1<<8 && tale.contacts.stories==0 &&
                   tale.contacts.wishes==0,"Migrate only known v7 meetings");
            // An early v7 save has no notes or lastIssue fields.
            var legacy=JsonUtility.ToJson(SnapshotNow()).Replace("\"version\":10,","\"version\":7,");
            int start=legacy.IndexOf("\"story\":",System.StringComparison.Ordinal);
            int end=legacy.IndexOf("},\"world\":",start,System.StringComparison.Ordinal);
            Verify(start>=0 && end>start,"Locate v7 story");
            if(end>start)
            {
                legacy=legacy.Substring(0,start)+"\"story\":{\"started\":true,\"accepted\":true,\"opened\":true"+legacy.Substring(end);
                File.WriteAllText(Slot("test"),legacy);
                Verify(Load("test") && tale.lastIssue==0 && tale.notes.Count==0 && tale.accepted && hud.Clock.Day==2,"Load v7 without diary fields");
            }
            var previousShop=SnapshotNow();
            previousShop.version=9;
            previousShop.visitors=null;
            File.WriteAllText(Slot("test"),JsonUtility.ToJson(previousShop));
            Verify(Load("test") && !shop.open && shop.Count==0,"v9 migration starts with empty closed shop");
            hud.Clock.Restore(1200);
            SetMode(false);
            Warp(new Vector3(.28f,.025f,-1.62f),150,3);
            view.transform.LookAt(room.BoardPoint(false));
            Capture(true);
            Verify(AtShopSign && UseAction() && shop.open,"sign opens workshop indoors");
            yield return null;
            CaptureFrame(Path.Combine(output,"Tabela.png"));
            hud.Clock.Advance((shop.next-minuteNow+4)*2);
            ShopFrame();
            int aisle=System.Array.FindIndex(shop.guests,g=>g.Present);
            Verify(shop.Count==1 && shop.guests[aisle].Phase(minuteNow)==VisitStage.Browsing,"guest walks to sales rack");
            if(shop.Count==1)
            {
                var targetGuest=room.GuestPosition(aisle);
                Warp(targetGuest+(aisle==0?new Vector3(-1.51f,.025f,-.62f):aisle==1?new Vector3(1.51f,.025f,-.53f):new Vector3(.69f,.025f,1.47f)),67,9);
                view.transform.LookAt(targetGuest+Vector3.up*1.35f);
                Verify(CustomerInView()==aisle && UseAction() && sheet==Sheet.Customer && Time.timeScale==0,"meet a visible guest");
                yield return null;
                CaptureFrame(Path.Combine(output,"Ziyaret.png"));
                ShowSheet(Sheet.None);
                shop.Extend(aisle,minuteNow);
                var expectedShop=JsonUtility.ToJson(shop);
                Verify(Save("test") && Load("test") && JsonUtility.ToJson(shop)==expectedShop && shop.ring==-1 && shop.callout==-1,"restore current shopper and exact patience without bell");
                Verify(Save("test"),"visitor backup");
                var broken=SnapshotNow();
                broken.visitors.guests[(aisle+1)%3]=broken.visitors.guests[aisle];
                File.WriteAllText(Slot("test"),JsonUtility.ToJson(broken));
                Verify(Load("test") && shop.Count==1 && shop.guests[aisle].delayed,"duplicate visitor rejected and backup recovered");
                Warp(new Vector3(-3.84f,.025f,-2.06f),0,0);
                Verify(!TakeBreak() && !Resting && shop.open,"no sleeping through an active customer");
                Warp(new Vector3(0,.025f,-2.6f),180,0);
                Verify(!Travel() && sheet==Sheet.Closing && !Outside,"door offers a choice");
                ShowSheet(Sheet.None);
                Verify(shop.open && shop.Count==1,"cancel leaves customer in place");
                Travel();
                CloseForDay();
                Verify(Outside && !shop.open && shop.Count==0,"farewell and exit");
            }
            Warp(Cadia.Start,180,0);
            view.transform.LookAt(room.BoardPoint(true));
            Capture(true);
            Verify(AtShopSign && UseAction() && shop.open && shop.away,"sign opens from street");
            Warp(new Vector3(post.x,17.07f,post.z+2f),180,3);
            hud.Clock.Advance(240);
            Verify(LookingAtPost && !AtShopSign && shop.open && shop.Count==0,"newspaper remains readable without unattended visitors");
            Warp(Cadia.Start,180,0);
            Verify(Travel() && !Outside && shop.open && !shop.away,"return to staffed shop");
            Warp(Gallery.Origin(0)+new Vector3(.45f,.06f,1.58f),0,8);
            Verify(Underground==0 && !shop.open && shop.Count==0,"gallery travel closes shop");
            Warp(Cadia.Start,180,0);
            shop.Open(minuteNow);
            Warp(Cadia.Start+Vector3.forward*15,0,0);
            Verify(!shop.open && shop.Count==0,"leaving the street closes shop");
            Debug.Log("CADIA INTRO CHECK "+success);
            Application.Quit(success?0:1);
        }
    }
}
#endif
