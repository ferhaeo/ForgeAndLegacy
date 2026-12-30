using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        static readonly Party[] houses={Party.Draven,Party.Ravencroft,Party.Aldren,Party.Valen};
        static readonly int[] crests={2,6,7,8}, portraits={5,7,8,4,3};
        static readonly string[] houseNames={"Draven","Ravencroft","Aldren","Valen"};
        static readonly string[] seats={"Kale ve garnizon","Maden imtiyazı","Kervan yolları","Krallık ve sicil"};
        static readonly string[] duties={
            "Kalenin kapılarını ve surlarını korurlar. Yüzbaşı Daren, askerlerin silahlarını seçer. Garnizona giden demirden geçiş akçesi alınmasına karşı.",
            "Kuzeydeki maden yolunun geçiş hakkını ellerinde tutarlar. Vekil Orven, kalenin arabalarından da ücret alınmasını istiyor.",
            "Kervanları ve tüccarların yükünü gözetirler. Tacir Mira, teslim ettiğim malın mühürlü makbuzunu görmek ister.",
            "Krallığın sicilini tutarlar. Kâtip İlya, köprüdeki kaydı tanıkların sözleriyle karşılaştırır. Anlaşmazlıklarda kefilin sözüne değer verirler."};
        static readonly Color[] wax={new(.45f,.11f,.07f),new(.1f,.19f,.28f),new(.12f,.28f,.2f),new(.38f,.23f,.08f)};
        static string ReputationText(int n)=>n switch {
            >=25=>"Sözüme güveniyorlar",>0=>"Bana sıcak bakıyorlar",0=>"Henüz güvenlerini kazanmadım",>-25=>"Bana temkinli yaklaşıyorlar",_=>"Bana güvenmiyorlar"
        };
        void HouseSeal(int i,float x,float y)
        {
            var t=GameIdentity.Current;
            Texture seal=i switch {0=>t.dravenSeal,1=>t.ravencroftSeal,2=>t.aldrenSeal,_=>t.valenSeal};
            if(seal){GUI.DrawTexture(new Rect(x,y,55,68),seal,ScaleMode.ScaleToFit);return;}
            Panel(x,y,54,43,pen);
            for(int j=0;j<22;j++)Panel(x+j*1.2f,y+43+j,54-2.4f*j,1.5f,pen);
            Panel(x+2,y+2,50,39,cream);
            Panel(x+4,y+4,46,36,wax[i]);
            for(int j=0;j<19;j++)Panel(x+4+j*1.2f,y+40+j,46-2.4f*j,1.6f,wax[i]);
            Fit(x,y,54,51,houseNames[i].Substring(0,1),cream,38,Face.Logo,Center);
        }
        void Groups(bool guild)
        {
            var theme=GameIdentity.Current;
            Heading(Lx,"Cadia’yı tanırken",guild?"Loncalar ve nöbetçiler":"Soylu haneler");
            Fit(Lx,232,Pw,81,guild?"Meydandaki sancaklar kimin ne iş yaptığını anlatıyor. Birini seçip taşıyıcısını bulabilirim.":"Cadia’da her hanenin ayrı bir sözü geçer. Biri kaleyi korur, diğeri o kaleye giden demiri elinde tutar.",pen,23);
            for(int i=0;i<(guild?Guilds.Count:houses.Length);i++)
            {
                float h=guild?80:98,y=319+i*h;
                Rect b=new Rect(Lx,y,Pw,h);
                bool selected=i==(guild?guideIndex:family);
                if(b.Contains(Event.current.mousePosition))Panel(Lx,y,Pw,h,new Color(.5f,.25f,.1f,.1f));
                if(guild)GUI.DrawTexture(new Rect(Lx+9,y+6,52,65),room.Crest(i));
                else HouseSeal(i,Lx+8,y+15);
                Fit(Lx+83,y+2,380,h*.53f,guild?theme.Group(i).title:houseNames[i],selected?redInk:pen,35,Face.Logo,TextAnchor.MiddleLeft,false);
                Fit(Lx+83,y+h*.5f,380,h*.47f,guild?theme.Group(i).sign:seats[i],brownInk,23);
                if(selected)Gem(Lx+Pw-13,y+h/2,5,redInk);
                Panel(Lx,y+h-1,Pw,1,stroke);
                if(GUI.Button(b,GUIContent.none,GUIStyle.none)){if(guild)guideIndex=i;else family=i;}
            }
            if(PaperButton(Lx,742,266,guild?"Soylu hanelere bak":"Loncalara bak"))
            {
                if(guild)ShowSheet(Sheet.Relations);else OpenCity();
                return;
            }
            if(admin)
            {
                if(PaperButton(Lx+294,742,196,"Test verileri",true))ShowSheet(Sheet.Graph);
            }
            else if(PaperButton(Lx+308,742,182,"Günlüğüm",true))ShowSheet(Sheet.Journal);
            int k=guild?guideIndex:family;
            var info=Guilds.Get(guideIndex);
            bool met=guild && Guilds.Met(tale.introductions,k);
            Party group=guild?info.group:houses[k];
            string standing=ReputationText(hud.Clock.Events.Relations.Value(group,Party.Smith))+".";
            Heading(Rx,guild?theme.Group(k).sign:seats[k],null);
            Art(guild?portraits[k]:crests[k],Rx+Pw/2,152,237);
            string title=guild?Guilds.Name(Guilds.FirstHost+k):houseNames[k]+" Hanesi";
            Fit(Rx,313,Pw,67,title,pen,49,Face.Logo,Center,false);
            Fit(Rx,382,Pw,37,guild?theme.Group(k).title:agents[(int)group],redInk,24,Face.Prose,Center,false);
            string text=guild?(met?"“"+info.duty+"”  "+info.help:"Bu sancağın altında henüz kimseyle tanışmadım. Pazar meydanında taşıyıcısına yaklaşıp R ile konuşmalıyım."):duties[k];
            Fit(Rx,427,Pw,143,Hint(text),pen,25);
            Entry(Rx,585,guild?(met?"Aklımda tutayım":"Ne soracağım?"):"Benimle ilişkisi",
                guild?(met?Hint(info.advice)+" "+standing:info.need):standing+" "+(k<=1?RoadAccount():k==2?"Mühürlü makbuzlarımı mektuplarda bulabilirim.":"İlk satışım ya da teslimatım sayesinde kefil olabilirim."),135);
            if(guild && (Underground>=0 || Hitched))Fit(Rx,744,285,52,"Önce yüzeye çık ve arabayı bırak.",redInk,20);
            else if(PaperButton(Rx,742,286,guild?(tale.tracking==k+1?"Takibi bırak":"Sancağı işaretle"):"Kuzey yolunu incele"))
            {
                if(!guild)OpenNews();
                else if(tale.tracking==k+1){tale.tracking=0;ShowSheet(Sheet.None);}
                else TrackGuild();
            }
            if(PaperButton(Rx+324,742,166,"Not al",true))
            {
                Remember(title+" — "+(guild && !met?info.need:text),"group"+group+met);
                ShowSheet(Sheet.Journal);
            }
        }
    }
}