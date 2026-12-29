namespace ForgeAndLegacy
{
    public sealed class NorthPass : WorldRule
    {
        public const int Threshold=-70, TalkDays=2, EmbargoDays=7, CooldownDays=30;
        readonly Fellowship relations;
        public int Trust=>relations.Value(Party.Draven,Party.Ravencroft);
        internal int Incident { get; private set; }
        public bool Permit { get; private set; }=true;
        public bool Blocked => Phase==EventPhase.Active;
        public bool Eligible => Trust<=Threshold && Permit;
        public bool CanInitiate => Phase==EventPhase.Waiting || Phase==EventPhase.Cancelled;

        internal NorthPass(WorldEvents world) : base(world)
        {
            relations=world.Relations;
            Open(WorldAction.None);
        }

        void Add(string code,string title,EventPhase phase,string reason,string result,
                 WorldAction action=WorldAction.None,int days=0,long until=0,int cause=0)
        {
            Record(new WorldEntry { parent=cause, code=code, title=title, phase=phase, reason=reason, result=result,
                action=action, trust=Trust, permit=Permit, place="Kuzey yolu", parties="Draven · Ravencroft" },days,until);
        }
        void Open(WorldAction action)
        {
            Add("D0","Geçiş anlaşmazlığı",EventPhase.Decision,
                $"Güven {Trust} ≤ {Threshold}. Geçiş izni Ravencroft’ta.",
                "İki gün içinde uzlaşma olmazsa ambargo başlar.",action,TalkDays);
            Incident=Latest.id;
        }
        public bool Initiate()
        {
            if(!CanInitiate || !Eligible)return false;
            Open(WorldAction.Initiate);
            return true;
        }
        public bool Mediate()=>Mediate(0);
        internal bool Mediate(int cause)
        {
            if(Phase!=EventPhase.Decision)return false;
            relations.PassTrust(Threshold+10,"Usta geçiş anlaşmasına aracılık etti.");
            Add("D0","Uzlaşma",EventPhase.Completed,"Usta geçiş anlaşmasına aracılık etti.",
                "Geçiş açık kaldı. Güven −60 oldu.",WorldAction.Mediate,cause:cause);
            Wait();
            return true;
        }

        public bool SetConditions(int trust,bool permit)=>SetConditions(trust,permit,0);
        internal bool SetConditions(int trust,bool permit,int cause)
        {
            if(trust< -100 || trust>100 || (trust==Trust && permit==Permit))return false;
            var before=Phase;
            string old=Permit?"Ravencroft":"Kale";
            string change=$"Güven {Trust} → {trust} · İzin {old} → {(permit?"Ravencroft":"Kale")}";
            relations.PassTrust(trust,cause==0?"Geçiş koşulları değişti.":trust>Trust?"Geçiş ücreti kabul edildi.":"Garnizonun itirazı desteklendi.");
            Permit=permit;
            if(before==EventPhase.Decision && !Eligible)
            {
                Add("D0","Görüşme iptal edildi",EventPhase.Cancelled,change,
                    "Gerekli koşul kalktı. Ambargo uygulanmadı.",WorldAction.Conditions,cause:cause);
                return true;
            }
            if(CanInitiate && Eligible){Open(WorldAction.Conditions);return true;}
            // Condition edits cannot extend a timer or bypass the lock.
            Add("F0","Koşullar güncellendi",before,change,
                before==EventPhase.Active?"Yürürlükteki ambargonun bitişi değişmedi.":
                before==EventPhase.Cooldown?"Tekrar süresi değişmedi.":
                before==EventPhase.Decision?"Görüşme süresi değişmedi.":"İki koşul birlikte sağlanmalı.",
                WorldAction.Conditions,until:Due,cause:cause);
            return true;
        }

        void Wait() => Add("D0","Geçiş açık",EventPhase.Waiting,"Önceki dosya kapandı.",
            "Yeniden başlatmak için yeni gerilim veya elle tetikleme gerekir.");

        internal override void Expire()
        {
            switch(Phase)
            {
                case EventPhase.Decision:
                    Add("D0","Görüşme sonuçsuz",EventPhase.Completed,"İki gün içinde uzlaşma olmadı.",
                        "Ravencroft sevkiyatı durdurma kararı aldı.");
                    Add("D1","Demir ambargosu",EventPhase.Active,"Görüşme süresi doldu.",
                        "Draven’a resmî sevkiyat yedi gün kapalı.",days:EmbargoDays);
                    break;
                case EventPhase.Active:
                    Add("D1","Ambargo kaldırıldı",EventPhase.Completed,"Yedi günlük süre doldu.",
                        "Resmî sevkiyat yeniden açıldı.");
                    Add("D1","Tekrar kilidi",EventPhase.Cooldown,"Ambargo sona erdi.",
                        "Aynı anlaşmazlık 30 gün açılamaz.",days:CooldownDays);
                    break;
                case EventPhase.Cooldown:
                    Wait();
                    break;
                default: throw new System.InvalidOperationException("Unscheduled phase");
            }
        }
        internal override bool Replay(WorldEntry e)
        {
            switch(e.action)
            {
                case WorldAction.Conditions:return SetConditions(e.trust,e.permit);
                case WorldAction.Mediate:return Mediate();
                case WorldAction.Initiate:return Initiate();
                default:return false;
            }
        }
    }
}
