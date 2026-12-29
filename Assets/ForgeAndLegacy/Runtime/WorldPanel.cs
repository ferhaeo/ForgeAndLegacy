using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        int eventOffset;
        static readonly string[] PhaseNames={"Beklemede","Karar bekliyor","Aktif","Tamamlandı","İptal edildi","Tekrar kilidi"};
        static readonly string[] ActionNames={"Dünya","Koşul ayarı","Usta arabulucu","Elle başlatıldı","İlişkiler","Belge gönderildi","Gizli paylaşım"};
        static string DateOf(long m) => $"Gün {1+m/1440}  ·  {m/60%24:00}.{m%60:00}";
        static string DurationOf(long m) => $"{m/1440} gün  {m/60%24:00} sa  {m%60:00} dk";

        void AdvanceWorld(int days)
        {
            if(!admin || (days!=1 && days!=7 && days!=30))return;
            float seconds=days*2880f;
            var world=hud.Clock.Events;
            int old=world.History.Count;
            hud.Clock.Advance(seconds);
            Journey.Tick(seconds);
            Ores.Tick(seconds);
            RefreshVeins();
            eventOffset=0;
            adminNote=$"{days} gün geçti. Deftere {world.History.Count-old} yeni kayıt işlendi.";
        }

        void WorldPanel(float x,float y)
        {
            var world=hud.Clock.Events;
            var pass=world.Pass;
            var log=world.History;
            bool talks=pass.Phase==EventPhase.Decision;
            float right=x+414;
            Panel(x+400,y+3,1,285,rule);
            Label(x,y,389,"KUZEY YOLU    /    "+DateOf(world.Minute),gold,16);
            Label(x,y+27,382,pass.Blocked?"Demir ambargosu":talks?"Geçiş anlaşmazlığı":"Geçiş açık",linen,27,Face.Book);
            Label(x,y+71,386,PhaseNames[(int)pass.Phase]+(pass.Due>0?"   ·   "+DurationOf(pass.Remaining):"   ·   Yeni gerilim bekleniyor"),rust,17,Face.Prose);
            Label(x,y+102,380,$"Draven → Ravencroft    {pass.Trust}     /     Eşik  −70",muted,17);
            if(Press(x,y+135,63,36,"−10",false,pass.Trust>-100))ChangePass(Mathf.Max(-100,pass.Trust-10),pass.Permit);
            if(Press(x+71,y+135,63,36,"+10",false,pass.Trust<100))ChangePass(Mathf.Min(100,pass.Trust+10),pass.Permit);
            if(Press(x+142,y+135,240,36,pass.Permit?"İzin   ·   Ravencroft":"İzin   ·   Kale",pass.Permit))ChangePass(pass.Trust,!pass.Permit);
            if(Press(x,y+180,188,40,"Uzlaşma sağla",talks,talks))
            {
                pass.Mediate();
                eventOffset=0;
                adminNote="Anlaşma imzalandı. Ambargo önlendi.";
            }
            if(Press(x+196,y+180,186,40,"Olayı başlat",pass.CanInitiate,pass.CanInitiate))
            {
                if(pass.Eligible)pass.Initiate();
                else pass.SetConditions(-75,true);
                eventOffset=0;
                adminNote="Yeni gerilim başlatıldı. İki gün içinde arabuluculuk yapabilirsin.";
            }
            if(Press(x,y+236,122,42,"+1 gün"))AdvanceWorld(1);
            if(Press(x+130,y+236,122,42,"+7 gün"))AdvanceWorld(7);
            if(Press(x+260,y+236,122,42,"+30 gün"))AdvanceWorld(30);

            int n=log.Count-1-Mathf.Clamp(eventOffset,0,log.Count-1);
            var e=log[n];
            Label(right,y,385,$"OLAY DEFTERİ     /     {n+1} / {log.Count}",gold,16);
            Label(right,y+29,386,$"#{e.id}   {e.code}  ·  {e.title}",linen,22,Face.Book);
            Label(right,y+66,386,DateOf(e.at)+"   ·   "+PhaseNames[(int)e.phase],rust,16,Face.Prose);
            Label(right,y+94,386,e.parties+"   /   "+e.place,muted,16,Face.Prose);
            Label(right,y+122,386,e.reason,linen,17,Face.Prose);
            Label(right,y+149,386,e.result,linen,17,Face.Prose);
            Label(right,y+181,386,ActionNames[(int)e.action]+(e.until>0?"    /    Bitiş  "+DateOf(e.until):""),gold,16,Face.Prose);
            Label(right,y+207,386,(e.parent>0?"Neden  #"+e.parent:"Bağımsız kayıt")+
                (n+1<log.Count?"     →     Sonraki  #"+log[n+1].id:"     /     Son kayıt"),muted,15);
            if(Press(right,y+236,122,42,"Önceki",false,n>0))eventOffset++;
            if(Press(right+132,y+236,122,42,"Sonraki",false,n<log.Count-1))eventOffset--;
            if(Press(right+264,y+236,122,42,"En yeni",false,n<log.Count-1))eventOffset=0;
        }

        void ChangePass(int trust,bool permit)
        {
            var pass=hud.Clock.Events.Pass;
            pass.SetConditions(trust,permit);
            eventOffset=0;
            adminNote=pass.Latest.result;
        }
    }
}
