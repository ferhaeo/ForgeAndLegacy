using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        public static TownRoster LoadTown()
        {
            var data=Resources.Load<TextAsset>("Cadia/Townspeople");
            if(!data)throw new System.IO.FileNotFoundException("Cadia/Townspeople");
            var book=JsonUtility.FromJson<TownRoster>(data.text);
            book.Index();
            return book;
        }

        enum Question { Hello, History, Plan, Bridge, Quay, Local, Friend, Guild }
        TownRoster roster;
        Question question;
        int friendAt,referral;
        string answer,caption,description,aside,referralName;
        StreetTopic bridgeTopic;
        bool fightToday;
        internal bool Talking=>sheet==Sheet.Member || sheet==Sheet.Customer;
        void BeginTalk(bool first)
        {
            workTalk=quoting=false;
            var person=roster[speaker];
            description=person.job+"    ·    "+person.age+" yaşında";
            var world=hud.Clock.Events;
            var city=CityCalendar.ForIssue(CityCalendar.IssueAt(world.Minute));
            var news=world.News.Town;
            fightToday=city.Story==MarketStory.QuayFight;
            bridgeTopic=news.Bridge(speaker,world.Pass.Blocked);
            aside=news.Aside(speaker,city,bridgeTopic);
            friendAt=0;
            question=Question.Hello;
            caption=first?"İlk karşılaşma":"Yeniden karşılaştınız";
            answer=first?person.Say(StreetTopic.Greeting):person.again;
            // Give a returning visitor news without suppressing the second, concurrent topic.
            if(!first)
            {
                var state=personal[speaker];
                if(state.order.Open)
                {
                    caption="Verdiğin söz";
                    answer="Hani bana söz vermiştin. Yetiştirebilecek misin?";
                }
                else if(state.HasHistory)
                {
                    caption="Son karşılaşmanız";
                    answer=Recollection(state);
                }
                else if(state.RecentlyAsked(minuteNow))
                {
                    // The current city and bridge topics remain available on their own buttons.
                    caption="Yarım kalan konuşma";
                    answer="Geçen konuştuğumuz işi mi düşünüyorsun? "+person.work.want;
                }
                else if(bridgeTopic!=StreetTopic.Greeting)Ask(Question.Bridge);
                else if(fightToday)Ask(Question.Quay);
                else if(aside!=null)Ask(Question.Local);
            }
        }
        void Ask(Question next)
        {
            var p=roster[speaker];
            var contacts=tale.contacts;
            int bit=1<<speaker;
            question=next;
            switch(next)
            {
                case Question.History:
                    caption="Geçmişi";
                    answer=p.story;
                    if((contacts.stories&bit)==0)
                        Remember(p.name+" anlattı. “"+answer+"”","past"+speaker);
                    contacts.stories|=bit;
                    break;
                case Question.Plan:
                    caption="Dileği";
                    answer=p.wish;
                    if((contacts.wishes&bit)==0)
                        Remember(p.name+" bugün bana şöyle dedi. “"+answer+"”","wish"+speaker);
                    contacts.wishes|=bit;
                    break;
                case Question.Bridge:
                    caption=bridgeTopic==StreetTopic.Corrected?"Halka ulaşan düzeltme":speaker==25?"Köprüden bir tanık":"Meydanda bir söylenti";
                    answer=p.Say(bridgeTopic);
                    break;
                case Question.Quay:
                    caption="İskeledeki arbede";
                    answer=p.Say(StreetTopic.Quay);
                    break;
                case Question.Local:
                    caption="Kendi ağzından";
                    answer=aside;
                    break;
                case Question.Friend:
                    var tie=roster.FriendsOf(speaker)[friendAt];
                    referral=tie.Other(speaker);
                    referralName=Guilds.Name(referral);
                    caption=referralName+"    ·    "+tie.kind;
                    answer=tie.Quote(speaker);
                    break;
                case Question.Guild:
                    var h=Guilds.Get(p.g);
                    var banner=GameIdentity.Current.Group(p.g);
                    caption=banner.sign;
                    answer=Hint(h.duty+" "+h.help+" "+h.advice);
                    break;
                default:
                    caption="Tezgâh başında";
                    answer=p.Say(StreetTopic.Greeting);
                    break;
            }
        }
        void FollowMember()
        {
            seekPost=false;
            tale.contacts.follow=referral+1;
            tale.tracking=Guilds.Of(referral)+1;
            headingIndex=1;
            Remember(roster[speaker].name+", "+referralName+" hakkında konuştu. “"+answer+"”","link"+speaker+"-"+referral);
            ShowSheet(Sheet.None);
            Tell("Pusulada işaretledin    ·    "+referralName);
        }

        static readonly Color dialogueGround=new(.074f,.059f,.046f,.972f);
        static readonly Color dialogueShade=new(.042f,.026f,.013f,.24f);
        void MemberPage(float width,float height)
        {
            var p=roster[speaker];
            var banner=GameIdentity.Current.Group(p.g);
            float x=width-610,y=height/2-313,left=x+29;
            Panel(0,0,width,height,new Color(.018f,.012f,.006f,.13f));
            Panel(x-6,y+7,580,627,dialogueShade);
            Panel(x,y,574,626,dialogueGround);
            Panel(x,y,574,2,gold);
            Panel(x+8,y+9,558,1,rule);
            Panel(x+8,y+616,558,1,rule);
            Panel(x+8,y+9,1,608,rule);
            Panel(x+565,y+9,1,608,rule);
            GUI.DrawTexture(new Rect(x+31,y+30,78,98),room.Crest(p.g));
            Fit(x+132,y+22,404,28,banner.title.ToUpper(GameIdentity.Turkish),gold,16,Face.Book);
            Fit(x+130,y+47,408,58,p.name,linen,43,Face.Menu);
            Fit(x+132,y+104,409,26,description,muted,19);
            Panel(left,y+150,516,1,rule);
            Gem(x+287,y+150,7,gold);
            if(workTalk){WorkDialogue(left,y);return;}
            Fit(left,y+166,516,29,caption,gold,19,Face.Book,Center);
            Fit(left+9,y+201,498,120,answer,linen,question==Question.Guild?19:24,Face.Prose,Center);
            if(question==Question.Friend)
            {
                if(Press(left,y+332,218,39,"Başka kim var?",false,roster.FriendsOf(speaker).Count>1))
                {
                    friendAt=(friendAt+1)%roster.FriendsOf(speaker).Count;
                    Ask(Question.Friend);
                }
                if(Press(left+228,y+332,288,39,"Pusulada bul    ·    "+referralName,true)){FollowMember();return;}
            }
            else if(question==Question.Guild)
            {
                if(Press(left,y+332,516,39,Guilds.Get(p.g).action,true)){GuildAction();return;}
            }
            else if(question==Question.History || question==Question.Plan)
                Fit(left,y+331,516,39,"Bu sözleri günlüğüme yazdım.",muted,24,Face.Hand,Center);
            else if(aside!=null)
            {
                if(Press(left,y+332,516,39,"Sen ne düşünüyorsun?",question==Question.Local))Ask(Question.Local);
            }
            else Fit(left,y+331,516,39,"Ne sormak istersin?",muted,24,Face.Hand,Center);

            bool Option(int col,int row,Question q,string label)=>
                Press(left+col*262,y+389+row*50,254,43,label,question==q);
            if(Option(0,0,Question.History,"Hikâyeni anlatır mısın?"))Ask(Question.History);
            if(Option(1,0,Question.Plan,"Aklında ne var?"))Ask(Question.Plan);
            if(Option(0,1,Question.Friend,"Kimi tanıyorsun?"))Ask(Question.Friend);
            if(Option(1,1,Question.Guild,p.g==3?"Göreviniz ne?":"Loncanız ne yapar?"))Ask(Question.Guild);
            bool bridge=bridgeTopic!=StreetTopic.Greeting;
            if(bridge && Option(0,2,Question.Bridge,bridgeTopic==StreetTopic.Corrected?"Demir bulundu mu?":"Köprüde ne oldu?"))Ask(Question.Bridge);
            if(fightToday && Option(1,2,Question.Quay,"İskelede kavga mı çıktı?"))Ask(Question.Quay);
            if(!bridge && !fightToday)
                Fit(left,y+489,516,43,"Sancak    ·    "+banner.sign,muted,18,Face.Prose,Center);
            Panel(left,y+547,516,1,rule);
            if(Press(left,y+559,148,40,"Loncalar    L")){ShowSheet(Sheet.City);return;}
            var resident=personal[speaker];
            if(Press(left+156,y+559,197,40,resident.order.Open?"Verdiğim söz":resident.CanAsk(minuteNow)?"İşin var mı?":"Bir eksiğin var mı?",true))
                {DiscussWork();return;}
            if(Press(left+361,y+559,155,40,"Hoşça kal    Esc"))ShowSheet(Sheet.None);
        }
    }

    public sealed partial class WorkshopArt
    {
        Transform talkingTo;
        Quaternion beforeTalk,previousFacing;
        float previousLens;

        public void FrameTalk(Camera cam,int id)=>FramePerson(cam,townfolk[id].root);
        void FramePerson(Camera cam,Transform t)
        {
            var gap=cam.transform.position-t.position;
            gap.y=0;
            if(gap.sqrMagnitude<.42f*.42f || gap.sqrMagnitude>12)return;
            talkingTo=t;
            previousFacing=t.rotation;
            beforeTalk=cam.transform.rotation;
            previousLens=cam.fieldOfView;
            t.rotation=Quaternion.LookRotation(gap);
            Vector3 focus=t.position+Vector3.up*(1.37f*t.localScale.y)-cam.transform.position;
            float half=Mathf.Clamp(.68f/focus.magnitude,.235f,.88f);
            cam.fieldOfView=2*Mathf.Atan(half)*Mathf.Rad2Deg;
            float angle=Mathf.Atan(half*.46f*cam.aspect)*Mathf.Rad2Deg;
            cam.transform.rotation=Quaternion.LookRotation(focus)*Quaternion.Euler(0,angle,0);
        }
        public void EndTalk(Camera cam)
        {
            if(talkingTo==null)return;
            talkingTo.rotation=previousFacing;
            cam.fieldOfView=previousLens;
            cam.transform.rotation=beforeTalk;
            talkingTo=null;
        }
    }
}
