using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        public Craft Journey = new Craft();
        public bool Outside => Position.x>Cadia.Origin-Cadia.Half-10;
        public int[] hits = new int[Cadia.Mines.Length];
        public double[] returns = new double[Cadia.Mines.Length];
        PrototypeHud hud;
        float pace=1, energy=100, swing, noticeTime, autoTime;
        string notice="";
        bool menu;
        int target=-1;
        bool Near(float x,float z,float distance=1.55f) =>
            (new Vector2(Position.x-x,Position.z-z)).sqrMagnitude <= distance*distance;
        bool Door => Outside ? Near(Cadia.Door.x,Cadia.Door.z,3.35f) : Near(0,-3.5f,1.35f);
        bool Buyer => Near(BuyerPosition.x,BuyerPosition.z,1.53f);
        bool Anvil => Near(-.68f,.22f,1.43f);
        bool Water => Near(-3.7f,.21f,1.7f);
        bool Wheel => Near(3.7f,.21f,1.7f);

        void SetupJourney()
        {
            hud=GetComponent<PrototypeHud>();
            // Start the fixture at the first playable minute, also for a loaded legacy world.
            hud.Clock.BindShop(roster,Book);
            hud.Clock.Shop.seed=new System.Random().Next(1,int.MaxValue);
            room.ShopFittings();
            intro=!Application.isEditor && !System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-cadiaCheck");
            RenderSettings.fog=false;
            SoundSetup();
            UpdateTools();
        }
        public void Warp(Vector3 pos,float heading,float tilt)
        {
            ResetMotion();
            player.enabled=false;
            liftSpeed=0;crouchHeld=false;Stance(Standing);
            player.transform.position=pos;
            player.transform.rotation=Quaternion.Euler(0,heading,0);
            yaw=heading; pitch=tilt;
            Underground=Gallery.Index(pos);
            CheckShopDistance();
            room.SwitchGallery(Underground);
            bool open=Outside && Underground<0;
            RenderSettings.fog=Outside;
            room.Valley.SetActive(open);
            view.clearFlags=open ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            view.farClipPlane=open?1850:55;
            room.ChangeSky(open);
            player.enabled=true;
            Physics.SyncTransforms();
            Aim();
        }
        public void Tell(string info)
        {
            notice=info; noticeTime=Time.unscaledTime+2.1f;
        }
        public bool Travel()
        {
            if(Isometric || !Door) return false;
            if(Hitched){Tell("J   Arabayı kapının önünde bırak");return false;}
            if(Journey.stage==Stage.Tongs) { Tell("Önce sıcak demiri örse bırak"); return false; }
            if(!Outside && shop.Count>0){AskToClose(true);return false;}
            if(Outside) Warp(new Vector3(0,.025f,-2.65f),0,16);
            else Warp(ClearLanding(Cadia.Start),84,3);
            hud.Clock.Advance(10);
            Journey.Tick(10); Ores.Tick(10);
            return true;
        }
        public bool HeatIron()
        {
            if(Isometric || !Ores.AtForge(Position) || Ores.Forge.State!=HeatState.Idle) return false;
            if(Journey.stage==Stage.Heating) return Journey.Lift();
            bool ok=Journey.Heat(Ores.Bag);
            if(ok){BreathSound();room.Blow();room.Reach();}
            return ok;
        }
        public bool Interact()
        {
            if(Isometric) return false;
            var c=Journey;
            if(Buyer && Story && !tale.accepted)
            {
                ShowSheet(Sheet.Hunter);
                return true;
            }
            if(Buyer && c.stage==Stage.Finished)
            {
                int amount=c.Sell(Ores.Bag,hud.Purse);
                room.Reach();room.Respond(true);
                if(amount==0) return false;
                bool bond=hud.Clock.Events.Relations.RecordHunter();
                if(Story && tale.payment==0)
                {
                    tale.payment=amount;
                    Remember("Eren’e av hançerini verdim. İlk işimden "+amount+" gümüş kazandım.","dagger");
                    if(!tale.quiet)
                    {
                        headingIndex=3;
                        ShowSheet(Sheet.Hunter);
                    }
                }
                Sound("Ring");Tell("Avcı  •  İşte ödemen!   +"+amount+" gümüş"+(bond?"   •   Eren sana güveniyor":""));
                if(!Testing) Save("auto");
                return true;
            }
            if(Buyer && Ores.Bag.SellCopper())
            {
                room.Respond(true);hud.Purse.Credit(12); Tell("Bakır satıldı   +12 gümüş"); return true;
            }
            if(Anvil && c.Place()){ room.Reach();Sound("Stone");return true; }
            if(Water && c.Quench()) { room.Finish(true);Sound("Steam");Tell("Çelik soğudu"); return true; }
            if(Wheel && c.Sharpen()) { room.Finish(false);Sound("Grind",.55f);Tell("Hançer hazır   •   "+Grade); return true; }
            if(Outside && !Door)return Passage();
            if(Door) return Travel();
            if(Buyer){room.Respond(false);Tell("Avcı  •  Bana bir demir hançer yapar mısın?");}
            return false;
        }

        public int AimVein()
        {
            if(!Outside) return -1;
            if(!Physics.Raycast(view.transform.position,view.transform.forward,out var hit,3.6f)) return -1;
            for(int i=0;i<hits.Length;i++)
                if(hit.transform.IsChildOf(room.Veins[i].transform)) return i;
            return -1;
        }
        public bool Hit()
        {
            if(Isometric || Resting || Hitched || swing>0) return false;
            Inspect=0;
            if(!Outside)
            {
                if(!Anvil || !Journey.Strike()) return false;
                swing=.29f; Impact(false);
                Tell(Mathf.Abs(Journey.Needle-.5f)<=.16f ? "İsabet!" : "Ritmi kaçırdın");
                return true;
            }
            int i=AimVein();
            if(i<0 || hits[i]>=3) return false;
            if(Mine.Life==0){Tell("Kazma kırık   •   Z ile değiştir");return false;}
            int grams=Assay(i);
            if(hits[i]==2 && !Ores.Bag.Pack(new Parcel(Cadia.Mines[i].mineral,grams)))
            { Tell("Çanta dolu • Damar yerinde kaldı"); return false; }
            Mine.Wear();swing=.32f; Impact(true);
            hits[i]++;
            if(hits[i]==3)
            {
                if(Story)
                {
                    if(!tale.mined)Remember("İlk cevherimi kendi kazmamla çıkardım.","mine");
                    tale.mined=true;
                    if(!tale.quiet && Chapter==9)
                    {
                        RefreshNeeds();
                        if(!NeedOre || Ores.Bag.Capacity-Ores.Bag.Weight<3000)headingIndex=0;
                    }
                }
                var mineral=Cadia.Mines[i].mineral;
                returns[i]=hud.Clock.Elapsed+(mineral==Ware.Diamond?2880:mineral==Ware.Gold?1440:mineral==Ware.Silver?720:120);
                Tell($"+3 kg   •   {Catalog.Get(mineral).Name}   •   %{grams/30}");
            }
            if(Mine.Life==0)Tell("Kazma kırıldı   •   Z ile değiştir");
            RefreshVeins();
            return true;
        }
        void RefreshVeins()
        {
            for(int i=0;i<hits.Length;i++)
            {
                if(hits[i]==3 && hud.Clock.Elapsed>=returns[i]) hits[i]=0;
                var o=room.Veins[i];
                bool visible=hits[i]<3;
                if(o.activeSelf!=visible)o.SetActive(visible);
                float scale=1-.09f*hits[i];
                if(o.transform.localScale.x!=scale)o.transform.localScale=Vector3.one*scale;
            }
        }
        void UpdateTools()
        {
            room.Forging(this,swing);
            room.Pose(this,swing);
        }
        public void AdvanceSwing(float dt) => swing=Mathf.Max(0,swing-dt);
        bool JourneyUpdate()
        {
            float dt=Time.deltaTime;
            Effects(menu ? 0 : Time.unscaledDeltaTime);
            if(intro)
            {
                if(portraitIndex>=0){PortraitInput();return true;}
                if(!menu && Down(KeyCode.K)){ShowPortrait(0);return true;}
                AimTitle();
                if(Down(KeyCode.Return) && !menu) StartTale();
                return true;
            }
            StepVisitor(dt);
            Journey.Tick(dt);
            AdvanceSwing(dt);
            if(Outside) { RefreshVeins(); if(Underground<0)VisitDistrict(); }
            target=AimVein();
            crouchHeld=captured && !Isometric && ControlHeld;
            bool run=!Low && !Hitched && captured && !Isometric && Held(KeyCode.LeftShift) &&
                (Held(KeyCode.W)||Held(KeyCode.A)||Held(KeyCode.S)||Held(KeyCode.D)) && energy>1;
            pace=run?1.55f:1;
            energy=endless?100:Mathf.Clamp(energy+dt*(run?-12/Ores.Bag.SpeedFactor:7),0,100);
            if(Testing) return true;
            if(Resting){ RestStep(dt); return true; }
            if(!menu && Down(KeyCode.F2)) HideHud=!HideHud;
            if(!menu && captured && Down(KeyCode.T) && TakeBreak())return true;
            InspectTool(captured && Held(KeyCode.C),dt);
            if(!menu && Down(KeyCode.F5)) Save("quick");
            if(!menu && Down(KeyCode.F9)) { Load("quick"); return true; }
            if(Down(KeyCode.F1)) SetMenu(!menu);
            if(!Testing && !menu && !Isometric && Application.isFocused && (autoTime+=dt)>=90)
            { autoTime=0; Save("auto"); }
            if(menu) return true;
            if(Outside && TrailInput())return true;
            if(captured && Outside && Down(KeyCode.Z))SwapPick();
            if(captured && Outside && Down(KeyCode.J))Hitch();
            if(captured && !Isometric)
            {
                if(Ores.AtForge(Position) && Ores.Forge.State==HeatState.Smelting)
                {
                    if(Down(KeyCode.X))Ores.Cancel();
                    else if(Down(KeyCode.V) && Ores.Forge.Pump()){BreathSound();room.Blow();}
                }
                if(Down(KeyCode.R)){UseAction();if(Blocked)return true;}
                if(Down(KeyCode.H) && !HeatIron()) Tell("Ocakta boş kalıp ve külçe gerekiyor");
                bool space=Down(KeyCode.Space);
                bool striking=Anvil && Journey.stage==Stage.Anvil;
                if(space && !striking)TryJump();
                if((space && striking)||Down(KeyCode.Mouse0))Hit();
            }
            return false;
        }
        string Grade => new[]{"Düşük","Normal","Yüksek"}[Journey.Quality];
        string Guide()
        {
            var c=Journey;
            if(AtStool && c.stage==Stage.Empty && Ores.Forge.State==HeatState.Idle)return AfterDark?"T   Sabaha kadar dinlen":"T   Akşama kadar dinlen";
            if(Isometric) return "TAB   Atölyeye dön   •   Satış: "+(c.sold+Book.sold);
            if(Outside)
            {
                if(Hitched)return $"Yük arabası    •    {Mine.cart.items.Count*3} / 60 kg    •    J   Bırak";
                if(target>=0 && Mine.Life==0)return "Kazma kırık    •    Z   Değiştir";
                if(target>=0)return $"{Catalog.Get(Cadia.Mines[target].mineral).Name}   %{Assay(target)/30}    •    Sol tık   {hits[target]}/3";
                if(Underground>=0)return Position.z<=3.25f?"R   Çıkış     •     B   Sandık":Cadia.Names[Gallery.Waypoint(Underground)]+"    /    Galeri";
                if(Entrance()>=0)return "R   Galeriye gir     •     B   Sandık";
                if(Door) return "R   Atölyeye gir     •     Doğuda pazar";
                if(townTarget>=0)return "R    "+Guilds.Name(townTarget)+" ile konuş";
                return District();
            }
            if((Buyer && Story && !tale.accepted) || CanAskEren)return "R   Eren ile konuş";
            if(Buyer && c.stage==Stage.Finished) return $"R   {Grade} hançeri sat   •   {c.Price} gümüş";
            if(Buyer && Ores.Bag.Copper>0) return "R   Bakır sat   •   12 gümüş";
            if(c.stage==Stage.Heating) return c.heat>=1 ? "H   Ocaktan maşayla al" : $"Isınıyor   {c.heat:P0}";
            if(c.stage==Stage.Tongs) return $"Örse yaklaş   •   R   Yerleştir    {c.heat:P0}";
            if(c.stage==Stage.Anvil) return $"Örs   •   Yeşilde sol tık / Boşluk    {c.strikes}/5   •   Isı {c.heat:P0}";
            if(c.stage==Stage.Cold) return "Ocağa dön   •   H   Yeniden ısıt";
            if(c.stage==Stage.Shaped) return "Sol tezgâh   •   R   Suda soğut";
            if(c.stage==Stage.Quenched) return "Sağ tezgâh   •   R   Bile";
            if(c.stage==Stage.Finished) return $"{Grade} hançer   •   Avcıya götür";
            if(Ores.Forge.State==HeatState.Ready) return "F   Ocaktan külçeyi al";
            if(Ores.Forge.State==HeatState.Smelting) return "Eritme sürüyor";
            if(Ores.Bag.Ingots>0) return "Ocağa yaklaş   •   H   Külçeyi ısıt";
            if(Ores.Bag.Count>0) return "Ocağa yaklaş   •   F   Cevheri erit";
            if(Ores.Bag.Copper>0)return "Bakırı avcıya götür    •    R   Sat";
            if(Ores.GroundCount==0)return "Kapıda R ile dışarı çık    •    Sırtta demir ara";
            return Door ? "E   Cevher al     /     R   Dışarı çık" : "E   Cevher al     •     Kapıda R ile keşfe çık";
        }
    }
}
