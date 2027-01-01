using System;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    [Serializable]
    public sealed class Villager
    {
        public int id,g,age;
        public string name,job,story,wish,again;
        public string[] lines;
        public WorkProfile work;
        public string Say(StreetTopic topic)=>lines[(int)topic];
    }

    [Serializable]
    public sealed class Connection
    {
        public int a,b;
        public string kind,ab,ba;
        public bool Private=>kind=="Sır";
        public int Other(int id)=>id==a?b:id==b?a:throw new ArgumentException(nameof(id));
        public string Quote(int id)=>id==a?ab:id==b?ba:throw new ArgumentException(nameof(id));
    }

    // Raw authoring order is irrelevant to saves. Only the permanent person IDs are saved.
    [Serializable]
    public sealed class TownRoster
    {
        public Villager[] people;
        public Connection[] links;
        [NonSerialized] Villager[] byId;
        [NonSerialized] List<Connection>[] visible;
        public Villager this[int id]=>byId[id];
        public IReadOnlyList<Connection> FriendsOf(int id)=>visible[id];

        public void Index()
        {
            int count=Guilds.People;
            if(people==null || people.Length!=count || links==null || links.Length!=52)
                throw new FormatException("Cadia sakinleri veya bağları eksik.");
            var index=new Villager[count];
            var near=new List<Connection>[count];
            var sayings=new HashSet<string>();
            foreach(var p in people)
            {
                if(p==null || (uint)p.id>=count || index[p.id]!=null ||
                    p.name!=Guilds.Name(p.id) || p.g!=Guilds.Of(p.id) || p.age<1 || p.age>110 ||
                    Blank(p.job) || Blank(p.story) || Blank(p.wish) || Blank(p.again) ||
                    p.lines==null || p.lines.Length!=4)
                    throw new FormatException("Sakin kartı geçersiz: "+p?.name);
                foreach(string s in p.lines)
                    if(Blank(s) || !sayings.Add(s))throw new FormatException("Eksik veya yinelenen söz: "+p.name);
                if(p.work==null)throw new FormatException("Eksik iş tanımı: "+p.name);
                p.work.Index();
                index[p.id]=p;
                near[p.id]=new List<Connection>();
            }
            var pairs=new HashSet<int>();
            foreach(var e in links)
            {
                if(e==null || (uint)e.a>=count || (uint)e.b>=count || e.a==e.b ||
                   !pairs.Add(Math.Min(e.a,e.b)*count+Math.Max(e.a,e.b)))
                    throw new FormatException("Sosyal bağ geçersiz veya yinelenmiş.");
                if(e.Private)
                {
                    if(!Blank(e.ab) || !Blank(e.ba))throw new FormatException("Gizli bağda açık konuşma var.");
                    continue;
                }
                if(!(e.kind is "Aile" or "Güven" or "Ustalık" or "Borç" or "Ticaret" or "Gerilim")
                    || Blank(e.ab) || Blank(e.ba))throw new FormatException("Bağda eksik konuşma: "+e.a);
                near[e.a].Add(e);
                near[e.b].Add(e);
            }
            var seen=new HashSet<int>{0};
            var queue=new Queue<int>();
            queue.Enqueue(0);
            while(queue.Count!=0)
            {
                int id=queue.Dequeue();
                foreach(var e in near[id])if(seen.Add(e.Other(id)))queue.Enqueue(e.Other(id));
            }
            if(seen.Count!=count)throw new FormatException("Tanıştırma yoluyla ulaşılamayan sakin var.");
            byId=index;
            visible=near;
        }
        static bool Blank(string s)=>string.IsNullOrWhiteSpace(s);
    }

    // Compact, player-specific facts. No prose, timestamps, copies of reports or scene objects.
    [Serializable]
    public sealed class TownContacts
    {
        public int met,stories,wishes;
        public int follow; // zero = guild banner, otherwise person id + 1
        public void Normalize(int tracking)
        {
            met&=(1<<Guilds.People)-1;
            stories&=met;
            wishes&=met;
            if(follow<1 || follow>Guilds.People || Guilds.Of(follow-1)+1!=tracking)follow=0;
        }
        public bool Meet(int id)
        {
            int old=met;
            met|=1<<id;
            return old!=met;
        }
    }
}
