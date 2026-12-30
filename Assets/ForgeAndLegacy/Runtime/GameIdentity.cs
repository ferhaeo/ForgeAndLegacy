using System;
using System.Globalization;
using UnityEngine;

namespace ForgeAndLegacy
{
    // Presentation data only. Party IDs and the introduction mask belong to the simulation.
    [CreateAssetMenu(menuName="Cadia/Oyun kimliği")]
    public sealed class GameIdentity : ScriptableObject
    {
        public const string ResourceName="GameIdentity";
        public const string AssetPath="Assets/Resources/"+ResourceName+".asset";
        static GameIdentity active;
        public static GameIdentity Current
        {
            get
            {
                if(active)return active;
                active=Resources.Load<GameIdentity>(ResourceName);
                if(!active)
                {
                    Debug.LogWarning("Oyun kimliği bulunamadı. Varsayılan görseller kullanılıyor.");
                    active=CreateInstance<GameIdentity>();
                    active.hideFlags=HideFlags.HideAndDontSave;
                }
                return active;
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache()=>active=null;
        public static readonly CultureInfo Turkish=CultureInfo.GetCultureInfo("tr-TR");

        [Header("Ana menü ve oyun adı")]
        public string firstLine="Forge";
        public string secondLine="& Legacy";
        public string subtitle="C A D I A     /     D E M İ R C İ";
        public string chapterTitle="Sönmeyen Köz";
        [Tooltip("Windows çalıştırılabilir dosya adı. Uzantı eklemeyin.")]
        public string windowsFile="ForgeAndLegacy";
        [Tooltip("Boş bırakıldığında başlık iki satır metinle çizilir.")]
        public Texture2D logo;
        [Header("Gazete ve günlük")]
        public string gazetteName="Cadia Havadisi";
        public Texture2D newspaper,openBook,engravings;
        [Tooltip("Draven, Ravencroft, Aldren ve Valen hanelerinin arma resimleri")]
        public Texture2D dravenSeal,ravencroftSeal,aldrenSeal,valenSeal;
        public string Title=>(firstLine+" "+secondLine).Trim();

        public enum Symbol { Hammer, Picks, Scales, Tower, Compass }
        [Serializable]
        public sealed class GuildLook
        {
            public string title;
            [Tooltip("Boşsa yeni ad aynen kullanılır. Varsayılan adların hazır kısaltmaları vardır.")]
            public string shortName;
            public string sign;
            [Tooltip("4:5 oranında tam sancak resmi. Boşsa kumaş rengi ve simge kullanılır.")]
            public Texture2D artwork;
            public Symbol symbol;
            public Color fabric;
            public GuildLook(int id)
            {
                var original=Guilds.Get(id);
                title=original.title;
                sign=original.sign;
                symbol=(Symbol)id;
                int rgb=Convert.ToInt32(original.dye,16);
                fabric=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            }
        }
        [Header("Loncalar ve muhafızlar")]
        public GuildLook smiths=new(0);
        public GuildLook miners=new(1);
        public GuildLook merchants=new(2);
        public GuildLook guard=new(3);
        public GuildLook adventurers=new(4);
        public GuildLook Group(int id)=>id switch {
            0=>smiths,1=>miners,2=>merchants,3=>guard,4=>adventurers,
            _=>throw new ArgumentOutOfRangeException(nameof(id))
        };
        public GuildLook Group(Party party)=>party switch {
            Party.Smiths=>smiths,Party.Miners=>miners,Party.Merchants=>merchants,
            Party.Guard=>guard,Party.Adventurers=>adventurers,_=>null
        };
        public string NameOf(Party party)
        {
            var look=Group(party);
            if(look==null)return Fellowship.Name(party);
            if(!string.IsNullOrWhiteSpace(look.shortName))return look.shortName;
            for(int i=0;i<Guilds.Count;i++)
                if(Guilds.Get(i).group==party && Guilds.Get(i).title==look.title)return Fellowship.Name(party);
            return look.title;
        }
        public static string NameFor(Party party)=>Current.NameOf(party);

        [Header("Atölye işaretleri • isteğe bağlı görsel prefab")]
        public GameObject workshopSign;
        public GameObject furnaceMark;

        [Serializable]
        public sealed class Ambience
        {
            [Range(0,2)] public float sunlight=1;
            [Range(0,2)] public float fogDensity=1;
            [Range(0,2)] public float streetLights=1;
            [Range(0,2)] public float interiorLights=1;
            public Color sunDay=new(1,.93f,.81f);
            public Color sunNight=new(.46f,.61f,1);
            public Color sunset=new(1,.7f,.395f);
            public Color exteriorDay=new(.86f,.906f,.98f);
            public Color exteriorNight=new(.235f,.297f,.398f);
            public Color interiorDay=new(.557f,.582f,.66f);
            public Color interiorNight=new(.255f,.293f,.398f);
            public Color fogDay=new(.59f,.674f,.72f);
            public Color fogNight=new(.055f,.086f,.15f);
        }
        [Header("Gün döngüsü ve ortam")]
        public Ambience ambience=new();
        [Serializable]
        public sealed class SoundLayer
        {
            public AudioClip clip;
            [Range(0,2)] public float gain=1;
        }
        public SoundLayer fire=new(),wind=new(),birds=new(),brook=new();

        public string Problem()
        {
            if(string.IsNullOrWhiteSpace(gazetteName))return "Gazete adı eksik.";
            if(string.IsNullOrWhiteSpace(firstLine) || string.IsNullOrWhiteSpace(chapterTitle))return "Oyun veya hikâye adı eksik.";
            for(int i=0;i<Guilds.Count;i++)
            {
                var g=Group(i);
                if(g==null || string.IsNullOrWhiteSpace(g.title) || string.IsNullOrWhiteSpace(g.sign))
                    return Guilds.Get(i).title+" için ad veya sancak eksik.";
                if(Group(Guilds.Get(i).group)!=g)return "Lonca kimliği uyuşmuyor.";
                for(int j=0;j<i;j++)
                {
                    var other=Group(j);
                    if(g.title==other.title || g.sign==other.sign || NameOf(Guilds.Get(i).group)==NameOf(Guilds.Get(j).group))
                        return g.title+" ile "+other.title+" aynı adı veya sancak adını kullanıyor.";
                    if(g.artwork?g.artwork==other.artwork:!other.artwork && g.symbol==other.symbol && g.fabric==other.fabric)
                        return g.title+" ile "+other.title+" aynı sancağı kullanıyor.";
                }
            }
            return null;
        }
    }
}
