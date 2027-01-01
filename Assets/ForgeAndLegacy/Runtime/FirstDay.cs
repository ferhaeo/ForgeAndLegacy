using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        int speaker=-1,guideIndex,erenTopic;
        int townTarget=-1;
        bool CanAskEren=>!Outside && Buyer && Journey.stage==Stage.Empty;
        int ContactNow()
        {
            if(!Outside || Isometric || Underground>=0 || Door || Hitched || !captured || flying)return -1;
            return room.Meetable(view.transform.position,view.transform.forward);
        }
        bool UseAction()
        {
            if(UseShop())return true;
            if(LookingAtPost){ReadPost();return true;}
            int id=ContactNow();
            if(id>=0)
            {
                MeetMember(id);
                return true;
            }
            if(CanAskEren)
            {
                ShowSheet(Sheet.Hunter);
                return true;
            }
            return Interact();
        }
        void MeetMember(int id)
        {
            bool first=tale.contacts.Meet(id);
            speaker=id;
            guideIndex=Guilds.Of(id);
            var known=GameIdentity.Current.Group(guideIndex);
            if(first)Remember(Guilds.Name(id)+" ile tanıştım. "+roster[id].job+". "+known.sign+" sancağını taşıyanlar "+known.title+" üyeleri.", "meet"+id);
            tale.introductions|=1<<guideIndex;
            if(tale.tracking==guideIndex+1 && (tale.contacts.follow==0 || tale.contacts.follow==id+1))
                tale.tracking=tale.contacts.follow=0;
            BeginTalk(first);
            personal.Hear(id,false,minuteNow);
            ShowSheet(Sheet.Member);
            if(Outside && room.MemberPresent(id))room.FrameTalk(view,id);
            else if(!Outside && guestSlot>=0)room.FrameGuest(view,guestSlot);
        }
        void OpenCity()
        {
            if(SeekingGuild)guideIndex=tale.tracking-1;
            else if(Guilds.Known(tale.introductions)<Guilds.Count)
            {
                guideIndex=0;
                while(Guilds.Met(tale.introductions,guideIndex))guideIndex++;
            }
            ShowSheet(Sheet.City);
        }
        bool SeekingGuild=>tale.tracking>0 && tale.tracking<=Guilds.Count;
        void TrackGuild()
        {
            seekPost=false;
            tale.contacts.follow=0;
            tale.tracking=guideIndex+1;
            headingIndex=1;
            ShowSheet(Sheet.None);
            Tell(Outside?"Pazar yönünü takip et. Meydanda sancağı ara.":"Kapıya git. R ile çık, Pazar yönünü takip et.");
        }
        void MemberHint(float w,float h)
        {
            if(townTarget<0)return;
            int guild=Guilds.Of(townTarget);
            float x=w/2-181,y=h/2+39;
            Panel(x,y,362,66,ink);
            GUI.DrawTexture(new Rect(x+11,y+7,41,51),room.Crest(guild));
            Label(x+67,y+5,230,Guilds.Name(townTarget),linen,19,Face.Book);
            Label(x+291,y+5,62,CadiaOptions.KeyName(Bound(KeyCode.R)),gold,18,Face.Hud,Center);
            Label(x+67,y+34,283,GameIdentity.Current.Group(guild).title,gold,16,Face.Prose);
        }
        void GuildAction()
        {
            int guild=Guilds.Of(speaker);
            ShowSheet(Sheet.None);
            if(guild==3)OpenNews();
            else if(guild==1 || guild==4)
            {
                tale.tracking=tale.contacts.follow=0;
                seekPost=false;
                headingIndex=guild==1?3:0;
                Tell("Yeni hedef    /    "+Cadia.Names[headingIndex]);
            }
            else
            {
                Browse(guild==0?Page.Plan:Page.Requests,guild==0?Ware.LongSword:Ledger.Request(hud.Clock.Day,0));
                OpenLedger(true);
            }
        }
    }
}
