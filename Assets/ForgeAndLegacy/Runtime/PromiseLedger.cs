using System.Collections.Generic;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        readonly List<int> commissions=new();
        bool promisesOpen;
        int promiseIndex,memoryIndex;
        string dispatchNote="";

        void OpenPromises(int selected=-1)
        {
            promisesOpen=true;
            commissions.Clear();
            for(int i=0;i<Guilds.People;i++)
                if(personal[i].order.Open || personal[i].HasHistory)commissions.Add(i);
            commissions.Sort((a,b)=>
            {
                var l=personal[a];var r=personal[b];
                if(l.order.Open!=r.order.Open)return l.order.Open?-1:1;
                int n=l.order.Open?l.order.due.CompareTo(r.order.due):r.Last.at.CompareTo(l.Last.at);
                return n==0?a.CompareTo(b):n;
            });
            promiseIndex=Mathf.Max(0,commissions.IndexOf(selected));
            memoryIndex=0;
            dispatchNote="";
        }
        static string Outcome(Impression kind)=>kind switch
        {
            Impression.Delivered=>"Teslim edildi",
            Impression.Helped=>"Hediye edildi",
            Impression.Missed=>"Süresi geçti",
            Impression.Overpriced=>"Ücret kabul edilmedi",
            _=>"Bekliyor"
        };
        bool SendOrder(int id)
        {
            var order=personal[id].order;
            if(Outside || !personal.Deliver(id,hud.Clock.Events,Book,hud.Purse))return false;
            if(order.payment>0)StorySale(order.item);
            var recipient=Guilds.Name(id);
            dispatchNote=recipient+" için "+Goods(order.item,order.amount)+" gönderdim. "+
                (order.payment==0?"Karşılık istemedim.":order.payment+" gümüş aldım.");
            Remember(dispatchNote);
            Sound("Ring",.15f);
            RefreshBook();
            var receiptText=dispatchNote;
            OpenPromises(id);
            dispatchNote=receiptText;
            return true;
        }

        void PromisesPage(float x,float y)
        {
            Panel(x+16,y+68,331,535,paper);
            Fit(x+36,y+82,285,53,"Verdiğim sözler",linen,32,Face.Menu);
            Panel(x+36,y+143,289,1,rule);
            float rx=x+359;
            Paper(rx,y+68,665,535);
            if(commissions.Count==0)
            {
                Fit(x+37,y+162,278,149,"Henüz kimseye söz vermedim. Önce meydandaki ustalara uğrayayım.",gold,23,Face.Prose);
                Icon(Catalog.Get(Ware.Hammer).Icon,rx+266,y+136,132);
                Fit(rx+48,y+280,569,78,"İlk siparişim",sepia,44,Face.Menu,Center);
                Fit(rx+70,y+367,525,132,Hint("Gündüz pazara git. Birine yaklaş, R ile konuş ve “İşin var mı?” diye sor. Anlaşırsanız ürün, ücret ve teslim saati buraya yazılır."),sepia,22,Face.Prose,Center);
                Fit(x+23,y+624,988,28,"Söz vermeden vazgeçersen kimse sana gücenmez.",muted,17);
                return;
            }
            int first=promiseIndex/5*5;
            for(int i=first;i<commissions.Count && i<first+5;i++)
            {
                var state=personal[commissions[i]];
                float row=y+154+(i-first)*77;
                var box=new Rect(x+25,row,312,72);
                bool active=i==promiseIndex;
                if(active || box.Contains(Event.current.mousePosition))Panel(box.x,row,312,72,active?copperInk:raised);
                if(active)Panel(box.x,row,3,72,gold);
                GUI.DrawTexture(new Rect(x+40,row+11,40,50),room.Crest(Guilds.Of(state.id)));
                Fit(x+94,row+4,239,32,Guilds.Name(state.id),linen,21,Face.Book);
                Fit(x+94,row+36,239,30,state.order.Open?DateOf(state.order.due):Outcome(state.Last.what),
                    state.order.Open?gold:state.Last.what==Impression.Missed?rust:muted,17);
                if(GUI.Button(box,GUIContent.none,GUIStyle.none))
                {
                    promiseIndex=i;memoryIndex=0;dispatchNote="";return;
                }
            }
            if(commissions.Count>5)
            {
                if(Press(x+30,y+548,144,40,"Önceki",false,first>0)){promiseIndex=first-5;memoryIndex=0;dispatchNote="";return;}
                if(Press(x+181,y+548,151,40,"Sonraki",false,first+5<commissions.Count)){promiseIndex=first+5;memoryIndex=0;dispatchNote="";return;}
            }

            int id=commissions[promiseIndex];
            var p=personal[id];
            var job=p.order;
            bool open=job.Open;
            var last=open?default:p.past[p.past.Count-1-memoryIndex];
            var product=open?job.item:last.item;
            int qty=open?job.amount:last.amount;
            int cost=open?job.payment:last.payment;
            float col=rx+46;
            Fit(col,y+92,575,29,open?"TESLİM SÖZÜ":"ESKİ İŞLER",ochre,17,Face.Book,Center);
            Fit(col,y+122,575,61,Guilds.Name(id),sepia,42,Face.Menu,Center);
            Panel(col,y+191,573,1,stroke);
            Icon(Catalog.Get(product).Icon,col,y+205,122);
            Fit(col+145,y+208,423,54,Goods(product,qty),sepia,29,Face.Book);
            Fit(col+145,y+261,423,46,(open?"Anlaşılan ücret":last.what==Impression.Delivered?"Aldığım ücret":"Konuşulan ücret")+"    ·    "+Pay(cost),ochre,21);
            Panel(col,y+339,573,1,stroke);
            if(open)
            {
                Fit(col,y+354,574,42,"Son teslim    ·    "+DateOf(job.due),sepia,23,Face.Book,Center);
                long left=job.due-minuteNow;
                Fit(col,y+401,574,33,(left==0?"Son dakika":DurationOf(left)+" kaldı")+"    ·    Depoda "+Book.Count(product)+" adet",ochre,18,Face.Prose,Center);
                bool ready=!Outside && Book.Count(product)>=qty;
                string help=Outside?"Göndermek için atölyeye dön.":ready?"Teslim ettiğinde ürün depodan çıkar.":
                    Book.Offered(product)>0?"Satış rafındaki ürünü önce depoya geri al.":"Eksik ürünü üretip depoya koy.";
                Fit(col,y+449,573,42,help,sepia,19,Face.Prose,Center);
                if(Press(col,y+514,246,54,"Üretim planı"))
                {
                    promisesOpen=false;
                    Browse(Page.Plan,product);
                    return;
                }
                if(Press(col+258,y+514,315,54,cost==0?"Bedelsiz gönder":"Teslim et    ·    "+Pay(cost),true,ready))
                {
                    if(!SendOrder(id))dispatchNote="Teslim edilemedi. Depo ile kasayı kontrol et.";
                    return;
                }
            }
            else
            {
                Fit(col,y+353,574,53,Outcome(last.what)+"    ·    "+DateOf(last.at),sepia,22,Face.Book,Center);
                string detail=last.what switch
                {
                    Impression.Helped=>"İşini gördüm, para almadım.",
                    Impression.Delivered=>"Söz verdiğim vakitte gönderdim.",
                    Impression.Overpriced=>"İki katını istedim. Anlaşamadık.",
                    _=>"Yetiştiremedim. Benden beklediği iş yarım kaldı."
                };
                Fit(col,y+415,574,74,detail,ochre,25,Face.Prose,Center);
                if(p.past.Count>1)
                {
                    if(Press(col,y+519,277,45,"Daha eski",false,memoryIndex+1<p.past.Count))memoryIndex++;
                    if(Press(col+294,y+519,277,45,"Daha yeni",false,memoryIndex>0))memoryIndex--;
                }
            }
            Fit(x+22,y+622,985,31,dispatchNote.Length==0?"Teslim süresi üretimde, yolda ve dinlenirken de ilerler.":dispatchNote,
                dispatchNote.Length==0?muted:gold,17);
        }
    }
}
