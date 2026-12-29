using System;
using System.Collections.Generic;
using System.IO;

namespace ForgeAndLegacy
{
    public enum EventPhase { Waiting, Decision, Active, Completed, Cancelled, Cooldown }
    public enum WorldAction { None, Conditions, Mediate, Initiate }

    // Snapshots contain facts and outcomes, never delegates, references to scene objects or timers.
    [Serializable]
    public sealed class WorldEntry
    {
        public int id, parent, trust;
        public bool permit;
        public long at, until;
        public EventPhase phase;
        public WorldAction action;
        public string code, title, place, parties, reason, result;

        internal WorldEntry Copy() => (WorldEntry)MemberwiseClone();

        internal bool Matches(WorldEntry e) =>
            e != null && id==e.id && parent==e.parent && at==e.at && until==e.until &&
            phase==e.phase && action==e.action && trust==e.trust && permit==e.permit &&
            code==e.code && title==e.title && place==e.place && parties==e.parties &&
            reason==e.reason && result==e.result;
    }

    [Serializable]
    public sealed class WorldMemory
    {
        public int schema;
        public long minute;
        public List<WorldEntry> entries;
    }

    // All scheduling uses absolute in-game minutes. A rule may schedule only a later deadline.
    // Same-minute follow-ups are emitted in one transition, never queued recursively.
    public sealed class WorldEvents
    {
        public const int Day = 1440;
        public const long MaxMinute = long.MaxValue / 2;
        private readonly WorldMemory memory = new WorldMemory { schema=1, entries=new List<WorldEntry>() };
        private readonly List<WorldRule> rules = new List<WorldRule>();
        public long Minute => memory.minute;
        public IReadOnlyList<WorldEntry> History => memory.entries;
        public NorthPass Pass { get; }
        public WorldEvents(long minute)
        {
            CheckTime(minute);
            memory.minute=minute;
            Pass=new NorthPass(this);
            rules.Add(Pass);
        }

        static void CheckTime(long t)
        {
            if(t<0 || t>MaxMinute)throw new ArgumentOutOfRangeException(nameof(t));
        }

        internal void Append(WorldEntry entry)
        {
            if(entry.until!=0 && entry.until<=Minute)throw new InvalidOperationException("Non-forward deadline");
            entry.id=checked(memory.entries.Count+1);
            entry.at=Minute;
            memory.entries.Add(entry);
        }

        public void AdvanceTo(long target)
        {
            CheckTime(target);
            if(target<Minute)throw new InvalidOperationException("Restore a saved timeline to go back in time.");
            if(target==Minute)return;
            while(true)
            {
                WorldRule next=null;
                for(int i=0;i<rules.Count;i++)
                {
                    var r=rules[i];
                    if(r.Due>0 && r.Due<=target && (next==null || r.Due<next.Due))next=r;
                }
                if(next==null)break;
                if(next.Due<Minute)throw new InvalidOperationException("Missed deadline");
                memory.minute=next.Due;
                next.Expire();
                if(next.Due!=0 && next.Due<=Minute)throw new InvalidOperationException("Deadline cycle");
            }
            memory.minute=target;
        }

        // Called immediately before serialization. Copy the list so future events cannot leak in.
        public WorldMemory Capture() => new WorldMemory {
            schema=1, minute=Minute, entries=memory.entries.ConvertAll(e=>e.Copy())
        };

        // Rebuild the pending deadlines from the journal. Only external decisions are replayed.
        // Never award inventory, money or standing on replay. Reject duplicate or edited outcomes.
        public static WorldEvents Restore(WorldMemory saved,long clockMinute)
        {
            if(saved==null || saved.schema!=1 || saved.minute!=clockMinute ||
                saved.entries==null || saved.entries.Count==0 || saved.entries[0]==null)
                throw new InvalidDataException("World snapshot");
            var world=new WorldEvents(saved.entries[0].at);
            for(int i=0;i<saved.entries.Count;i++)
            {
                var e=saved.entries[i];
                if(e==null || e.at>clockMinute || e.at<world.Minute)throw new InvalidDataException("Event time");
                if(i==world.History.Count)
                {
                    world.AdvanceTo(e.at);
                    if(i==world.History.Count && !world.Replay(e))
                        throw new InvalidDataException("Unknown world action");
                }
                if(i>=world.History.Count || !world.History[i].Matches(e))
                    throw new InvalidDataException("Inconsistent event");
            }
            world.AdvanceTo(clockMinute);
            if(world.History.Count!=saved.entries.Count)throw new InvalidDataException("Missing outcome");
            return world;
        }

        bool Replay(WorldEntry e)
        {
            foreach(var rule in rules)if(rule.Replay(e))return true;
            return false;
        }
    }

    public abstract class WorldRule
    {
        readonly WorldEvents world;
        protected WorldRule(WorldEvents world) { this.world=world; }
        public WorldEntry Latest { get; private set; }
        public long Due => Latest?.until ?? 0;
        public EventPhase Phase => Latest?.phase ?? EventPhase.Waiting;
        public long Remaining => Math.Max(0,Due-world.Minute);
        protected void Record(WorldEntry e,int days=0,long until=0)
        {
            e.parent=Latest?.id ?? 0;
            e.until=days==0?until:checked(world.Minute+days*WorldEvents.Day);
            world.Append(e);
            Latest=e;
        }
        internal abstract void Expire();
        internal abstract bool Replay(WorldEntry entry);
    }
}
