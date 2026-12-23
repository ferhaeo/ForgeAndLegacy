using System;
using static ForgeAndLegacy.Ware;

namespace ForgeAndLegacy
{
    // Persistent IDs in the workshop ledger. Only append new entries.
    public enum Ware
    {
        ShortSword, LongSword, GreatSword, Sabre, Dagger, Axe, Spear, WarHammer,
        Helmet, Breastplate, Gloves, Greaves, Mail, Round, Kite, Shield,
        Pick, Hammer, Chisel, Blade, Grip, Guard, Pommel,
        Wood, Coal, Hide, Cloth, Copper, Iron, Silver, Gold, Diamond,
        CopperBar, IronBar, SilverBar, GoldBar, Steel, Gemstone
    }

    public readonly struct Need
    {
        public readonly Ware Id;
        public readonly int Units;
        public Need(Ware id,int units=1) { Id=id; Units=units; }
    }

    public sealed class Item
    {
        public readonly Ware Id;
        public readonly int Group, Icon, Value, Minutes;
        public readonly string Name, Source;
        public readonly Need[] Inputs;
        public bool Supplied => Group==6;
        public Item(Ware id,int group,int icon,string name,int value,string source,int minutes,params Need[] inputs)
        {
            Id=id; Group=group; Icon=icon; Name=name; Value=value; Source=source;
            Minutes=minutes; Inputs=inputs;
        }
    }

    public static class Catalog
    {
        public static readonly string[] Groups={"Kılıçlar","Diğer silahlar","Zırhlar","Kalkanlar","Aletler","Parçalar","Sarf malzemesi","Madenler","İşlenmiş"};
        public static readonly Item[] All={
            new(ShortSword,0,0,"Kısa kılıç",165,"Montaj",35,new Need(Blade),new Need(Grip),new Need(Guard)),
            new(LongSword,0,1,"Uzun kılıç",245,"Montaj",55,new Need(Blade),new Need(Grip),new Need(Guard),new Need(Pommel)),
            new(GreatSword,0,2,"Çift elli kılıç",360,"Montaj",80,new Need(Blade),new Need(Steel),new Need(Grip,2),new Need(Guard),new Need(Pommel)),
            new(Sabre,0,3,"Pala",215,"Montaj",55,new Need(Steel,2),new Need(Grip),new Need(Guard)),
            new(Dagger,1,4,"Hançer",75,"Örs",30,new Need(IronBar),new Need(Grip)),
            new(Axe,1,5,"Savaş baltası",108,"Örs",45,new Need(IronBar,2),new Need(Wood),new Need(Hide)),
            new(Spear,1,6,"Mızrak",65,"Montaj",25,new Need(IronBar),new Need(Wood,2),new Need(Hide)),
            new(WarHammer,1,7,"Savaş çekici",140,"Örs",60,new Need(Steel),new Need(IronBar),new Need(Wood)),
            new(Helmet,2,8,"Miğfer",104,"Örs",50,new Need(IronBar,2),new Need(Hide),new Need(Cloth)),
            new(Breastplate,2,9,"Göğüslük",315,"Örs",120,new Need(Steel,3),new Need(Hide,2),new Need(Cloth,2)),
            new(Gloves,2,10,"Eldiven",72,"Örs",40,new Need(IronBar),new Need(Hide,2)),
            new(Greaves,2,11,"Bacaklık",124,"Örs",60,new Need(IronBar,2),new Need(Hide,2),new Need(Cloth)),
            new(Mail,2,12,"Zincir zırh",234,"Montaj",180,new Need(IronBar,4),new Need(Cloth,2),new Need(Hide)),
            new(Round,3,13,"Ahşap kalkan",42,"Montaj",35,new Need(Wood,3),new Need(Hide)),
            new(Kite,3,14,"Demirli kalkan",92,"Montaj",50,new Need(IronBar),new Need(Wood,3),new Need(Hide)),
            new(Shield,3,15,"Çelik kalkan",185,"Örs",75,new Need(Steel,2),new Need(Hide)),
            new(Pick,4,16,"Kazma",80,"Örs",40,new Need(IronBar,2),new Need(Wood)),
            new(Hammer,4,17,"Çekiç",46,"Örs",25,new Need(IronBar),new Need(Wood)),
            new(Chisel,4,18,"Keski",42,"Bileme",20,new Need(IronBar),new Need(Coal)),
            new(Blade,5,21,"Kılıç namlusu",83,"Örs",55,new Need(Steel),new Need(Coal)),
            new(Grip,5,22,"Kabza",19,"Montaj",15,new Need(Wood),new Need(Hide)),
            new(Guard,5,23,"Balçak",34,"Örs",20,new Need(IronBar)),
            new(Pommel,5,24,"Kabza başı",32,"Örs",20,new Need(CopperBar)),
            new(Wood,6,26,"Odun",3,"Tüccar",0),
            new(Coal,6,27,"Odun kömürü",4,"Tüccar",0),
            new(Hide,6,28,"Deri",7,"Tüccar",0),
            new(Cloth,6,29,"Kumaş",5,"Tüccar",0),
            new(Copper,7,31,"Bakır cevheri",12,"Bakır ve Demir madenleri",0),
            new(Iron,7,32,"Demir cevheri",15,"Demir Madeni",0),
            new(Silver,7,33,"Gümüş cevheri",32,"Bakır ve Derin madenleri",0),
            new(Gold,7,34,"Altın cevheri",60,"Demir ve Derin madenleri",0),
            new(Diamond,7,35,"Ham elmas",90,"Derin Maden",0),
            new(CopperBar,8,36,"Bakır külçesi",22,"Ocak",15,new Need(Copper),new Need(Coal)),
            new(IronBar,8,37,"Demir külçesi",25,"Ocak",15,new Need(Iron),new Need(Coal)),
            new(SilverBar,8,38,"Gümüş külçesi",52,"Ocak",20,new Need(Silver),new Need(Coal)),
            new(GoldBar,8,39,"Altın külçesi",95,"Ocak",25,new Need(Gold),new Need(Coal)),
            new(Steel,8,40,"Çelik külçesi",48,"Ocak",35,new Need(IronBar),new Need(Coal,2)),
            new(Gemstone,8,35,"İşlenmiş elmas",148,"Bileme",65,new Need(Diamond))
        };

        public static Item Get(Ware id)=>All[(int)id];
    }
}
