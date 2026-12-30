using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ForgeAndLegacy
{
    [Serializable]
    public sealed class CadiaOptions
    {
        public int version=1, sensitivity=100, shake=100, fov=67, master=100, environment=100, effects=100, music=100;
        public bool invert, fullscreen;
        public int width=1280,height=720,quality=2,fps=-1;
        // Index is the persistent action ID. New actions are appended at the end.
        public static readonly KeyCode[] Actions={
            KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.LeftShift,KeyCode.LeftControl,KeyCode.Space,KeyCode.R,
            KeyCode.Mouse0,KeyCode.Mouse1,KeyCode.C,KeyCode.T,KeyCode.E,KeyCode.Q,KeyCode.F,KeyCode.G,
            KeyCode.H,KeyCode.V,KeyCode.X,KeyCode.Z,KeyCode.J,KeyCode.Tab,KeyCode.B,KeyCode.M,
            KeyCode.N,KeyCode.L,KeyCode.U,KeyCode.P,KeyCode.F1,KeyCode.F2,KeyCode.F5,KeyCode.F9,
            KeyCode.F10,KeyCode.F8,KeyCode.K,KeyCode.Return,KeyCode.LeftArrow,KeyCode.RightArrow
        };
        public static readonly string[] Titles={
            "İleri","Geri","Sola git","Sağa git","Koş","Eğil","Zıpla / örste vur","Etkileşim",
            "Vur / kaz","Fareyi yakala","Aleti incele","Dinlen","Cevher al","Cevher bırak","Ocağı kullan","Külçe bırak",
            "Isıt / maşa","Körük","İptal et","Kazmayı değiştir","Yük arabası","Yönetim görünümü","Usta Defteri","Harita",
            "Sonraki hedef","Günlük ve hikâye","Soylu haneler","Kronikler","Menü","Arayüzü gizle","Hızlı kayıt","Hızlı yükle",
            "Admin paneli","Uçuş","Karakterler","Onay / hikâye","Önceki portre","Sonraki portre"
        };
        public static readonly int[] Caps={-1,30,45,60,75,90,120,144,165,240};
        public KeyCode[] keys=(KeyCode[])Actions.Clone();
        public CadiaOptions Copy()
        {
            var copy=(CadiaOptions)MemberwiseClone();
            copy.keys=(KeyCode[])keys.Clone();
            return copy;
        }
        public static string KeyName(KeyCode key)=>key switch {
            KeyCode.Mouse0=>"Sol tık",KeyCode.Mouse1=>"Sağ tık",KeyCode.Mouse2=>"Orta tık",
            KeyCode.Mouse3=>"Fare 4",KeyCode.Mouse4=>"Fare 5",KeyCode.Space=>"Boşluk",
            KeyCode.LeftControl=>"Ctrl",KeyCode.RightControl=>"Sağ Ctrl",KeyCode.LeftShift=>"Shift",
            KeyCode.RightShift=>"Sağ Shift",KeyCode.Return=>"Enter",KeyCode.LeftAlt=>"Alt",
            KeyCode.RightAlt=>"Sağ Alt",KeyCode.LeftArrow=>"Sol ok",KeyCode.RightArrow=>"Sağ ok",
            KeyCode.UpArrow=>"Yukarı ok",KeyCode.DownArrow=>"Aşağı ok",KeyCode.Backspace=>"Geri sil",
            _=>key.ToString().Replace("Alpha","").Replace("Keypad","Num ")
        };
        public static bool Allowed(KeyCode key)
        {
            return (key>=KeyCode.A && key<=KeyCode.Z) || (key>=KeyCode.Alpha0 && key<=KeyCode.Alpha9) ||
                (key>=KeyCode.F1 && key<=KeyCode.F12) || (key>=KeyCode.Mouse0 && key<=KeyCode.Mouse4) ||
                (key>=KeyCode.Keypad0 && key<=KeyCode.PageDown) ||
                key==KeyCode.Space || key==KeyCode.Tab || key==KeyCode.Return || key==KeyCode.Backspace ||
                key==KeyCode.Delete || key==KeyCode.LeftControl || key==KeyCode.RightControl ||
                key==KeyCode.LeftShift || key==KeyCode.RightShift || key==KeyCode.LeftAlt || key==KeyCode.RightAlt ||
                key==KeyCode.Comma || key==KeyCode.Period || key==KeyCode.Minus || key==KeyCode.Equals;
        }
        static bool Safe(int index,KeyCode key)
        {
            // A menu click must never fire an unrelated action or toggle the panel behind it.
            return (key!=KeyCode.Mouse0 && key!=KeyCode.Mouse1) || index==8 || index==9;
        }
        public bool Rebind(int action,KeyCode key,out string message)
        {
            if((uint)action>=Actions.Length || !Allowed(key) || !Safe(action,key))
            {message="Bu tuş ayrılmış. Başka bir tuş seç.";return false;}
            int taken=Array.IndexOf(keys,key);
            if(taken>=0 && taken!=action)
            {message=KeyName(key)+" zaten “"+Titles[taken]+"” için kullanılıyor.";return false;}
            keys[action]=key;
            message=Titles[action]+"    /    "+KeyName(key);
            return true;
        }
        public bool Valid()
        {
            bool Volume(int v)=>v>=0 && v<=100;
            if(version!=1 || !Volume(master) || !Volume(environment) || !Volume(effects) || !Volume(music) ||
               !Volume(shake) || fov<50 || fov>95 || sensitivity<10 || sensitivity>300 ||
               width<640 || width>16384 || height<360 || height>8640 || quality<0 || quality>2 ||
               Array.IndexOf(Caps,fps)<0 || keys==null || keys.Length!=Actions.Length)return false;
            for(int i=0;i<keys.Length;i++)
                if(!Allowed(keys[i]) || !Safe(i,keys[i]) || Array.IndexOf(keys,keys[i])!=i)return false;
            return true;
        }

        public static CadiaOptions Read(string path)
        {
            foreach(string file in new[]{path,path+".bak"})
            {
                try
                {
                    if(!File.Exists(file))continue;
                    var model=JsonUtility.FromJson<CadiaOptions>(File.ReadAllText(file));
                    if(model!=null && model.Valid())return model;
                }
                catch(Exception e) when(e is ArgumentException || e is IOException || e is UnauthorizedAccessException) {}
            }
            return null;
        }
        public bool Write(string path)
        {
            if(!Valid())return false;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string data=JsonUtility.ToJson(this,true);
                File.WriteAllText(path+".tmp",data);
                if(File.ReadAllText(path+".tmp")!=data)return false;
                if(File.Exists(path))
                {
                    bool valid=false;
                    try { valid=JsonUtility.FromJson<CadiaOptions>(File.ReadAllText(path))?.Valid()==true; }
                    catch(ArgumentException) {}
                    File.Replace(path+".tmp",path,valid?path+".bak":null);
                }
                else File.Move(path+".tmp",path);
                return true;
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException){return false;}
        }
    }

    public sealed partial class Workshop
    {
        CadiaOptions options=new CadiaOptions(), draft;
        readonly Dictionary<KeyCode,KeyCode> shortcuts=new Dictionary<KeyCode,KeyCode>();
        readonly Dictionary<string,string> labels=new Dictionary<string,string>();
        readonly Dictionary<string,string> translated=new Dictionary<string,string>();
        Regex hintMatcher;
        bool secondaryCtrl, prefsSandbox;
        float standardScale,standardShadows;
        string SettingsPath=>Path.Combine(prefsSandbox?Path.GetFullPath("Logs"):Application.persistentDataPath,"Cadia",
            Application.isEditor?"EditorSettings.json":"Settings.json");
        bool DisplayAvailable=>!Application.isEditor;

        void LoadSettings()
        {
            prefsSandbox=Application.isBatchMode || Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-cadiaCheck");
            if(!prefsSandbox)
                options=CadiaOptions.Read(SettingsPath) ?? new CadiaOptions{
                    shake=PlayerPrefs.GetInt("Cadia.SteadyCamera",0)==1?0:100,
                    width=Math.Max(640,Screen.width),height=Math.Max(360,Screen.height),fullscreen=Screen.fullScreen};
            if(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)
            {standardScale=asset.renderScale;standardShadows=asset.shadowDistance;}
            ApplyOptions(options,DisplayAvailable && !prefsSandbox);
        }
        void ApplyOptions(CadiaOptions next,bool display)
        {
            options=next;
            shortcuts.Clear();labels.Clear();translated.Clear();
            for(int i=0;i<next.keys.Length;i++)
            {
                KeyCode action=CadiaOptions.Actions[i], key=next.keys[i];
                shortcuts[action]=key;
                if(action==key)continue;
                labels[CadiaOptions.KeyName(action)]=CadiaOptions.KeyName(key);
                if(action==KeyCode.Mouse0)labels["sol tık"]=CadiaOptions.KeyName(key);
            }
            secondaryCtrl=Bound(KeyCode.LeftControl)==KeyCode.LeftControl && Array.IndexOf(next.keys,KeyCode.RightControl)<0;
            if(Bound(KeyCode.W)!=KeyCode.W || Bound(KeyCode.S)!=KeyCode.S || Bound(KeyCode.A)!=KeyCode.A || Bound(KeyCode.D)!=KeyCode.D)
                labels["WASD"]=string.Join(" ",Array.ConvertAll(new[]{KeyCode.W,KeyCode.A,KeyCode.S,KeyCode.D},k=>CadiaOptions.KeyName(Bound(k))));
            hintMatcher=labels.Count==0?null:new Regex(@"\b(?:"+string.Join("|",labels.Keys)+@")\b");
            SteadyCamera=next.shake==0;
            if(view && !InTour && portraitIndex<0)view.fieldOfView=next.fov;
            ApplySound(next);
            if(display && DisplayAvailable)
            {
                QualitySettings.vSyncCount=0;
                Application.targetFrameRate=next.fps;
                if(standardScale>0 && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)
                {
                    asset.renderScale=standardScale*(next.quality==0?.7f:next.quality==1?.85f:1);
                    asset.shadowDistance=standardShadows*(next.quality==0?.45f:next.quality==1?.7f:1);
                }
                int sw=Display.main.systemWidth,sh=Display.main.systemHeight;
                int width=sw>0?Math.Min(sw,next.width):next.width,height=sh>0?Math.Min(sh,next.height):next.height;
                if(Screen.width!=width || Screen.height!=height || Screen.fullScreen!=next.fullscreen)
                    Screen.SetResolution(width,height,next.fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
            }
        }
        void ApplySound(CadiaOptions o)
        {
            AudioListener.volume=o.master*.01f;
            if(effect)effect.volume=footAudio.volume=o.effects*.01f;
            if(score)Mix(o);
        }
        string Hint(string value)
        {
            if(hintMatcher==null || draft!=null || string.IsNullOrEmpty(value) || value.Length<2 ||
                value.StartsWith("C A D I A") || value.StartsWith("U S T A") || value.Contains(" FPS ") ||
                value.StartsWith("Turkuaz ok"))return value;
            if(translated.TryGetValue(value,out var cached))return cached;
            if(!hintMatcher.IsMatch(value))return value;
            if(translated.Count>=256)translated.Clear();
            return translated[value]=hintMatcher.Replace(value,m=>labels[m.Value]);
        }
        KeyCode Bound(KeyCode key)=>shortcuts.TryGetValue(key,out var mapped)?mapped:key;
        bool Down(KeyCode key)=>Input.GetKeyDown(Bound(key));
        bool Held(KeyCode key)=>Input.GetKey(Bound(key));
        float Axis(KeyCode plus,KeyCode minus)=>(Held(plus)?1:0)-(Held(minus)?1:0);
        Vector2 Look(Vector2 delta)=>new Vector2(delta.x,options.invert?-delta.y:delta.y)*(options.sensitivity*.01f);
    }
}
