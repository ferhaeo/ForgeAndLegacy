using System;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public enum NewsKind { Sale, Order, Hunter, Talks, Allegation, Secret }
    public enum Evidence { Rumor, Witness, Receipt, Correction }
    public readonly struct Arrival
    {
        public readonly long At;
        public readonly Party From, To;
        public readonly int Confidence, Change;
        public readonly Evidence Evidence;
        internal Arrival(long at,Party from,Party to,int confidence,Evidence evidence,int change)
        { At=at; From=from; To=to; Confidence=confidence; Evidence=evidence; Change=change; }
    }

    public sealed class Report
    {
        public readonly int Id;
        public readonly long At;
        public readonly NewsKind Kind;
        public readonly string Title, Witness;
        public readonly Party Origin;
        public readonly bool Observed;
        public int Decision {get;internal set;}
        public bool Corrected {get;internal set;}
        public IReadOnlyList<Arrival> Trail {get;}
        readonly List<Arrival> trail=new List<Arrival>();
        readonly int[] known=new int[Fellowship.Count];
        public int Confidence(Party p)=>known[(int)p];
        internal Report(WorldEntry e, NewsKind kind, string title,Party origin,string witness)
        {
            Id=e.id; At=e.at; Kind=kind; Origin=origin; Title=title; Witness=witness;
            Observed=e.observed;
            Trail=trail.AsReadOnly();
        }
        internal void Accept(Arrival arrival)
        {
            known[(int)arrival.To]=arrival.Confidence;
            if(arrival.Evidence==Evidence.Correction)Corrected=true;
            trail.Add(arrival);
        }
    }

    // Rebuilt from stable source IDs, absolute minutes and recorded observations.
    // No scene queries, dice rolls or grants of goods during replay.
    public sealed class NewsDesk
    {
        readonly WorldEvents world;
        readonly List<Report> reports=new List<Report>();
        readonly Dictionary<int,Report> byId=new Dictionary<int,Report>();
        public IReadOnlyList<Report> Reports {get;}
        public TownSignals Town {get;}=new TownSignals();
        public int Pending=>mail.Count;
        public int Revision {get;private set;}
        Report latestReport;
        Party latestRecipient;
        int latestChange;
        public string LastHeadline=>Headline(Fellowship.Name);
        public string Headline(Func<Party,string> name)=>latestReport==null?null:
            latestReport.Title+"    •    "+name(latestRecipient)+(latestChange==0?"":latestChange>0?" +"+latestChange:" "+latestChange);
        internal NewsDesk(WorldEvents world)
        {
            this.world=world;
            Reports=reports.AsReadOnly();
        }
        readonly struct Letter
        {
            public readonly Report Report;
            public readonly Arrival Info;
            public readonly int Cause;
            public Letter(Report report,Arrival info,int cause){Report=report;Info=info;Cause=cause;}
        }
        // The queues are short. Equal deadlines keep dispatch order.
        readonly List<Letter> mail=new List<Letter>();
        internal long Due=>mail.Count>0?mail[0].Info.At:0;
        public long NextFor(Report report)
        {
            foreach(var letter in mail)if(letter.Report==report)return letter.Info.At;
            return 0;
        }
        Report Start(WorldEntry e,NewsKind kind,string title,Party origin,string person)
        {
            var report=new Report(e,kind,title,origin,person);
            byId.Add(e.id,report);
            reports.Add(report);
            Send(report,Party.Smith,origin,100,0,Evidence.Witness);
            return report;
        }

        void Send(Report report,Party from,Party to,int confidence,int delay,Evidence proof,int change=0,int cause=0)
        {
            var letter=new Letter(report,new Arrival(world.Minute+delay,from,to,confidence,proof,change),cause==0?report.Id:cause);
            if(delay==0){Receive(letter);return;}
            int i=mail.Count;
            while(i>0 && mail[i-1].Info.At>letter.Info.At)i--;
            mail.Insert(i,letter);
        }
        internal void Deliver()
        {
            while(mail.Count>0 && Due==world.Minute)
            {
                var letter=mail[0];
                mail.RemoveAt(0);
                Receive(letter);
            }
        }
        void Receive(Letter letter)
        {
            var r=letter.Report;
            var a=letter.Info;
            int previous=r.Confidence(a.To);
            if(previous>=a.Confidence || (a.From!=Party.Smith && r.Confidence(a.From)==0))return;
            int change=0;
            if(previous<70 && a.Confidence>=70 && a.Evidence!=Evidence.Rumor && a.Change!=0)
                change=world.Relations.React(a.To,a.Change,r.Title,letter.Cause);
            r.Accept(new Arrival(world.Minute,a.From,a.To,a.Confidence,a.Evidence,change));
            Town.Receive(r.Kind,r.Id,a);
            latestReport=r;latestRecipient=a.To;latestChange=change;
            Revision++;
        }
        internal void Observe(WorldEntry e)
        {
            Report report;
            if(e.action==WorldAction.Disclose)
            {
                var source=byId[e.parent];
                source.Decision=e.id;
                report=Start(e,NewsKind.Secret,"Kül’e verilen suret",Party.BlackMarket,e.observed?"Avcı Eren":"Tanık yok");
                world.Relations.React(Party.BlackMarket,6,"Kül teslimat suretini aldı.",e.id);
                if(!e.observed)return;
                Send(report,Party.Smith,Party.Adventurers,100,0,Evidence.Witness);
                Send(report,Party.Adventurers,Party.Guard,90,45,Evidence.Witness,-4);
                if(source.Origin!=Party.Guard)
                    Send(report,Party.Guard,source.Origin,82,90,Evidence.Witness,-8);
                return;
            }
            if(e.action==WorldAction.Publish)
            {
                report=byId[e.parent];
                report.Decision=e.id;
                if(report.Kind==NewsKind.Allegation)
                {
                    Send(report,Party.Guard,Party.Valen,100,30,Evidence.Correction,3,e.id);
                    Send(report,Party.Valen,Party.Aldren,95,60,Evidence.Correction,0,e.id);
                    Send(report,Party.Valen,Party.People,90,90,Evidence.Correction,0,e.id);
                }
                else
                {
                    Send(report,report.Origin,Party.Aldren,98,60,Evidence.Receipt,2,e.id);
                    Send(report,Party.Aldren,Party.Smiths,88,120,Evidence.Receipt,1,e.id);
                }
                return;
            }
            if(e.code=="D1" && e.phase==EventPhase.Active)
            {
                report=Start(e,NewsKind.Allegation,"Köprüdeki kayıp demir",Party.Guard,"Köprü eri Narin");
                Send(report,Party.Guard,Party.People,42,30,Evidence.Rumor);
                Send(report,Party.People,Party.Aldren,31,75,Evidence.Rumor);
                Send(report,Party.Aldren,Party.Valen,24,120,Evidence.Rumor);
                return;
            }
            if(e.action!=WorldAction.Relation)return;
            switch(e.deed)
            {
                case Deed.Sale:
                    report=Start(e,NewsKind.Sale,"Çarşıdaki ilk satış",Party.People,"Fırıncı Ela");
                    Send(report,Party.People,Party.Merchants,56,45,Evidence.Rumor);
                    Send(report,Party.Merchants,Party.Aldren,38,105,Evidence.Rumor);
                    break;
                case Deed.Hunter:
                    report=Start(e,NewsKind.Hunter,"Hançer Eren’e ulaştı",Party.Adventurers,"Avcı Eren");
                    Send(report,Party.Adventurers,Party.Smiths,90,60,Evidence.Witness,3);
                    Send(report,Party.Smiths,Party.Miners,56,150,Evidence.Rumor);
                    break;
                case Deed.Delivery:
                case Deed.GuardOrder:
                case Deed.CastleOrder:
                    int slot=e.deed==Deed.Delivery?0:e.deed==Deed.GuardOrder?1:2;
                    string product=Catalog.Get(Ledger.Request(1+e.at/WorldEvents.Day,slot)).Name;
                    report=Start(e,NewsKind.Order,product+" teslimatı",e.source,
                        e.source==Party.Merchants?"Veznedar Suna":e.source==Party.Guard?"Köprü eri Narin":"Yüzbaşı Daren");
                    Send(report,e.source,Party.Aldren,54,45,Evidence.Rumor);
                    Send(report,Party.Aldren,Party.People,36,105,Evidence.Rumor);
                    break;
                case Deed.Garrison:
                case Deed.Toll:
                case Deed.Accord:
                    report=Start(e,NewsKind.Talks,"Kuzey Yolu görüşmesi",Party.Draven,"Daren ve Orven");
                    Send(report,Party.Draven,Party.Ravencroft,100,0,Evidence.Witness);
                    if(e.deed==Deed.Accord)Send(report,Party.Draven,Party.Valen,100,0,Evidence.Witness);
                    Send(report,Party.Draven,Party.Guard,85,60,Evidence.Receipt);
                    Send(report,Party.Ravencroft,Party.Miners,54,90,Evidence.Rumor);
                    break;
            }
        }

        public bool Open(Report report)=>report!=null && report.Decision==0 &&
            (report.Kind==NewsKind.Sale || report.Kind==NewsKind.Order || report.Kind==NewsKind.Allegation) &&
            world.Minute<report.At+WorldEvents.Day;
        public bool Publish(int id)=>Choose(id,false,false);
        public bool Disclose(int id,bool observed)=>Choose(id,true,observed);
        bool Choose(int id,bool hidden,bool observed)
        {
            if(!byId.TryGetValue(id,out var report) || !Open(report) || (hidden && report.Kind!=NewsKind.Order))return false;
            bool correction=report.Kind==NewsKind.Allegation;
            world.Append(new WorldEntry {
                parent=id, phase=EventPhase.Completed, observed=observed, code=hidden?(observed?"N3":"N2"):"N1",
                action=hidden?WorldAction.Disclose:WorldAction.Publish,
                title=hidden?"Gizli suret":correction?"Sicil karşılaştırması":"Mühürlü makbuz",
                reason=report.Title, result=hidden?(observed?"Eren gördü.":"Tanık yok."):"Haberci yola çıktı.",
                place=hidden?"Atölye":"Cadia",parties=hidden?"Usta · Arka Pazar":correction?"Narin · Valen":"Usta · Aldren"
            });
            return true;
        }
    }
}
