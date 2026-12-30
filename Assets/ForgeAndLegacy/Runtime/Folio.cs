using UnityEngine;
using System;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        [Serializable] sealed class Memo
        {
            public long minute;
            public string text,key;
        }

        static readonly Sheet[] sections={Sheet.Press,Sheet.Journal,Sheet.StoryBook,Sheet.Relations,Sheet.City,Sheet.News};
        static readonly string[] tabs={"Sabah ilanı","Günlüğüm","Hikâyem","Haneler","Loncalar","Kronikler"};
        static readonly Color pen=new(.18f,.09f,.044f),redInk=new(.45f,.113f,.052f),brownInk=new(.34f,.163f,.07f);
        static readonly Color stroke=new(.39f,.19f,.098f,.59f),cream=new(1,.906f,.753f);
        const float Lx=301,Rx=887,Pw=490;
        Texture2D frontPage,spread,cuts;
        GUIStyle quill,bookFont;
        int family,leaf;
        long openDay;
        bool writing,focusQuill;
        string draftNote="";
        Vector2 scrollQuill;
        readonly List<Memo> lines=new();
        readonly List<long> dates=new();
        static bool IsBook(Sheet s)=>s==Sheet.Dispatches || Array.IndexOf(sections,s)>=0;
        void RestoreJournal()
        {
            tale.notes??=new List<Memo>();
            tale.contacts??=new TownContacts();
            // 0.7.3 already recorded meetings in the journal. Keep them without fabricating stories.
            if(tale.contacts.met==0)
                foreach(var m in tale.notes)
                    if(m?.key!=null && m.key.StartsWith("meet",StringComparison.Ordinal) &&
                        int.TryParse(m.key.Substring(4),out int id) && (uint)id<Guilds.People)tale.contacts.Meet(id);
            tale.contacts.Normalize(tale.tracking);
            tale.notes.RemoveAll(m=>m==null || m.minute<0 || string.IsNullOrEmpty(m.text));
            edition=null;writing=seekPost=focusQuill=false;
            lines.Clear();dates.Clear();openDay=0;
        }
        void Remember(string words,string key=null)
        {
            tale.notes??=new List<Memo>();
            if(!string.IsNullOrEmpty(key) && tale.notes.Exists(m=>m.key==key))return;
            var now=hud.Clock.Events.Minute;
            if(tale.notes.Count>0 && tale.notes[^1].minute==now && tale.notes[^1].text==words && string.IsNullOrEmpty(key))return;
            tale.notes.Add(new Memo{minute=now,text=words,key=key});
        }
        void EnterFolio(Sheet next)
        {
            writing=focusQuill=false;
            if(next==Sheet.Journal)ReadDay(hud.Clock.Day);
            if(next==Sheet.News)offer=Deed.None;
            if(next==Sheet.Dispatches){newsOffset=0;seenRevision=hud.Clock.Events.News.Revision;}
            if(next==Sheet.Press || next==Sheet.News)
            {
                long day=tale.lastIssue;
                edition=day>0 && day<=LatestIssue?new Gazette(hud.Clock.Events,day):null;
            }
        }
        void ReadDay(long day)
        {
            openDay=day;lines.Clear();dates.Clear();
            var available=new SortedSet<long>{hud.Clock.Day};
            draftNote="";scrollQuill=Vector2.zero;
            foreach(var line in tale.notes)
            {
                long d=line.minute/1440+1;
                if(d>hud.Clock.Day)continue;
                available.Add(d);
                if(d!=day)continue;
                if(line.key=="own")draftNote=line.text;
                else lines.Add(line);
            }
            dates.AddRange(available);
            // Fill the most recent page first so a headline and its notice stay together.
            leaf=Math.Max(0,lines.Count-3);
        }
        void EndWriting(bool save)
        {
            writing=focusQuill=false;
            if(save)
            {
                tale.notes.RemoveAll(m=>m.key=="own" && 1+m.minute/1440==openDay);
                if(!string.IsNullOrWhiteSpace(draftNote))
                    tale.notes.Add(new Memo{key="own",text=draftNote,minute=(openDay-1)*1440});
            }
            ReadDay(openDay);
            if(save && !Testing && !Save("auto"))Tell("Not defterde. Diske yazılamadı, F1 ile tekrar kaydet.");
        }

        void Fit(float x,float y,float width,float height,string text,Color color,int size=24,Face face=Face.Prose,TextAnchor anchor=TextAnchor.MiddleLeft,bool wrap=true)
        {
            if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(text))return;
            bookFont??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),richText=false,clipping=TextClipping.Clip};
            bookFont.alignment=anchor;
            bookFont.wordWrap=wrap;
            bookFont.normal.textColor=color;
            bookFont.font=styles[(int)face].font;
            measure.text=text;
            bookFont.fontSize=size;
            while(bookFont.fontSize>14 && (bookFont.CalcHeight(measure,width)>height+1 || (!wrap && bookFont.CalcSize(measure).x>width)))bookFont.fontSize--;
            GUI.Label(new Rect(x,y,width,height),measure,bookFont);
        }
        bool PaperButton(float x,float y,float width,string title,bool centered=false,float height=55)
        {
            Rect box=new Rect(x,y,width,height);
            bool hover=box.Contains(Event.current.mousePosition);
            if(hover)Panel(x,y+4,width,height-8,new Color(.46f,.16f,.05f,.105f));
            Fit(x+3,y,width-6,height,Hint(title),redInk,25,Face.Book,centered?Center:TextAnchor.MiddleLeft,false);
            Panel(x+3,y+height-7,width-6,hover?2:1,hover?redInk:stroke);
            return GUI.Button(box,GUIContent.none,GUIStyle.none);
        }
        void Heading(float x,string heading,string title)
        {
            Fit(x,97,Pw,39,heading.ToUpper(GameIdentity.Turkish),brownInk,21,Face.Hud,TextAnchor.MiddleLeft,false);
            Panel(x,140,Pw,1.5f,stroke);Gem(x+Pw-5,140,5,redInk);
            if(title!=null)Fit(x,150,Pw,83,title,pen,54,Face.Logo,TextAnchor.MiddleLeft,false);
        }
        void Entry(float x,float y,string title,string text,float height=123)
        {
            Panel(x,y+6,3,height-12,redInk);
            Fit(x+19,y,Pw-23,32,title.ToUpper(GameIdentity.Turkish),redInk,21,Face.Hud,TextAnchor.MiddleLeft,false);
            Fit(x+19,y+33,Pw-23,height-39,text,pen,24,Face.Prose,TextAnchor.UpperLeft);
        }
        void Art(int n,float mid,float y,float width)
        {
            if(cuts)GUI.DrawTextureWithTexCoords(new Rect(mid-width/2,y,width,width/1.5f),cuts,
                new Rect((n%3+.004f)/3,1-(n/3+1-.006f)/3,.992f/3,.988f/3));
        }
        void Folio(float w,float h)
        {
            var theme=GameIdentity.Current;
            if(!spread)spread=theme.openBook?theme.openBook:Resources.Load<Texture2D>("Cadia/Folio");
            if(!frontPage)frontPage=theme.newspaper?theme.newspaper:Resources.Load<Texture2D>("Cadia/MorningPost");
            if(!cuts)cuts=theme.engravings?theme.engravings:Resources.Load<Texture2D>("Cadia/Woodcuts");
            var old=GUI.matrix;
            float k=Mathf.Min(w/1672f,h/1009f);
            Panel(0,0,w,h,new Color(.046f,.032f,.026f));
            GUI.matrix=old*Matrix4x4.TRS(new Vector3((w-1672*k)/2,(h-1009*k)/2,0),Quaternion.identity,new Vector3(k,k,1));
            try
            {
                bool wall=sheet==Sheet.Press && edition!=null;
                GUI.DrawTexture(new Rect(0,0,1672,941),wall?frontPage:spread);
                if(!writing)
                {
                    Panel(0,941,1672,68,new Color(.098f,.073f,.055f));
                    Panel(0,941,1672,1.5f,stroke);
                    for(int i=0;i<sections.Length;i++)
                    {
                        float x=88+i*218;
                        var rect=new Rect(x,942,214,66);
                        bool selected=sheet==sections[i] || i==5 && sheet==Sheet.Dispatches;
                        if(selected){Panel(x+24,942,166,2,gold);Gem(x+107,945,5,gold);}
                        Fit(x,945,214,60,tabs[i],selected||rect.Contains(Event.current.mousePosition)?gold:cream,25,Face.Prose,Center);
                        if(GUI.Button(rect,GUIContent.none,GUIStyle.none))
                        {
                            if(i==4)OpenCity();
                            else if(i==5)OpenNews();
                            else ShowSheet(sections[i]);
                            return;
                        }
                    }
                    Fit(1434,945,210,60,"Kapat   Esc",cream,23,Face.Hud,Center);
                    if(GUI.Button(new Rect(1434,942,210,66),GUIContent.none,GUIStyle.none)){ShowSheet(Sheet.None);return;}
                }
                switch(sheet)
                {
                    case Sheet.Press:PaperIssue();break;
                    case Sheet.Journal:Diary();break;
                    case Sheet.StoryBook:MyStory();break;
                    case Sheet.City:Groups(true);break;
                    case Sheet.Relations:Groups(false);break;
                    case Sheet.News:Chronicles();break;
                    case Sheet.Dispatches:Letters();break;
                }
            }
            finally {GUI.matrix=old;}
        }
    }
}
