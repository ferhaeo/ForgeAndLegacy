namespace ForgeAndLegacy
{
    // The indices correspond to the four lines on each character card.
    public enum StreetTopic { Greeting, Quay, Missing, Corrected }

    // One projection per world. Receive only after the courier delivers, including on replay.
    // Public knowledge is distinct from a witness, a private letter and the player's log.
    public sealed class TownSignals
    {
        int bridge;
        bool publicClaim,corrected;
        public bool SmithHeard {get;private set;}
        public bool MinerHeard {get;private set;}

        internal void Receive(NewsKind kind,int source,Arrival info)
        {
            if(kind==NewsKind.Hunter)
            {
                if(info.To==Party.Smiths)SmithHeard=true;
                if(info.To==Party.Miners)MinerHeard=true;
                return;
            }
            if(kind!=NewsKind.Allegation)return;
            if(info.To==Party.Guard && info.Evidence==Evidence.Witness && source>bridge)
            {
                bridge=source;
                publicClaim=corrected=false;
            }
            if(source!=bridge || info.To!=Party.People)return;
            if(info.Evidence==Evidence.Rumor)publicClaim=true;
            if(info.Evidence==Evidence.Correction)corrected=true;
        }

        public StreetTopic Bridge(int id,bool blocked)
        {
            if(blocked && bridge!=0)
            {
                if(corrected)return StreetTopic.Corrected;
                if(publicClaim || id==25)return StreetTopic.Missing;
            }
            return StreetTopic.Greeting;
        }

        // The five pilot voices also comment on trade, direct testimony and guild news.
        public string Aside(int id,CityDay city,StreetTopic topic)
        {
            switch(id)
            {
                case 8 when SmithHeard:
                    return "Eren hançerini bize gösterdi. Baban da son ağızda böyle hafifletirdi elini. Senin vuruşunu merak ettim.";
                case 9 when MinerHeard:
                    return "Eren’e hançer yapmışsın, öyle dediler. Çeliği iyiymiş. Bir gün de taşın altında denersin elini.";
                case 10 when city.Story==MarketStory.QuayFight:
                    return "Demir külçen hazırsa sabah ilanı değişmeden sat. Bugünkü fazladan "+city.Extra+" gümüşü yarın kimse vermez.";
                case 10 when city.Story==MarketStory.ScalesClosed:
                    return "Kantarı mühürlediler. Şimdi malımı arabada mı bekleteyim, adamlarıma ne diyeyim?";
                case 23 when city.Story==MarketStory.ScalesClosed:
                    return "Mührü ben vurdurdum. Eksik tartıdan kimin yevmiyesi kesiliyor sanıyorsun?";
                case 23 when city.Story==MarketStory.ScalesOpen:
                    return "İlya dirhemi buldu, Suna açığı kapattı. Bugün ilk arabayı kendi ellerimle tarttım.";
                case 25 when topic==StreetTopic.Missing:
                    return "Köprüdeydim. Arabalar yerinde. Sözüme güvenmek zorunda değilsin. Kronikler’deki mektuplarda sicile bak.";
                case 25 when topic==StreetTopic.Corrected:
                    return "Sicilin sureti sonunda halka ulaştı. Yük bulundu diye yol açılmadı ama. O başka mesele.";
                case 25 when city.Story==MarketStory.QuayFight:
                    return "İki yaralı taşıdım. Biri madenci, öteki tüccar. İkisinin de eli aynı renge boyanmıştı.";
                default:return null;
            }
        }
    }
}
