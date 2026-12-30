using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        Bin source;
        int lotIndex;
        static readonly string[] bins={"Çanta","Sandık","Araba","Depo"};
        void MiningBook(float x,float y)
        {
            var bag=Ores.Bag;
            var mill=Book.mill;
            if(Bins(source)==null){source=Bin.Pack;lotIndex=0;}
            Panel(x,y,232,490,paper);
            Panel(x+242,y,389,490,new Color(.042f,.033f,.026f));
            Panel(x+641,y,367,490,paper);
            Label(x+15,y+10,210,"KAZMALAR    /    Z",gold,16,Face.Book);
            for(int j=0;j<2;j++)
            {
                float top=y+46+j*72;
                int life=Mine.durability[j],max=j==0?36:18;
                if(Press(x+15,top,201,39,(j==0?"Usta":"Yedek")+"     "+life+" / "+max,j==Mine.active))
                    Mine.active=j;
                Panel(x+15,top+44,201,5,raised);
                Panel(x+15,top+44,201f*life/max,5,life<7?rust:sage);
            }
            bool rescue=Mine.Life==0 && hud.Purse.Balance<Mine.RepairPrice;
            string fix=rescue?"Ücretsiz bile   +6":"Onar    /    "+Mine.RepairPrice+" g.";
            if(Press(x+15,y+190,201,39,Outside?"Atölyede onar":fix,false,!Outside && Mine.RepairPrice>0))
                Report(Mine.Repair(hud.Purse)?"Kazma onarıldı.":"Bakiye yetersiz.");
            if(Press(x+15,y+235,201,35,"Depodan yeni kazma",false,!Outside && Book.Count(Ware.Pick)>0 && Mine.RepairPrice>0,16))
            {
                Book.stock[(int)Ware.Pick]--;Mine.durability[Mine.active]=Mine.Capacity;
                Report("Eski kazmanın yerine depodaki kazmayı aldın.");
            }
            Label(x+15,y+286,209,"YOL HEDEFİ",gold,16,Face.Book);
            for(int i=0;i<3;i++)
            {
                int place=Gallery.Waypoint(i);
                if(Press(x+15,y+323+46*i,201,39,Cadia.Names[place],headingIndex==place))
                {
                    seekPost=false;tale.tracking=0;
                    headingIndex=place;
                    Report("Hedef   /   "+Cadia.Names[place]+"    •    Vadide M ile haritayı aç.");
                }
            }
            float a=x+253;
            for(int i=0;i<4;i++)
            {
                Bin bin=(Bin)i;
                if(Press(a+92*i,y+12,89,37,bins[i],source==bin,Bins(bin)!=null,17))
                {source=bin;lotIndex=0;}
            }
            var lots=Bins(source);
            int n=lots.items.Count;
            lotIndex=Mathf.Clamp(lotIndex,0,Mathf.Max(n-1,0));
            int start=lotIndex/5*5;
            string load=source switch {
                Bin.Pack=>bag.Weight/1000+" / "+bag.Capacity/1000+" kg",
                Bin.Wagon=>3*n+" / 60 kg",
                Bin.Chest=>3*n+" / 36 kg",
                _=>3*n+" kg"
            };
            Label(a,y+62,205,"CEVHER    /    "+n+" yük",gold,16,Face.Book);
            Label(a+193,y+60,169,load,linen,18,Face.Hud,Right);
            if(n==0)
            {
                Icon(32,a+129,y+133,103);
                Label(a,y+251,365,"Burada cevher yok",linen,23,Face.Hud,Center);
                Label(a,y+292,365,"Bir damara yaklaş ve üç kez vur.",muted,18,Face.Prose,Center);
            }
            for(int i=start;i<n && i<start+5;i++)
            {
                var lot=lots.items[i];
                float top=y+101+(i-start)*65;
                var box=new Rect(a,top,365,59);
                Panel(a,top,365,59,lotIndex==i?copperInk:box.Contains(Event.current.mousePosition)?raised:paper);
                Icon(Catalog.Get(lot.ore).Icon,a+4,top+3,51);
                Label(a+63,top+4,226,Catalog.Get(lot.ore).Name,linen,19,Face.Book);
                Label(a+63,top+30,230,"3 kg    /    "+lot.grams+" g saf",muted,15);
                Label(a+275,top+11,75,"%"+lot.Percent,gold,21,Face.Hud,Right);
                if(GUI.Button(box,GUIContent.none,GUIStyle.none))lotIndex=i;
            }
            if(Press(a,y+438,99,35,"Önceki",false,start>0,16))lotIndex=start-5;
            if(Press(a+265,y+438,99,35,"Sonraki",false,start+5<n,16))lotIndex=start+5;
            Label(a+102,y+442,157,n==0?"—":(start/5+1)+" / "+((n+4)/5),muted,16,Face.Hud,Center);

            float b=x+657;
            Label(b,y+11,331,"USTANIN HESABI",gold,16,Face.Book);
            Label(b,y+48,331,$"Kömür   {Book.Count(Ware.Coal)}    •    Ocak payı   {mill.starterFuel}",linen,18);
            Label(b,y+78,331,$"Cüruf   {mill.slag} g    /    Kayıp   {mill.loss} g",muted,16);
            Panel(b,y+114,332,1,hairline);
            if(n==0)
            {
                Label(b,y+138,331,"Kalan saf metal",linen,21,Face.Book);
                for(int k=0;k<4;k++)
                    Label(b,y+181+k*32,331,Catalog.Get(Ware.CopperBar+k).Name+"    /    "+mill.residue[k]+" g",muted,17,Face.Book);
                Label(b,y+323,331,"2.000 g birikince külçe dökülür.",gold,17,Face.Prose);
                Label(b,y+369,331,"Galerinin girişinde sandığa eriş.",linen,17,Face.Prose);
                Label(b,y+399,331,"Atölye önünde J ile arabayı çek.",linen,17,Face.Prose);
                Label(b,y+429,331,"Yükleri kaynaktan seçip aktar.",linen,17,Face.Prose);
                return;
            }
            var chosen=lots.items[lotIndex];
            bool gem=chosen.ore==Ware.Diamond;
            int units=mill.Output(chosen),cost=gem?0:Catalog.Get(Ware.Coal).Value;
            int value=units*Catalog.Get(chosen.Product).Value;
            int left=gem?0:mill.Remainder(chosen.ore)+chosen.Yield()-2000*units;
            Label(b,y+126,331,gem?"Kesim    /    1 işlenmiş elmas":$"Döküm    /    {units} külçe   +   {left} g",linen,21);
            Label(b,y+162,331,$"Verim   {chosen.Yield()} g    •    Yakıt   {(gem?0:1)} kömür",muted,17);
            Label(b,y+192,331,$"Yakıt maliyeti   {cost} g.    •    Satış   {value} g.",muted,17);
            Label(b,y+221,331,$"Yakıt sonrası gelir    {value-cost} gümüş",gold,18);
            if(Press(b,y+268,162,38,"Öne al",false,lotIndex>0,17))
            {lots.Prioritize(lotIndex);lotIndex=0;Report("Bu yük ilk işlenecek.");return;}
            if(Press(b+169,y+268,162,38,"Harmanla",false,!gem && lots.Count(chosen.ore)>1,17))
            {lots.Blend(chosen.ore);Report("Seçili yerdeki aynı tür cevherlerin saflığı dengelendi.");return;}
            Label(b,y+322,330,"SEÇİLİ 3 KG YÜKÜ AKTAR",gold,15,Face.Book);
            for(int i=0;i<4;i++)
            {
                Bin to=(Bin)i;
                if(Press(b+i%2*169,y+356+i/2*50,162,42,bins[i],false,to!=source && Bins(to)!=null))
                {
                    bool ok=Transfer(source,to,lotIndex);
                    Report(ok?"3 kg aktarıldı    /    "+bins[i]:"Hedefte yeterli yer yok.",ok);
                    return;
                }
            }
        }
    }
}
