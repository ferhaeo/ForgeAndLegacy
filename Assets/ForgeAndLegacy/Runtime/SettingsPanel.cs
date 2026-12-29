using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        static readonly string[] optionTabs={"Tuş atamaları","Fare ve kamera","Görüntü","Ses"};
        static readonly string[] qualityLabels={"Performans","Dengeli","Yüksek"};
        static readonly KeyCode[] candidates=Array.FindAll((KeyCode[])Enum.GetValues(typeof(KeyCode)),CadiaOptions.Allowed);
        readonly List<Vector2Int> sizes=new List<Vector2Int>();
        int optionTab,keyPage,listening=-1;
        float restoreSpeed,confirmDisplay;
        string settingNote="";
        void OpenSettings()
        {
            if(draft!=null)return;
            draft=options.Copy();
            optionTab=keyPage=0;
            listening=-1;
            settingNote="";
            restoreSpeed=Time.timeScale;
            Time.timeScale=0;
            Capture(false);
            sizes.Clear();
            void Add(int width,int height)
            {
                var size=new Vector2Int(width,height);
                if(!sizes.Contains(size) && width>=640 && height>=360)sizes.Add(size);
            }
            Add(draft.width,draft.height);
            Add(1280,720);
            Add(960,540);
            int maxWidth=Display.main.systemWidth,maxHeight=Display.main.systemHeight;
            foreach(var res in Screen.resolutions)
                if(res.width<=maxWidth && res.height<=maxHeight && res.width>=960 && res.height>=540)
                    Add(res.width,res.height);
            Add(maxWidth,maxHeight);
            sizes.Sort((a,b)=>a.x==b.x?a.y.CompareTo(b.y):a.x.CompareTo(b.x));
        }
        void CancelSettings()
        {
            if(confirmDisplay>0)ApplyOptions(options,DisplayAvailable);
            confirmDisplay=0;
            ApplySound(options);
            draft=null;listening=-1;
            Time.timeScale=restoreSpeed;
        }
        void SaveSettings()
        {
            if(!draft.Valid()){settingNote="Ayarlar geçersiz. Varsayılana dönüp yeniden dene.";return;}
            if(DisplayAvailable && confirmDisplay==0 &&
                (draft.width!=options.width || draft.height!=options.height || draft.fullscreen!=options.fullscreen))
            {
                confirmDisplay=Time.realtimeSinceStartup+15;
                Screen.SetResolution(draft.width,draft.height,draft.fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
                return;
            }
            if(!draft.Write(SettingsPath))
            {
                if(confirmDisplay>0)ApplyOptions(options,DisplayAvailable);
                confirmDisplay=0;
                settingNote="Ayarlar yazılamadı. Klasör izinlerini kontrol et.";
                return;
            }
            confirmDisplay=0;
            ApplyOptions(draft,DisplayAvailable);
            draft=null;listening=-1;
            Time.timeScale=restoreSpeed;
        }
        void CaptureBinding(KeyCode key)
        {
            if(listening<0)return;
            if(key==KeyCode.Escape){listening=-1;settingNote="Atama iptal edildi.";return;}
            if(draft.Rebind(listening,key,out settingNote))listening=-1;
        }
        void SettingsInput()
        {
            if(confirmDisplay>0)
            {
                if(Time.realtimeSinceStartup>=confirmDisplay || Input.GetKeyDown(KeyCode.Escape))CancelSettings();
                else if(Input.GetKeyDown(KeyCode.Return))SaveSettings();
                return;
            }
            if(listening>=0)
            {
                if(Input.GetKeyDown(KeyCode.Escape)){CaptureBinding(KeyCode.Escape);return;}
                if(Input.anyKeyDown)
                    foreach(var key in candidates)if(Input.GetKeyDown(key)){CaptureBinding(key);return;}
                return;
            }
            if(Input.GetKeyDown(KeyCode.Escape))CancelSettings();
        }
        void SettingsPanel(float w,float h)
        {
            float x=w/2-492,y=h/2-317;
            if(intro && curtain)GUI.DrawTexture(new Rect(0,0,w,h),curtain);
            Panel(0,0,w,h,new Color(.02f,.014f,.009f,.73f));
            Panel(x,y,984,634,charcoal);Panel(x,y,984,2,gold);
            Label(x+30,y+14,370,"Ayarlar",linen,36,Face.Book);
            Label(x+437,y+26,513,"CADIA     /     OYUNCU TERCİHLERİ",gold,15,Face.Hud,Right);
            if(confirmDisplay>0 || listening>=0)
            {
                Panel(x+34,y+89,916,1,rule);
                bool waiting=confirmDisplay>0;
                Label(x+40,y+171,904,waiting?"Görüntü ayarları korunsun mu?":CadiaOptions.Titles[listening],linen,34,Face.Book,Center);
                Label(x+40,y+251,904,waiting?$"{Mathf.Max(0,Mathf.CeilToInt(confirmDisplay-Time.realtimeSinceStartup))} saniye sonra geri alınacak.":
                    "Yeni tuşa bas. İptal etmek için Esc kullan.",gold,22,Face.Prose,Center);
                if(waiting)
                {
                    if(Press(x+222,y+376,260,48,"Geri al"))CancelSettings();
                    else if(Press(x+500,y+376,260,48,"Koru ve kaydet",true))SaveSettings();
                }
                else
                {
                    Label(x+40,y+330,904,settingNote,rust,20,Face.Prose,Center);
                    Label(x+40,y+432,904,"Sol ve sağ tık, vurma ve fareyi yakalama için ayrıldı.",muted,17,Face.Prose,Center);
                }
                return;
            }
            for(int i=0;i<optionTabs.Length;i++)
                if(Press(x+30+232*i,y+79,226,44,optionTabs[i],optionTab==i))
                {optionTab=i;settingNote="";}
            if(optionTab==0)KeyOptions(x,y);
            else if(optionTab==1)
            {
                SliderRow(x,y+158,"Fare hassasiyeti",ref draft.sensitivity,10,300,5,"%");
                ChoiceRow(x,y+229,"Dikey fare yönü",draft.invert?"Ters":"Normal",()=>draft.invert=!draft.invert);
                SliderRow(x,y+300,"Görüş açısı",ref draft.fov,50,95,1,"°");
                SliderRow(x,y+371,"Kamera sarsıntısı",ref draft.shake,0,100,5,"%");
                Label(x+46,y+466,884,"Sarsıntıyı sıfırlarsan yürüme, koşu ve çekiç darbelerinde kamera sabit kalır.",muted,18,Face.Prose);
            }
            else if(optionTab==2)
            {
                CycleRow(x,y+158,"Çözünürlük",draft.width+" × "+draft.height,step=>{
                    int index=sizes.IndexOf(new Vector2Int(draft.width,draft.height));
                    var size=sizes[(index+step+sizes.Count)%sizes.Count];draft.width=size.x;draft.height=size.y;
                });
                ChoiceRow(x,y+229,"Ekran modu",draft.fullscreen?"Tam ekran":"Pencere",()=>draft.fullscreen=!draft.fullscreen);
                CycleRow(x,y+300,"Grafik kalitesi",qualityLabels[draft.quality],step=>draft.quality=(draft.quality+step+3)%3);
                CycleRow(x,y+371,"Kare hızı sınırı",draft.fps<0?"Sınırsız":draft.fps+" FPS",step=>{
                    var caps=CadiaOptions.Caps;
                    draft.fps=caps[(Array.IndexOf(caps,draft.fps)+step+caps.Length)%caps.Length];
                });
                Label(x+46,y+466,884,"Kalite, çizim çözünürlüğünü ve gölge mesafesini değiştirir. Ekran değişikliği 15 saniye içinde onaylanır.",muted,18,Face.Prose);
            }
            else
            {
                SliderRow(x,y+158,"Genel ses",ref draft.master,0,100,5,"%");
                SliderRow(x,y+229,"Ortam",ref draft.environment,0,100,5,"%");
                SliderRow(x,y+300,"Efektler ve adımlar",ref draft.effects,0,100,5,"%");
                SliderRow(x,y+371,"Müzik",ref draft.music,0,100,5,"%");
                if(Press(x+45,y+455,200,40,"Efekti dinle"))Sound("Ring",.35f);
                Label(x+269,y+462,654,"Değişiklikleri hemen duyabilirsin. Vazgeçersen eski ses düzeyleri geri gelir.",muted,17,Face.Prose);
                ApplySound(draft);
            }
            Panel(x+30,y+516,924,1,rule);
            Label(x+30,y+525,924,settingNote!=""?settingNote:optionTab==0?"Bir eylemin tuşuna tıkla, ardından yeni tuşa bas. Esc ile iptal edebilirsin.":"Tercihlerin tüm kayıt yuvalarında geçerli olur.",settingNote!=""?gold:muted,16,Face.Prose);
            if(Press(x+30,y+566,234,44,"Varsayılana dön"))
            {
                draft=new CadiaOptions();ApplySound(draft);
                settingNote="Tüm tercihler sıfırlandı. Kalıcı olması için kaydet.";
            }
            if(Press(x+530,y+566,188,44,"Vazgeç    Esc"))CancelSettings();
            else if(Press(x+730,y+566,224,44,"Uygula ve kaydet",true))SaveSettings();
        }
        void KeyOptions(float x,float y)
        {
            const int count=14;
            int pages=(CadiaOptions.Actions.Length+count-1)/count;
            string section=keyPage==0?"HAREKET VE ETKİLEŞİM":keyPage==1?"ATÖLYE VE DEFTERLER":"MENÜ VE KISAYOLLAR";
            Label(x+33,y+145,549,section,gold,16);
            if(Press(x+634,y+139,110,35,"Önceki",false,keyPage>0,16))keyPage--;
            if(Press(x+842,y+139,110,35,"Sonraki",false,keyPage<pages-1,16))keyPage++;
            Label(x+746,y+144,94,$"{keyPage+1} / {pages}",linen,16,Face.Hud,Center);
            Panel(x+492,y+196,1,297,hairline);
            for(int i=0;i<count;i++)
            {
                int index=keyPage*count+i;
                if(index>=CadiaOptions.Actions.Length)break;
                float left=x+32+(i/7)*476,top=y+190+(i%7)*45;
                bool edited=draft.keys[index]!=CadiaOptions.Actions[index];
                Label(left+5,top+5,252,CadiaOptions.Titles[index],edited?gold:linen,18,Face.Prose);
                if(Press(left+260,top,182,36,CadiaOptions.KeyName(draft.keys[index]),edited,true,17))
                {listening=index;settingNote="";}
            }
        }
        void SliderRow(float x,float y,string label,ref int value,int min,int max,int step,string unit)
        {
            Label(x+46,y+7,281,label,linen,22,Face.Prose);
            if(Press(x+343,y,50,43,"−",false,value>min,22))value=Mathf.Max(min,value-step);
            if(Press(x+881,y,50,43,"+",false,value<max,22))value=Mathf.Min(max,value+step);
            float v=Mathf.InverseLerp(min,max,value);
            var bar=new Rect(x+418,y,312,43);
            var e=Event.current;
            if((e.type==EventType.MouseDown || e.type==EventType.MouseDrag) && e.button==0 && bar.Contains(e.mousePosition))
            {
                value=Mathf.Clamp(min+step*Mathf.RoundToInt((e.mousePosition.x-bar.x)/bar.width*(max-min)/step),min,max);
                e.Use();
            }
            Panel(bar.x,y+20,bar.width,4,hairline);
            Panel(bar.x,y+20,bar.width*v,4,gold);
            Gem(bar.x+bar.width*v,y+22,9,gold);
            Label(x+754,y+6,111,value+unit,gold,20,Face.Hud,Center);
            Panel(x+45,y+56,890,1,hairline);
        }
        void ChoiceRow(float x,float y,string label,string value,Action click)
        {
            Label(x+46,y+7,281,label,linen,22,Face.Prose);
            if(Press(x+343,y,588,43,value))click();
            Panel(x+45,y+56,890,1,hairline);
        }
        void CycleRow(float x,float y,string label,string value,Action<int> change)
        {
            Label(x+46,y+7,281,label,linen,22,Face.Prose);
            if(Press(x+343,y,50,43,"<"))change(-1);
            Label(x+400,y+4,477,value,gold,21,Face.Hud,Center);
            if(Press(x+881,y,50,43,">"))change(1);
            Panel(x+45,y+56,890,1,hairline);
        }
    }
}
