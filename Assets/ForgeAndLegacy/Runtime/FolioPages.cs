using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        bool WallLink(float x,float width,string title)
        {
            var b=new Rect(x,806,width,58);
            Fit(x,806,width,56,Hint(title),b.Contains(Event.current.mousePosition)?Color.white:gold,26,Face.Prose,Center,false);
            Panel(x,857,width,1,gold);
            return GUI.Button(b,GUIContent.none,GUIStyle.none);
        }

        void PaperIssue()
        {
            string name=GameIdentity.Current.gazetteName;
            if(edition==null)
            {
                Heading(Lx,"Batı kapısı",name);
                Art(8,Lx+Pw/2,248,377);
                Entry(Lx,554,"Sabah yedide","Kâtip çırağı her sabah dükkânın dışına bir ilan asar. Dünün haberlerini ve bugünün duyurularını oradan okuyabilirim.",185);
                Heading(Rx,"Kâtibin notu","İlan nerede?");
                Entry(Rx,264,"Atölyenin dışında",Hint("Sokaktan dükkâna doğru bak. Kapının yanındaki ahşap panoya yaklaş ve kâğıda bakarken R tuşuna bas."),170);
                Entry(Rx,480,"Defterimdeki suret","Son okuduğum sayıyı burada saklarım. Yeni sayıyı almak için tekrar panoya uğramalıyım.",165);
                if(PaperButton(Rx,731,Pw,"Panoyu işaretle"))GuideToPost();
                return;
            }
            var g=edition;
            const float x=839,w=470,mid=x+w/2;
            Fit(x,90,w,34,"K R A L L I K   K Â T İ P L E R İ N D E N",redInk,19,Face.Hud,Center);
            Fit(x,115,w,94,name,pen,71,Face.Logo,Center,false);
            Panel(x,208,w,2,stroke);Panel(x,214,w,1,stroke);
            Fit(x,214,w,35,CityCalendar.Date(g.Day),pen,22,Face.Prose);
            Fit(x,214,w,35,"Sabah baskısı",brownInk,21,Face.Prose,Right);
            Panel(x,249,w,1,stroke);
            Art(g.Art,mid,252,234);
            Fit(x,412,w,66,g.Head,redInk,43,Face.Logo,Center,false);
            Fit(x,478,w,107,g.Body,pen,25,Face.Prose);
            Panel(x,595,w,1,stroke);Gem(mid,595,6,redInk);
            var local=g.Local;
            var bottom=g.HasLead?local.Title+"   ·   "+local.Notice:local.Extra>0?
                Catalog.Get(local.Product).Name+" için yarın sabaha dek "+local.Extra+" gümüş fazla ödenir.":
                "Kâtiplikten   ·   Bir sonraki ilan sabah çanıyla, saat yedide asılacaktır.";
            Fit(x,606,w,110,bottom,pen,24,Face.Prose);
            Fit(x,716,w,54,g.Source??"Kâtip İlya",brownInk,34,Face.Hand,Center);
            bool old=g.Day<LatestIssue;
            Panel(0,531,633,373,new Color(.055f,.029f,.018f,.78f));
            Fit(74,555,505,39,"BATI KAPISI      ·      07.00",gold,23,Face.Hud);
            Fit(74,596,505,89,old?"Önceki baskı":"Atölyenin önünde",cream,62,Face.Logo);
            Fit(74,690,505,109,old?"Panoda yeni bir sayı var. Bu, son okuduğum ilanın sureti.":"Her sabah yedide kâtibin çırağı gelir. Ben ocağı yakarken o da ilanı kapıma asar.",cream,26);
            string key="press"+g.Day;
            bool saved=tale.notes.Exists(m=>m.key==key);
            if(WallLink(74,246,saved?"Günlüğü aç":"Günlüğüme geçir"))
            {
                if(!saved)
                {
                    Remember(g.Head+" — "+(g.HasLead?g.Body:local.Notice),key);
                    if(g.HasLead)Remember(local.Title+" — "+local.Notice,key+"local");
                }
                ShowSheet(Sheet.Journal);
                if(saved)
                {
                    ReadDay(tale.notes.Find(m=>m.key==key).minute/1440+1);
                    int index=lines.FindIndex(m=>m.key==key);
                    while(leaf>index && leaf>0)leaf=Mathf.Max(0,leaf-3);
                }
            }
            if(WallLink(350,226,old?"Panoyu işaretle":"Kroniklere bak"))
            {
                if(old)GuideToPost();else OpenNews();
            }
        }

        void Diary()
        {
            Heading(Lx,"Ustanın günlüğü",CityCalendar.Date(openDay));
            Art(1,Lx+Pw/2,221,210);
            if(lines.Count==0)Fit(Lx,389,Pw,184,"Henüz yazacak bir hatıram yok. Bugün kimlerle tanışacağım acaba?",pen,37,Face.Hand);
            int pageLength=leaf==0 && lines.Count%3!=0?lines.Count%3:3;
            for(int i=0;i<pageLength && leaf+i<lines.Count;i++)
            {
                var m=lines[leaf+i];
                string source=m.key?.StartsWith("press")==true?"İlandan aldığım not":
                    m.key?.StartsWith("meet")==true?"Meydanda tanıştım":
                    m.key?.StartsWith("road")==true || m.key=="kingdom"?"Eren’den öğrendim":
                    m.key=="job"?"İlk siparişim":m.key=="dagger"?"İlk kazancım":"Hatırımda kalan";
                Entry(Lx,366+121*i,$"{m.minute/60%24:00}.{m.minute%60:00}   ·   "+source,m.text,119);
            }
            int d=dates.IndexOf(openDay);
            if(!writing)
            {
                if((leaf>0 || d>0) && PaperButton(Lx,738,200,leaf>0?"Önceki sayfa":"Önceki gün"))
                {
                    if(leaf>0)leaf=Mathf.Max(0,leaf-3);else ReadDay(dates[d-1]);
                    return;
                }
                if((leaf+pageLength<lines.Count || d+1<dates.Count) && PaperButton(Lx+270,738,220,leaf+pageLength<lines.Count?"Sonraki sayfa":"Sonraki gün",true))
                {
                    if(leaf+pageLength<lines.Count)leaf+=pageLength;else {ReadDay(dates[d+1]);leaf=0;}
                    return;
                }
            }
            Heading(Rx,"Kendi elimle","Aklımda kalanlar");
            for(int i=0;i<10;i++)Panel(Rx,280+i*43,Pw,1,new Color(.39f,.19f,.098f,.25f));
            if(quill==null)
            {
                quill=new GUIStyle(GUI.skin.label){font=styles[(int)Face.Hand].font,fontSize=33,wordWrap=true,
                    richText=false,alignment=TextAnchor.UpperLeft,padding=new RectOffset(3,3,0,0)};
                quill.normal.textColor=quill.focused.textColor=quill.hover.textColor=quill.active.textColor=pen;
            }
            float height=Mathf.Max(432,quill.CalcHeight(new GUIContent(draftNote+" "),Pw-24)+42);
            scrollQuill=GUI.BeginScrollView(new Rect(Rx,239,Pw,435),scrollQuill,new Rect(0,0,Pw-23,height));
            if(writing)
            {
                GUI.SetNextControlName("inkwell");
                draftNote=GUI.TextArea(new Rect(0,0,Pw-24,height),draftNote,1800,quill);
                if(focusQuill && Event.current.type==EventType.Repaint){GUI.FocusControl("inkwell");focusQuill=false;}
            }
            else GUI.Label(new Rect(0,0,Pw-24,height),draftNote.Length==0?"Bugün neyi unutmamalıyım?":draftNote,quill);
            GUI.EndScrollView();
            Fit(Rx,681,Pw,48,writing?(draftNote.Length>=1800?"Sayfa doldu.":"Esc ile değişikliklerden vazgeçebilirim."):"Bu sayfayı yalnız ben okuyabilirim.",brownInk,21,Face.Hud);
            if(writing)
            {
                if(PaperButton(Rx,738,170,"Vazgeç"))EndWriting(false);
                else if(PaperButton(Rx+226,738,264,"Notumu sakla",true))EndWriting(true);
            }
            else if(PaperButton(Rx,738,194,"Hikâyeme dön"))ShowSheet(Sheet.StoryBook);
            else if(PaperButton(Rx+228,738,262,draftNote.Length==0?"Not yaz":"Notumu düzenle",true))writing=focusQuill=true;
        }

        void MyStory()
        {
            Heading(Lx,"Babamdan kalanlar",GameIdentity.Current.chapterTitle);
            Art(tale.payment>0?5:3,Lx+Pw/2,240,288);
            Fit(Lx,452,Pw,225,Story?"Cenazeye yetişemedim. Babamdan bana bir dükkân, bir defter ve verdiğim sözün arkasında durmamı isteyen bir mektup kaldı. İlk uzun kılıcımı satabilirsem bu ocağı yaşatabilirim.":"Cadia’da kendi ocağımın ustasıyım. İster madene inerim, ister sipariş alırım. Bir haneye söz vermek zorunda değilim.",pen,31,Face.Hand);
            if(Story && PaperButton(Lx,737,Pw,"Babamın mektubunu oku"))ShowSheet(Sheet.Letter);
            Heading(Rx,"Atölyede","Sıradaki işim");
            var (a,b)=Lesson();
            bool guided=Story && Chapter<11;
            Entry(Rx,259,guided?Hint(a):"İş benim elimde",guided?Hint(b):"Usta Defteri’nden taleplere bakabilir, bir plan seçip atölyede üretebilir ve ürünü rafa koyabilirim.",152);
            Entry(Rx,426,"Avcı Eren",tale.payment>0?"Hançeri teslim ettim. Eren bana "+tale.payment+" gümüş ödedi. Krallıktan haber almak için onunla konuşabilirim.":Hint("Dükkânda Eren’e yaklaşıp R ile konuşabilirim. Şehri, krallığı ve kuzey yolunu ona soracağım."),158);
            if(guided && PaperButton(Rx,639,Pw,tale.quiet?"İpuçlarını göster":"İpuçlarını gizle"))tale.quiet=!tale.quiet;
            if(PaperButton(Rx,737,Pw,"Usta Defteri’ni aç    B"))StoryLedger();
        }
    }
}