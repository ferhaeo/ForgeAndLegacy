#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // A background player can have no swap-chain image. Always read the game camera.
        void CaptureFrame(string path)
        {
            const int width=1440,height=810;
            var previous=RenderTexture.active;
            var destination=view.targetTexture;
            var buffer=RenderTexture.GetTemporary(width,height,24);
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            try
            {
                view.targetTexture=buffer;
                view.Render();
                RenderTexture.active=buffer;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally
            {
                view.targetTexture=destination;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(buffer);
                Destroy(image);
            }
        }
        IEnumerator Start()
        {
            if(!System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-cadiaCheck")) yield break;
            Testing=true;
            Application.runInBackground=true;
            string output=Path.GetDirectoryName(Application.consoleLogPath);
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-introCheck"))
            {
                yield return CheckIntro(output);yield break;
            }
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-worldCheck"))
            {
                yield return CheckWorld(output);yield break;
            }
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-marketBench"))
            {
                yield return MarketBenchmark(output);yield break;
            }
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-baseline"))
            {
                yield return Baseline(output);yield break;
            }
            intro=true;Capture(false);
            yield return new WaitForSecondsRealtime(1.5f);
            CaptureFrame(Path.Combine(output,"Title040.png"));
            yield return new WaitForSecondsRealtime(.8f);
            bool models=true;
            for(int i=0;i<2;i++)
            {
                ShowPortrait(i);
                yield return new WaitForSecondsRealtime(.6f);
                models &= portraitIndex==i && sitter.GetComponent<Animator>().avatar.isHuman && marker.activeSelf==(i==1);
                CaptureFrame(Path.Combine(output,i==0?"Eren040.png":"Usta040.png"));
                desiredFraming=1;
                desiredOrbit=i==0?-12:9;
                yield return new WaitForSecondsRealtime(.6f);
                models &= framing>.9f;
                CaptureFrame(Path.Combine(output,i==0?"ErenFull040.png":"UstaFull040.png"));
            }
            ShowPortrait(-1);
            models &= !marker.activeSelf && view.fieldOfView==67 && !portraitKey.enabled;
            Debug.Log("CADIA PORTRAITS "+models);
            Begin();
            yield return new WaitForSecondsRealtime(.55f);
            CaptureFrame(Path.Combine(output,"Game040.png"));
            yield return new WaitForSecondsRealtime(.75f);
            SetMenu(true);
            yield return new WaitForSecondsRealtime(.35f);
            CaptureFrame(Path.Combine(output,"Menu040.png"));
            yield return new WaitForSecondsRealtime(.42f);
            bool pass=models && Time.timeScale==0 && Application.version==Cadia.Build;
            SetMenu(false);
            pass &= Time.timeScale==1 && TakeOre() && Ores.Bag.Count==1;
            Warp(new Vector3(0,.03f,1.2f),0,20);
            pass &= UseForge();Ores.Tick(7);
            pass &= UseForge() && HeatIron();Journey.Tick(3);
            pass &= HeatIron();
            Warp(new Vector3(-.68f,.03f,-.9f),0,17);
            pass &= Interact();
            yield return new WaitForSecondsRealtime(.35f);
            CaptureFrame(Path.Combine(output,"Smith040.png"));
            for(int index=0;index<5;index++)
            {
                pass &= Hit();
                yield return new WaitForSecondsRealtime(.39f);
            }
            Warp(new Vector3(-2.72f,.03f,.2f),-90,14);
            pass &= Interact();
            Warp(new Vector3(2.74f,.03f,.2f),90,14);
            pass &= Interact();
            Warp(new Vector3(1.16f,.03f,-1.42f),90,4);
            int daggerPrice=Journey.Price;
            pass &= Interact() && Journey.sold==1 && hud.Purse.Balance==95+daggerPrice;
            yield return new WaitForSecondsRealtime(.71f);
            CaptureFrame(Path.Combine(output,"Buyer040.png"));
            yield return new WaitForSecondsRealtime(.38f);
            Warp(new Vector3(-2.94f,.03f,-2.13f),40,8);
            pass &= TakeBreak();
            RestStep(5.25f);
            yield return new WaitForSecondsRealtime(.4f);
            pass &= hud.Clock.Hour==20 && LightLevel<.2f;
            CaptureFrame(Path.Combine(output,"Night040.png"));
            yield return new WaitForSecondsRealtime(.4f);
            Warp(new Vector3(0,.03f,-2.65f),180,0);
            pass &= Travel() && Outside;
            hud.Clock.Restore(1140);
            yield return new WaitForSecondsRealtime(.51f);
            pass &= waterLoop.clip!=null && waterLoop.clip.length>10 && Outside && room.Height(0,0)>16.9f && Road(3)>500;
            CaptureFrame(Path.Combine(output,"West.png"));
            Atlas(true);selected=3;
            yield return new WaitForSecondsRealtime(.72f);
            pass &= AtlasOpen && !Ride(3);
            Atlas(false);
            Warp(DepositAt(3)+new Vector3(0,.09f,-2.33f),0,25);
            AdvanceSwing(1);VisitDistrict();
            pass &= AimVein()==3 && Hit();
            AdvanceSwing(1);
            pass &= Ride(0) && Travel() && !Outside;
            Debug.Log("CADIA VALLEY "+pass);
            intro=true;StartTour();
            yield return new WaitForSecondsRealtime(.35f);
            for(int i=0;i<Takes;i++)
            {
                tourTime=(i+.46f)*SecondsPerTake;
                yield return null;
                yield return null;
                CaptureFrame(Path.Combine(output,"Vista"+i+".png"));
            }
            StopTour();
            pass &= !Outside && !InTour;
            Debug.Log("CADIA SALE "+Journey.sold+" | "+hud.Purse.Balance);
            // StopTour returns to the title. The ledger is deliberately locked there.
            OpenLedger(true);
            pass &= intro && !LedgerOpen;
            Begin();
            long beforeTrade=hud.Purse.Balance;
            OpenLedger(true);
            pass &= LedgerOpen && Time.timeScale==0;
            pass &= Book.SupplyPlan(Ware.Round,hud.Purse);
            pass &= CraftOrder(Ware.Round) && Book.Move(Ware.Round,true);
            SellOffer(Ware.Round);
            pass &= hud.Clock.Events.Relations.SoldToday && !Book.Sell(Ware.Round,hud.Purse);
            pass &= Book.expenses==16 && Book.receipts==42 && hud.Purse.Balance==beforeTrade+26;
            Debug.Log("CADIA LEDGER DELTA "+(hud.Purse.Balance-beforeTrade));
            long beforePremium=hud.Purse.Balance;
            pass &= Book.SupplyPlan(Ware.Round,hud.Purse) && CraftOrder(Ware.Round) && Book.Move(Ware.Round,true);
            pass &= DeliverOffer(Ware.Round) && !DeliverOffer(Ware.Round);
            pass &= hud.Clock.Events.Relations.DeliveredToday(0);
            pass &= hud.Purse.Balance==beforeTrade+62 && Book.receipts==94 && Book.expenses==32;
            Debug.Log("CADIA PREMIUM DELTA "+(hud.Purse.Balance-beforePremium));
            OpenLedger(false);
            Debug.Log("CADIA LEDGER "+pass);
            Debug.Log("CADIA CHECK "+pass);
            Application.Quit(pass?0:1);
        }
    }
}
#endif
