using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using ForgeAndLegacy;
using Stage = ForgeAndLegacy.Stage;
using System.IO;

[InitializeOnLoad]
public static class WorkshopPlay
{
    const string key = "WorkshopPlay.run";
    static WorkshopPlay() { EditorApplication.update += Tick; }
    [MenuItem("Forge and Legacy/Test Workshop %#k")]
    public static void Run()
    {
        if (Application.isBatchMode) EditorSceneManager.OpenScene("Assets/Scenes/Workshop.unity");
        else if (EditorApplication.isPlayingOrWillChangePlaymode || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Workshop") return;
        Directory.CreateDirectory("Logs");
        if(!Application.isBatchMode || (System.Environment.GetEnvironmentVariable("CADIA_VALLEY")!="1" &&
               System.Environment.GetEnvironmentVariable("CADIA_TOUR")!="1" && System.Environment.GetEnvironmentVariable("CADIA_STILLS")!="1"))
                File.WriteAllText("Logs/WorkshopChecks.txt","");
        SessionState.SetBool(key,true);
        EditorApplication.EnterPlaymode();
    }
    static void Check(bool ok,string name)
    {
        if (!ok) throw new System.Exception(name);
        File.AppendAllText("Logs/WorkshopChecks.txt",name+" OK\n");
        Debug.Log("PLAYTEST PASS " + name);
    }
    static void Shot(string name)
    {
        var cam=Camera.main;
        var rt=RenderTexture.GetTemporary(960,540,24);
        cam.targetTexture=rt;
        cam.Render();
        RenderTexture.active=rt;
        var tex=new Texture2D(960,540,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,960,540),0,0);
        tex.Apply();
        File.WriteAllBytes(Path.Combine("Logs",name+".png"),tex.EncodeToPNG());
        cam.targetTexture=null;
        RenderTexture.active=null;
        RenderTexture.ReleaseTemporary(rt);
        Object.Destroy(tex);
    }
    static void MarketChecks()
    {
        var heads=new System.Collections.Generic.Dictionary<Mesh,int>();
        var styles=new System.Collections.Generic.HashSet<string>();
        var skins=new System.Collections.Generic.HashSet<Texture>();
        int count=0,groomed=0,triangles=0,skirts=0,merchants=0;
        var femaleFaces=new System.Collections.Generic.HashSet<Mesh>();
        foreach(var t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if(t.gameObject.scene.IsValid() && t.name=="Usta" && t.Find("Hips/Spine/Chest/Önlük"))merchants++;
            if(t.gameObject.scene.IsValid() && t.name=="Pazarcı")
            {
                var faceNode=t.Find("Hips/Spine/Chest/Neck/Head/Yüz");
                var skirt=t.Find("FullSkirt").GetComponent<SkinnedMeshRenderer>();
                if(!faceNode || skirt.bones.Length!=skirt.sharedMesh.bindposeCount || !skirt.sharedMaterial.mainTexture ||
                    !t.Find("LinenBlouse") || !faceNode.GetComponent<Renderer>().sharedMaterial.mainTexture)
                    throw new System.Exception("Missing market clothes or portrait");
                femaleFaces.Add(faceNode.GetComponent<MeshFilter>().sharedMesh);
                skirts++;
            }
            if(t.name!="Cadialı" || !t.gameObject.scene.IsValid())continue;
            count++;
            var head=t.Find("Hips/Spine/Chest/Neck/Head");
            var face=head.Find("Yüz");
            var shape=face.GetComponent<MeshFilter>().sharedMesh;
            var skin=face.GetComponent<Renderer>().sharedMaterial;
            var hair=head.Find("Saç").GetComponent<Renderer>().sharedMaterial;
            var eyes=head.Find("Göz").GetComponent<Renderer>().sharedMaterial;
            var beard=head.Find("Sakal");
            if(!skin.mainTexture || !hair.mainTexture || !eyes.mainTexture)
                throw new System.Exception("Missing town material "+shape.name);
            if(beard)
            {
                var mesh=beard.GetComponent<MeshFilter>().sharedMesh;
                if(mesh.name!=shape.name.Replace("TownFace","Whiskers"))
                    throw new System.Exception("Incorrect beard fit "+shape.name);
                triangles+=(int)mesh.GetIndexCount(0)/3;
                groomed++;
            }
            heads.TryGetValue(shape,out int used);
            heads[shape]=used+1;
            skins.Add(skin.mainTexture);
            styles.Add(shape.name+"/"+skin.mainTexture.name);
        }
        Check(merchants==2 && skirts==4 && femaleFaces.Count==2,"four residents in fitted skirts and two apron merchants");
        foreach(string clip in new[]{"LaneWalk","LaneTalk","LaneDeal","LaneRest"})
        {
            var data=Resources.Load<TextAsset>("Cadia/"+clip).bytes;
            int n=System.BitConverter.ToInt32(data,0);
            Check(n>20 && data.Length==8+11*12*n && System.BitConverter.ToSingle(data,4)>0,clip+" mocap");
        }
        Check(count==22 && heads.Count==11 && System.Linq.Enumerable.All(heads.Values,n=>n==2),"town head variants shared in pairs");
        Check(styles.Count==count && skins.Count==5,"distinct face and skin pairs");
        Check(groomed==11 && triangles<8*32052,"fitted facial hair within legacy triangle budget");
    }

    static void MiningChecks(Workshop w,PrototypeHud h)
    {
        foreach(string suffix in new[]{"Chip","Ore","Crag"})
        {
            var data=Resources.Load<TextAsset>("Cadia/Rock"+suffix).bytes;
            int vertices=System.BitConverter.ToInt32(data,0),indices=System.BitConverter.ToInt32(data,4);
            Check(data.Length==12+vertices*20+indices*4 && indices/3<=6000 && indices%3==0,"rock "+suffix+" "+indices/3+" triangles");
        }
        // Run after the original trade chain. Use the isolated test save only.
        const Workshop.Bin pack=Workshop.Bin.Pack, wagon=Workshop.Bin.Wagon,
            chest=Workshop.Bin.Chest, depot=Workshop.Bin.Depot;
        var bag=w.Ores.Bag;
        h.Clock.Restore(12*120);
        Check(bag.Weight==0 && !w.Hitched,"start haul with empty pack");
        for(int n=0;n<3;n++)
        {
            w.Warp(w.Mouth(n),0,1);
            w.SendMessage("LateUpdate");Shot("Portal"+n);
            Check(w.Passage() && w.Underground==n && w.Outside,"enter gallery "+n);
            w.SendMessage("LateUpdate");Shot("Gallery"+n);
            Check(w.Save("test") && w.Load("test") && w.Underground==n,"gallery save "+n);
            w.Atlas(true);
            Check(w.AtlasOpen && w.Road(0)>0 && !w.Ride(0),"no underground fast travel "+n);
            w.Atlas(false);
            var entry=w.Position;
            // Follow the winding rails without teleporting past any obstacles.
            for(int direction=1;direction>=-1;direction-=2)
            {
                for(int j=0;j<650;j++)
                {
                    float z=w.Position.z;
                    if(direction>0 ? z>=30+n*4 : z<=2.1f)break;
                    float x=3000+100*n+Mathf.Sin((z+.38f*direction)*(.16f+n*.031f))*(1+n*.48f);
                    w.Step(new Vector2((x-w.Position.x)*3,direction),Vector2.zero,.036f);
                }
                Check(direction>0?w.Position.z>=30+n*4:w.Position.z<=2.1f,"walk gallery "+n+" "+direction+" "+w.Position);
            }
            for(int j=0;j<6;j++)
            {
                int i=12+n*6+j;
                var d=w.DepositAt(i);
                w.Warp(d+new Vector3(0,.05f,-2.2f),0,26);
                Check(w.AimVein()==i,"underground target "+i);
                if(j!=0)continue;
                w.Mine.active=1;w.Mine.durability[1]=1;
                w.AdvanceSwing(1);
                Check(w.Hit() && w.Mine.Life==0,"last pick hit "+n);
                w.AdvanceSwing(1);
                Check(!w.Hit() && w.hits[i]==1,"broken pick blocked "+n);
                w.Mine.active=0;
                Check(w.Hit(),"switch pick "+n);
                w.AdvanceSwing(1);
                Check(w.Hit() && w.hits[i]==3 && bag.Weight==3000,"extract "+n);
                Check(!w.Transfer(pack,chest,0),"chest out of reach "+n);
            }
            w.Warp(entry,0,8);
            int grams=bag.Cargo.items[0].grams;
            Check(w.Transfer(pack,chest,0) && w.Save("test") && w.Load("test") &&
                w.Mine.Chest(n).items[0].grams==grams && w.Mine.durability[1]==0,"chest and tools saved "+n);
            Check(w.Passage() && w.Underground<0 && w.Transfer(chest,pack,0),"exit and access cache "+n);
            Check(w.Ride(0) && w.Transfer(pack,wagon,0) && w.Travel() && w.Transfer(wagon,depot,0),"haul to smithy "+n);
        }
        Check(w.Mine.Repair(h.Purse),"mend pick");
        Check(w.Book.Valid() && w.Book.oreStock.items.Count==3,"depot mass conserved");
        Check(w.Transfer(depot,pack,1) && bag.Count==1 && bag.Weight==3000,"withdraw iron");
        int fine=bag.Cargo.Peek(Ware.Iron).grams;
        w.Warp(new Vector3(0,.03f,-2.65f),0,10);
        Check(w.DropOre() && w.Save("test") && w.Load("test") && w.TakeOre() &&
            w.Ores.Bag.Cargo.Peek(Ware.Iron).grams==fine,"drop and recover assay");
        w.Warp(new Vector3(0,.03f,1.23f),0,20);
        Check(w.UseForge() && !w.CraftOrder(Ware.CopperBar) && w.Ores.Forge.Pump(),"single live furnace");
        Check(w.Save("test") && w.Load("test") && w.Ores.Forge.Fine==fine && w.Ores.Forge.Air==1,"hot save");
        Check(w.Ores.Cancel() && bag.Cargo.Peek(Ware.Iron).grams==fine,"return exact charge");
        Check(w.UseForge(),"reload charge");
        w.Ores.Tick(7);
        Check(w.UseForge() && bag.Ingots*2000+w.Book.mill.Remainder(Ware.Iron)>=fine*94/100,"recover refined metal");
        w.Warp(Cadia.Start,80,15);
        w.SendMessage("LateUpdate");Shot("Handcart");
        Check(w.Hitch() && !w.Ride(2) && !w.Travel(),"no cart teleport");
        var old=w.Wagon;
        w.Warp(old+new Vector3(1.85f,0,0),90,2);
        for(int k=0;k<50;k++)w.Step(Vector2.up,Vector2.zero,.04f);
        Check(Vector3.Distance(w.Wagon,old)>1,"cart moves in town "+w.Wagon);
        Check(w.Save("test") && w.Load("test") && w.Hitched && w.Hitch(),"hitch persisted");
        var cart=w.transform.Find("Cadia/Yük arabası");
        cart.position=Cadia.Point(0,10.11f,-239);
        cart.rotation=Quaternion.identity;
        w.Warp(Cadia.Point(0,10.16f,-237.16f),0,6);
        Check(w.Hitch(),"hitch at bridge");
        for(int k=0;k<110;k++)w.Step(Vector2.up,Vector2.zero,.04f);
        Check(w.Wagon.z> -230 && w.Wagon.y>10 && w.Wagon.y<10.3f,"cart stays on bridge "+w.Wagon);
        w.Hitch();
        var hill=new Vector2(-49,245.43f);
        var climb=new Vector2(77,31).normalized;
        Vector3 At(float metres)
        {
            var q=hill+climb*metres;
            return Cadia.Point(q.x,w.Altitude(q.x,q.y)+.07f,q.y);
        }
        cart.position=At(0);
        float turn=Mathf.Atan2(climb.x,climb.y)*Mathf.Rad2Deg;
        cart.rotation=Quaternion.Euler(0,turn,0);
        w.Warp(At(1.86f),turn,6);
        for(int i=0;i<Mining.CartSlots;i++)w.Mine.cart.items.Add(new Parcel(Ware.Copper,1900+i));
        Check(w.Hitch() && w.Save("test") && w.Load("test") && w.Mine.cart.items.Count==20,"full 60 kg wagon saved");
        Check(bag.Pack(new Parcel(Ware.Silver,1888)) && !w.Transfer(pack,wagon,0) && bag.Silver==1,"no overflow onto wagon");
        while(bag.TakeCopper()){}
        Check(!w.Transfer(wagon,pack,0) && w.Mine.cart.items.Count==20,"no overflow into pack");
        bag.Restore(0,0,0,false);
        w.SendMessage("LateUpdate");
        Check(!Camera.main.transform.Find("Right").gameObject.activeInHierarchy &&
            !Camera.main.transform.Find("Left").gameObject.activeInHierarchy && !w.Hit(),"clear hands while towing");
        var startHill=w.Wagon;
        for(int k=0;k<146;k++)w.Step(Vector2.up,Vector2.zero,.04f);
        Check(w.Wagon.y>startHill.y+.55f && Vector3.Distance(w.Wagon,startHill)>7,"loaded cart climbs "+startHill+" to "+w.Wagon);
        Check(w.Hitch() && !w.Hitched,"park loaded cart");

        var speed=typeof(Workshop).GetField("pace",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        bool steady=w.SteadyCamera;
        var lens=Camera.main;
        foreach(var gait in new[]{"walk","run","steady"})
        {
            w.Warp(Cadia.Point(0,10.17f,-251),0,0);
            w.SetSteady(gait=="steady");
            speed.SetValue(w,gait=="walk"?1f:1.55f);
            float maxOffset=0,roll=0;
            for(int j=0;j<240;j++)
            {
                w.Step(Vector2.up,Vector2.zero,1f/60);
                w.BodyCamera();
                maxOffset=Mathf.Max(maxOffset,(lens.transform.position-w.Position-Vector3.up*1.62f).magnitude);
                roll=Mathf.Max(roll,Mathf.Abs(Mathf.DeltaAngle(0,lens.transform.eulerAngles.z)));
            }
            bool fixedView=gait=="steady";
            Check(w.Gait>.9f && (gait=="walk" || w.Running>.9f) &&
                (fixedView?maxOffset<.0001f && roll<.001f && lens.fieldOfView==67:
                    maxOffset>.002f && maxOffset<.015f && roll<.1f && lens.fieldOfView<69),
                $"camera {gait} max {maxOffset*1000:F2} mm roll {roll:F3} FOV {lens.fieldOfView:F2}");
        }
        speed.SetValue(w,1f);w.SetSteady(steady);
        w.Warp(Cadia.Point(-7,17.06f,-10),113,44);
        h.Clock.Restore(7*120);w.SendMessage("LateUpdate");Shot("Shadow07");
        h.Clock.Restore(17*120);w.SendMessage("LateUpdate");Shot("Shadow17");
        foreach(var label in w.GetComponentsInChildren<TextMesh>(true))
            Check(label.GetComponent<Renderer>().sharedMaterial.shader.name=="Cadia/Lettering","depth tested "+label.text);
    }

    static void TradeChecks(Workshop w,PrototypeHud h)
    {
        Check(Resources.Load<Texture2D>("Cadia/Armoury") && Resources.Load<Texture2D>("Cadia/Supplies"),"catalog illustrations");
        const string path="Logs/TestRun.json";
        w.Warp(new Vector3(0,.03f,-2.65f),0,10);
        w.Ores.Bag.Restore(0,0,0,false);
        w.Ores.RestoreGround(new[]{new Vector3(.2f,.03f,-1.2f),new Vector3(-.2f,.03f,-1.2f)},new Vector3[0]);
        h.Clock.Restore(720);h.Purse.Restore(95);
        Check(w.TakeOre() && w.TakeOre(),"collect two for helmet");
        Check(w.Save("test"),"schema 4 save");
        string old=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path),@"""version""\s*:\s*\d+","\"version\":2");
        File.WriteAllText(path,old);
        Check(w.Load("test") && w.Ores.Bag.Count==2 && w.Book.Valid() && w.Book.made==0,"0.4.0 valley ledger migration");
        w.OpenLedger(true);
        Check(w.LedgerOpen && Time.timeScale==0 && w.DepositCargo() && !w.DepositCargo(),"pause and transfer once");
        w.HandleOreKey(KeyCode.E);w.Toggle();
        Check(w.Ores.Bag.Count==0 && !w.Isometric && !w.DropOre() && w.Book.Count(Ware.Iron)==2,"modal and ore objects synchronized");
        w.Book.pinned=(int)Ware.Helmet;
        Check(w.Book.SupplyPlan(Ware.Helmet,h.Purse) && h.Purse.Balance==75 && !w.Book.Buy(Ware.Diamond,1,h.Purse),"merchant excludes minerals");
        Check(w.CraftOrder(Ware.IronBar) && w.CraftOrder(Ware.IronBar) && w.CraftOrder(Ware.Helmet) &&
            !w.CraftOrder(Ware.Helmet) && h.Clock.Hour==7 && h.Clock.Minute==20,"timed helmet chain");
        Check(w.Book.Move(Ware.Helmet,true) && !w.Book.Move(Ware.Helmet,true),"reserve helmet");
        w.OpenLedger(false);
        Check(Time.timeScale==1 && w.Save("test") && w.Load("test") && w.Book.Offered(Ware.Helmet)==1 &&
            w.Book.pinned==(int)Ware.Helmet && w.Book.expenses==20,"shelf and plan persisted");
        Check(w.Book.Deliver(Ware.Helmet,h.Clock.Day,h.Purse) && h.Purse.Balance==205 && w.Book.receipts==130,"deliver daily request");
        Check(w.Save("test") && w.Load("test") && w.Book.Delivered(1,1) && !w.Book.Deliver(Ware.Helmet,1,h.Purse),"no duplicate daily payout");
        Check(w.Save("test"),"backup completed trade");
        File.WriteAllText(path,System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path),@"""pinned""\s*:\s*\d+","\"pinned\":999"));
        Check(w.Load("test") && w.Book.pinned==(int)Ware.Helmet && h.Purse.Balance==205,"corrupt trade backup");
        Check(w.Travel() && !w.CraftOrder(Ware.Round),"leave shop");
        var p=Cadia.Places[9];
        w.Warp(Cadia.Point(p.x,w.Altitude(p.x,p.y)+.09f,p.y),-63,9);
        w.VisitDistrict();
        Check((w.Discovered&(1<<9))!=0 && w.Ride(0) && w.Ride(9),"deep mine waypoint");
        w.PrepareValleyShot();Shot("DeepMine");
        foreach(int index in new[]{8,9,10,11})
        {
            var d=w.DepositAt(index);
            var site=Cadia.Mines[index];
            float y=w.Altitude(site.x,site.z-2.3f);
            float pitch=Mathf.Atan2(y+1.7f-d.y-.5f,2.3f)*Mathf.Rad2Deg;
            w.Warp(new Vector3(d.x,y+.08f,d.z-2.3f),0,pitch);
            Check(w.AimVein()==index,"target "+site.id);
            for(int j=0;j<3;j++){w.AdvanceSwing(1);Check(w.Hit(),"strike "+site.id+" "+j);}
            Check(w.Ores.Bag.Amount(site.mineral)==1,"extract "+site.mineral);
        }
        w.AdvanceSwing(1);
        Check(w.Ores.Bag.Weight==12000 && !w.DepositCargo() && w.Save("test") && w.Load("test") &&
            w.Ores.Bag.Diamond==1 && w.Ores.Bag.Gold==1 && w.Ores.Bag.Silver==1 && w.Ores.Bag.Copper==1,"rare cargo restored");
        Check(w.Ride(0) && w.Travel() && w.DepositCargo() && w.CraftOrder(Ware.Gemstone) &&
            w.Book.Count(Ware.Gemstone)==1 && w.Book.Count(Ware.Diamond)==0,"cut diamond at workshop");
        Check(w.Book.Buy(Ware.Coal,3,h.Purse) && w.CraftOrder(Ware.GoldBar) && w.CraftOrder(Ware.SilverBar) &&
            w.CraftOrder(Ware.CopperBar),"non-ferrous smelting");
    }
    static void Tick()
    {
        if (!SessionState.GetBool(key,false) || !Application.isPlaying || Time.frameCount<5) return;
        SessionState.SetBool(key,false);
        try
        {
            var w=Object.FindAnyObjectByType<Workshop>();
            w.Testing=true;
            if(Application.isBatchMode && System.Environment.GetEnvironmentVariable("CADIA_STILLS")=="1")
            {
                w.StartCoroutine(ValleyCapture.Stills(w));return;
            }
            if(Application.isBatchMode && System.Environment.GetEnvironmentVariable("CADIA_TOUR")=="1")
            {
                w.StartCoroutine(WorkshopTour.Record(w));
                return;
            }
            var h=w.GetComponent<PrototypeHud>();
            if(Application.isBatchMode && System.Environment.GetEnvironmentVariable("CADIA_VALLEY")=="1")
            {
                w.StartCoroutine(ValleyCapture.Record(w));return;
            }
            Check(h.Purse.Silver==95 && h.Clock.Day==1 && h.Clock.Hour==6,"start");
            var camera=Camera.main.transform;
            var right=camera.Find("Right");
            var left=camera.Find("Left");
            var palm=left.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var smith=w.transform.Find("Blacksmith/Demirci");
            Check(camera.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==2 && palm.sharedMesh.blendShapeCount>0,"two animated hands");
            Check(smith && smith.gameObject.activeInHierarchy && smith.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length>=4 &&
                System.Array.TrueForAll(smith.GetComponentsInChildren<Renderer>(),part=>part.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly),"first person hides smith");
            Check(right.Find("Mallet").gameObject.activeInHierarchy && !right.Find("Kazma").gameObject.activeInHierarchy,"hammer equipped");
            Check(Resources.Load<Font>("Cadia/Cinzel") && Resources.Load<Font>("Cadia/AlegreyaSans-Regular"),"interface typefaces");
            foreach(var id in new[]{"Brook","Ballad","Hearth","Wind","Steam","Strike","Ring","Step","Stone"})
                Check(Resources.Load<AudioClip>("Cadia/"+id).length>0,"sound "+id);
            foreach(var id in new[]{"Bellows","Swallows","VillageBell","Cloth","Grind"})
                Check(Resources.Load<AudioClip>("Cadia/"+id).length>.3f,"sound "+id);
            foreach(var id in new[]{"River","HighSkies","Canopy","Haze","ValleyGlass","SunDust","IronHeat","Quench","Firelight"})
                Check(Resources.Load<Shader>("Cadia/"+id).isSupported,"shader "+id);
            var person=w.transform.Find("Avcı/Eren/Hips/Spine/Chest/Neck/Head/Portrait");
            Check(person && person.GetComponent<SkinnedMeshRenderer>().sharedMesh.blendShapeCount==3,"hunter expressions");
            var hunter=w.transform.Find("Avcı/Eren");
            foreach(var character in new[]{hunter,smith})
            {
                var animator=character.GetComponent<Animator>();
                Check(animator && animator.avatar && animator.avatar.isValid && animator.avatar.isHuman,character.name+" humanoid avatar");
                foreach(var garment in new[]{character==hunter?"MantleCoat":"FieldCoat","Breeches"})
                {
                    var skin=character.Find(garment).GetComponent<SkinnedMeshRenderer>();
                    Check(skin.bones.Length==21 && skin.sharedMesh.bindposeCount==21 &&
                        skin.sharedMesh.boneWeights.Length==skin.sharedMesh.vertexCount,character.name+" "+garment+" weights");
                }
                Check(character.Find("Hips/Spine/Chest/RightShoulder/RightUpperArm/RightLowerArm/RightHand/Palm") &&
                    character.Find("Hips/Spine/Chest/LeftShoulder/LeftUpperArm/LeftLowerArm/LeftHand/Palm"), character.name+" elbow joints");
            }
            Check(w.transform.Find("Double bellows/Pleats") && w.transform.Find("Smith's stock/Foot lathe") && w.transform.Find("Flywheel"),"bellows and wheel ready");
            var ankle=hunter.Find("Hips/LeftUpperLeg/LeftLowerLeg/LeftFoot");
            Check(ankle.position.y>.035f && ankle.position.y<.14f,"resting foot height");
            Shot("fps");
            w.AimForPreview();Shot("title");
            Check(!left.gameObject.activeInHierarchy && !right.gameObject.activeInHierarchy,"intro hides tools");
            w.Begin();w.SendMessage("LateUpdate");
            Check(!w.Intro && right.gameObject.activeInHierarchy && left.gameObject.activeInHierarchy,"intro to workshop");
            w.Warp(new Vector3(0,.02f,-2.65f),0,10);
            w.Warp(new Vector3(1.16f,.02f,-1.42f),90,1);w.SendMessage("LateUpdate"); Shot("customer");
            if(Application.isBatchMode)
            {
                var lens=Camera.main;
                var fov=lens.fieldOfView;
                var pos=camera.position;
                var savedOrientation=camera.rotation;
                left.gameObject.SetActive(false);right.gameObject.SetActive(false);
                void Portrait(Transform subject,string file,Vector3 origin,float height,float zoom)
                {
                    camera.position=subject.TransformPoint(origin);
                    camera.LookAt(subject.TransformPoint(new Vector3(0,height,0)));
                    lens.fieldOfView=zoom;
                    Shot(file);
                }
                Portrait(hunter,"tracker",new Vector3(.27f,1.63f,.94f),1.49f,38);
                Portrait(hunter,"traveler",new Vector3(-.4f,1.3f,2.12f),.946f,53);
                w.SetMode(true);
                Portrait(smith,"artisan",new Vector3(-.32f,1.62f,.96f),1.47f,40);
                w.SetMode(false);
                camera.SetPositionAndRotation(pos,savedOrientation);lens.fieldOfView=fov;
                w.SendMessage("LateUpdate");
            }
            w.Warp(new Vector3(0,.02f,-2.65f),0,10);
            Physics.SyncTransforms();
            Check(w.Ores.GroundCount==5 && !w.DropOre(),"empty bag");
            for(int i=0;i<4;i++) Check(w.TakeOre(),"pickup "+(i+1));
            Check(!w.TakeOre() && w.Ores.GroundCount==1 && w.Ores.Bag.Weight==12000,"overweight stays on ground");
            w.SetMode(true);
            Check(!w.TakeOre() && !w.DropOre() && w.Ores.Bag.Count==4,"shared bag");
            w.SetMode(false);
            var loadedStart = w.Position;
            w.Step(Vector2.up,Vector2.zero,.05f);
            float loadedDistance = w.Position.z - loadedStart.z;
            w.Step(Vector2.down,Vector2.zero,.05f);
            Check(w.DropOre() && w.Ores.GroundCount==2 && w.Ores.Bag.Weight==9000,"drop");
            Check(w.TakeOre() && w.Ores.GroundCount==1 && w.Ores.Bag.Count==4,"recover");
            for(int i=0;i<4;i++) Check(w.DropOre(),"unload "+(i+1));
            Check(w.Ores.GroundCount==5 && w.Ores.Bag.Weight==0,"conservation");
            var p=w.Position;
            w.Step(Vector2.up,Vector2.zero,.05f);
            Check(w.Position.z>p.z,"forward");
            Check(loadedDistance>0 && Mathf.Abs(loadedDistance/(w.Position.z-p.z)-.6f)<.02f,"full load speed 60%");
            Check(w.TakeOre() && !w.UseForge() && w.Ores.Bag.Count==1,"out of reach");
            for(int i=0;i<5;i++) w.Step(Vector2.right,Vector2.zero,.05f);
            for(int i=0;i<24;i++) w.Step(Vector2.up,Vector2.zero,.05f);
            Check(w.UseForge() && w.Ores.Bag.Count==0 && !w.UseForge(),"load furnace once");
            w.SetMode(true);
            w.Ores.Tick(3);
            Check(w.Ores.Forge.State==HeatState.Smelting && !w.UseForge(),"overview keeps heat");
            h.AdvanceDay();
            Check(h.Clock.Day==2 && w.Ores.Forge.State==HeatState.Ready && !w.UseForge(),"ready in overview");
            w.SetMode(false);
            w.Step(Vector2.zero,new Vector2(-270,-45),.01f);
            Shot("forge");
            Check(w.UseForge() && w.Ores.Bag.Ingots==1 && !w.UseForge(),"collect once");
            w.Step(Vector2.zero,new Vector2(270,45),.01f);
            Check(w.DropIngot() && w.Ores.Bag.Ingots==0 && w.Ores.GroundCount==5,"drop ingot");
            Check(w.TakeOre() && w.Ores.Bag.Ingots==1 && w.Ores.Bag.Weight==2000,"recover ingot");
            for(int i=0;i<22;i++) w.Step(Vector2.down,Vector2.zero,.05f);
            for(int i=0;i<5;i++) w.Step(Vector2.left,Vector2.zero,.05f);
            w.Step(Vector2.zero,new Vector2(100,10),.02f);
            var rot=Camera.main.transform.rotation;
            Check(Camera.main.transform.forward.x>.1f,"mouse");
            p=w.Position;
            h.Purse.Credit(5);
            h.Clock.Advance(2880);
            w.SetMode(true);
            w.Step(Vector2.right,Vector2.one,.1f);
            Check(Camera.main.orthographic && w.Position==p,"overview");
            w.SendMessage("LateUpdate"); Shot("iso");
            Check(smith.gameObject.activeInHierarchy && !left.gameObject.activeInHierarchy && !right.gameObject.activeInHierarchy,"overview shows smith only");
            w.SetMode(false);
            Check(!Camera.main.orthographic && Camera.main.transform.rotation==rot && p==w.Position && h.Clock.Day==3 && h.Purse.Gold==1,"return");
            Physics.SyncTransforms();
            for(int i=0;i<80;i++) w.Step(Vector2.right,Vector2.zero,.05f);
            Check(w.Position.x>2 && w.Position.x<4.9f,"collision "+w.Position);
            w.Warp(new Vector3(0,.03f,1.2f),0,20);
            Check(w.HeatIron() && !w.HeatIron(),"reheat");
            w.Journey.Tick(3);
            Check(w.HeatIron() && w.Journey.stage==Stage.Tongs,"lift");
            w.Warp(new Vector3(-.68f,.03f,-.9f),0,26);
            w.SendMessage("LateUpdate"); Shot("tongs");
            Check(palm.GetBlendShapeWeight(0)>99 && left.Find("Forging tongs").gameObject.activeInHierarchy && !right.Find("Mallet").gameObject.activeInHierarchy,"hot ingot changes grip");
            Check(w.Interact() && w.Journey.stage==Stage.Anvil,"anvil");
            w.SendMessage("LateUpdate");Shot("raw");
            Check(w.IronShape==0,"unworked billet");
            w.Journey.Tick(.36f);
            Check(w.Hit() && w.Journey.good==1,"timing");
            w.AdvanceSwing(.145f); w.Effects(.15f); w.SendMessage("LateUpdate"); Shot("impact");
            var head=right.TransformPoint(new Vector3(-.029f,.279f,.181f));
            Check(Vector3.Distance(head,w.ImpactPosition)<.01f && right.Find("Mallet").gameObject.activeInHierarchy,"hammer meets billet");
            w.AdvanceSwing(.3f);w.SendMessage("LateUpdate");
            Check(Vector3.Distance(head,right.TransformPoint(new Vector3(-.029f,.279f,.181f)))>.25f,"swing recovery");
            Check(Mathf.Abs(w.IronShape-.2f)<.001f,"one strike deforms steel");
            w.Warp(new Vector3(-2.94f,.03f,-2.13f),40,8);
            Check(w.AtStool && !w.TakeBreak(),"no rest during work");
            w.Warp(new Vector3(-.68f,.03f,-.9f),0,26);
            Check(w.Save("test"),"manual save");
            w.Journey.Tick(40);
            Check(w.Journey.stage==Stage.Cold && w.Load("test") && w.Journey.strikes==1 && w.Journey.stage==Stage.Anvil,"restore halfway");
            for(int strike=1;strike<5;strike++) { w.Journey.Tick(1/1.4f); Check(w.Journey.Strike(),"hammer "+strike); }
            w.SendMessage("LateUpdate");Shot("drawn");
            w.Warp(new Vector3(-2.72f,.03f,.2f),-90,22);
            w.SendMessage("LateUpdate");Shot("water");
            Check(w.Interact() && w.Journey.stage==Stage.Quenched,"water");
            w.Warp(new Vector3(2.74f,.03f,.2f),90,22);
            Check(w.Interact() && w.Journey.stage==Stage.Finished,"wheel");
            w.SendMessage("LateUpdate");
            Check(right.Find("Knife").gameObject.activeInHierarchy && !right.Find("Mallet").gameObject.activeInHierarchy,"finished blade equipped");
            Shot("knife");
            w.Warp(new Vector3(1.32f,.03f,-1.42f),90,4);
            long cash=h.Purse.Balance;
            Check(w.Interact() && h.Purse.Balance==cash+105 && !w.Interact(),"sale once");
            w.SendMessage("LateUpdate");
            Check(!right.Find("Knife").gameObject.activeInHierarchy && right.Find("Mallet").gameObject.activeInHierarchy,"blade handed over");
            Check(w.Save("test") && w.Load("test") && !w.Interact() && h.Purse.Balance==cash+105,"sale persisted");
            w.Warp(new Vector3(0,.03f,-2.65f),180,0);
            Check(w.Travel() && w.Outside,"exit");
            w.SendMessage("LateUpdate"); Shot("cadia");
            Check(right.Find("Kazma").gameObject.activeInHierarchy && !right.Find("Mallet").gameObject.activeInHierarchy,"pick equipped outdoors");
            h.Clock.Restore(1140);
            w.Warp(Cadia.Start,85,3);
            w.SendMessage("LateUpdate");
            Shot("street"); MarketChecks();
            w.Atlas(true);
            Check(w.AtlasOpen && !w.Ride(2),"unexplored destination locked");
            Check(w.Road(3)>510 && w.Road(8)>480,"routes include mountain bends and river crossing");
            for(int goal=0;goal<Cadia.Places.Length;goal++)Check(w.Road(goal)<1500,"connected "+Cadia.Names[goal]);
            w.Atlas(false);
            void View(string file,Vector3 from,Vector3 to,float fov=53)
            {
                var cam=Camera.main;
                left.gameObject.SetActive(false);right.gameObject.SetActive(false);
                cam.transform.SetPositionAndRotation(Cadia.Point(from.x,from.y,from.z),Quaternion.LookRotation(to-from));
                cam.fieldOfView=fov;w.PrepareValleyShot();
                Shot(file);
                cam.fieldOfView=67;
            }
            View("city",new(-68,93,-145),new(0,18,5),51);
            View("region",new(-47,406,-561),new(0,10,0),65);
            View("market",new(-13,18.72f,-3),new(6,19,3),58);
            View("stalls",new(-54,18.65f,-1.5f),new(-39,18.4f,-.23f),58); View("shop",new(-58,19,3),new(-61,19,-4),61); View("gate",new(0,19,-129),new(0,22,-90),54);
            View("span",new(-47,13,-242),new(0,8,-235),49);
            View("castle",new(368,125,235),new(346,90,332));
            View("brook",new(-358,34.6f,145),new(-350,34.6f,154));
            View("lake",new(-240,10,-328),new(-348,6,-328));
            View("farm",new(212,22,68),new(207,20,89));
            View("mill",new(307,13,-199),new(291,12,-180));
            View("road",new(-31,84,333),new(0,13,0));
            w.Warp(w.DepositAt(3)+new Vector3(0,.08f,-9),0,3);
            w.SendMessage("LateUpdate");
            Shot("ridge");
            w.Warp(w.DepositAt(3)+new Vector3(0,.08f,-2.3f),0,25);
            Physics.SyncTransforms();
            Check(w.AimVein()==3,"iron targeting "+w.AimVein()+" "+w.Position+" "+w.DepositAt(3));Check(w.Hit(),"mine iron");
            Check(w.Save("test") && w.Load("test") && w.hits[3]==1 && w.Hit(),"mine persistence");
            Check(w.Load("test"),"reload vein");
            Check(w.Hit() && w.Save("test") && w.Load("test") && w.Hit() && w.Ores.Bag.Count==1,"extract iron");
            w.Warp(Cadia.Start,180,0);
            Check(w.Travel() && !w.Outside && w.Ores.Bag.Count==1,"home");
            void Walk(string name,params Vector2[] stops)
            {
                Vector2 first=stops[0];
                w.Warp(Cadia.Point(first.x,w.Altitude(first.x,first.y)+.08f,first.y),0,0);
                for(int k=1;k<stops.Length;k++)
                {
                    int count=0;
                    Vector2 Delta()=>stops[k]-new Vector2(w.Position.x-Cadia.Origin,w.Position.z);
                    while(Delta().magnitude>.34f && count++<1420)
                        w.Step(Delta().normalized,Vector2.zero,.05f);
                    Check(Delta().magnitude<.45f,name+" -> "+stops[k]+" "+w.Position);
                }
            }
            Walk("West",new(-6,0),new(-94,0),new(-125,2),new(-158,17),new(-197,22),new(-227,57),new(-273,64),new(-295,99),new(-334,115),new(-350,147),new(-350,152));
            Walk("South",new(0,-6),new(0,-95),new(5,-136),new(0,-185),new(0,-283),new(3,-313),new(-17,-364),new(-71,-359),new(-141,-382),new(-196,-368),new(-216,-330),new(-246,-330),new(-262,-330));
            Walk("North",new(0,6),new(0,91),new(-5,129),new(12,173),new(-23,201),new(-65,226),new(-60,241),new(17,272),new(19,285),new(-62,315),new(-70,331),new(-11,356),new(-7,371),new(-35,388),new(-35,395));
            Walk("East",new(6,0),new(92,0),new(136,3),new(176,35),new(209,71),new(252,89),new(277,142),new(313,178),new(295,203),new(274,223),new(319,242),new(365,254),new(382,274),new(340,294),new(346,318));
            Walk("Mill",new(136,3),new(171,-25),new(222,-41),new(255,-107),new(286,-147),new(301,-171),new(333,-167),new(370,-191),new(370,-290));
            w.Warp(w.DepositAt(0)+new Vector3(0,.08f,-2.3f),0,25);
            Physics.SyncTransforms();
            w.AdvanceSwing(.5f);
            Check(w.AimVein()==0 && w.Hit(),"brook copper");
            Check(w.Save("test") && w.Load("test") && w.Hit() && w.Save("test") && w.Load("test") && w.Hit() && w.Ores.Bag.Copper==1,"mine copper");
            File.WriteAllText("Logs/TestRun.json","broken");
            Check(w.Load("test") && w.hits[0]==1,"recover backup");
            w.VisitDistrict();
            int known=w.Discovered;
            Check((known&4)==4 && w.Save("test"),"copper discovery");
            Check(w.Ride(0) && w.Travel() && w.Load("test") && w.Discovered==known,"travel and discovery restore");
            Check(w.Ride(0) && w.Ride(2) && w.AimVein()==0,"return to active deposit");
            var filePath="Logs/TestRun.json";
            string data=File.ReadAllText(filePath);
            string v1=System.Text.RegularExpressions.Regex.Replace(data,@"""version""\s*:\s*\d+","\"version\":1");
            v1=System.Text.RegularExpressions.Regex.Replace(v1,@"""position""\s*:\s*\{[^}]*\}","\"position\":{\"x\":107,\"y\":5,\"z\":27}");
            v1=System.Text.RegularExpressions.Regex.Replace(v1,@"""hits""\s*:\s*\[[^\]]*\]","\"hits\":[2,1,0,2,0,0]");
            v1=System.Text.RegularExpressions.Regex.Replace(v1,@"""returns""\s*:\s*\[[^\]]*\]","\"returns\":[0,0,0,0,0,0]");
            File.WriteAllText(filePath,v1);
            Check(w.Load("test") && w.hits.Length==Cadia.Mines.Length && w.hits[3]==2 && w.hits[6]==0 &&
                Vector3.Distance(w.Position,Cadia.Start)<.1f,"0.3.1 outdoor migration and stable deposit IDs");
            File.WriteAllText(filePath,data);
            Check(w.Load("test"),"restore valley save");
            w.Warp(Cadia.Point(25,w.Altitude(25,-175)+.07f,-175),180,0);
            for(int i=0;i<480;i++)w.Step(Vector2.up,Vector2.zero,.05f);
            Check(w.Position.y>5.79f && w.Position.z> -231 && w.Position.z< -182,"deep water blocks crossing");
            w.Warp(Cadia.Point(498,w.Altitude(498,72)+.08f,72),90,0);
            for(int i=0;i<91;i++)w.Step(Vector2.up,Vector2.zero,.05f);
            Check(w.Position.x<=2500 && w.Position.x>2499,"world boundary");
            h.Clock.Restore(2350);w.Warp(Cadia.Start,85,4);w.SendMessage("LateUpdate");
            View("dusk",new(-56,18.7f,-1),new(-34,19,0),53);
            w.Warp(new Vector3(0,.03f,-2.65f),0,10);
            w.AdvanceSwing(1);
            w.InspectTool(true,.4f); w.SendMessage("LateUpdate");
            Check(w.Inspect>.99f && right.localPosition.x<.18f,"tool inspection");
            Shot("inspect");
            w.InspectTool(false,.4f);
            Check(w.Inspect==0 && !w.TakeBreak(),"inspection ends and rest needs stool");
            w.Step(new Vector2(.4f,.85f),new Vector2(17,8),.05f);
            Check(w.Gait>0 && w.Stride>0 && w.Lean>0 && w.ToolLag.magnitude>.01f,"turn and walking inertia");
            w.SetSteady(false); w.BodyCamera();
            var offset=camera.position-(w.Position+Vector3.up*1.62f);
            Check(offset.magnitude>.001f && offset.magnitude<.087f,"bounded camera walk");
            w.SetSteady(true);
            Check(Vector3.Distance(camera.position,w.Position+Vector3.up*1.62f)<.0001f,"steady view");
            w.Warp(new Vector3(-2.94f,.03f,-2.13f),40,8);
            h.Clock.Restore(720);
            Check(w.TakeBreak(),"evening rest");
            w.RestStep(2.4f);
            Check(w.Resting && w.RestAmount>.8f && h.Clock.Hour>6 && h.Clock.Hour<20,"seated time passage");
            w.RestStep(3);
            w.SendMessage("LateUpdate");
            Check(!w.Resting && h.Clock.Hour==20 && w.LightLevel<.2f,"evening lighting");
            w.AimForPreview();Shot("night");
            Check(w.TakeBreak(),"morning rest");
            w.RestStep(5.1f);w.SendMessage("LateUpdate");
            Check(h.Clock.Day==2 && h.Clock.Hour==6 && w.LightLevel>.65f,"morning lighting");
            Check(w.Save("test") && w.Load("test") && h.Clock.Hour==6 && !w.Resting,"rest persisted");
            w.Warp(new Vector3(-1.15f,.03f,-2.09f),55,10);
            var sample=GameObject.Find("Numune hançer").transform;
            var home=sample.position;
            Vector3 guest=w.BuyerPosition;
            for(int j=0;j<310;j++)w.StepVisitor(.04f);
            Check(ankle.position.y>.02f && ankle.position.y<.15f,"foot height after walking");
            Check(w.BuyerPosition.z>guest.z+1.84f,"visitor walks to shelf");
            w.SendMessage("LateUpdate");
            Check(sample.position.y>home.y+.126f,"visitor lifts the display dagger");
            var pause=w.BuyerPosition;
            w.Warp(new Vector3(1.22f,.03f,pause.z),90,2);
            for(int j=0;j<190;j++)w.StepVisitor(.04f);
            w.SendMessage("LateUpdate");
            Check(Vector3.Distance(sample.position,home)<.003f,"visitor puts dagger back when approached");
            Check(Vector3.Distance(w.BuyerPosition,pause)<.001f,"visitor waits for player");
            w.Warp(new Vector3(-1.15f,.03f,-2.09f),55,10);
            for(int j=0;j<246;j++)w.StepVisitor(.04f);
            Check(Vector3.Distance(w.BuyerPosition,guest)<.03f,"visitor returns to door");
            TradeChecks(w,h);
            MiningChecks(w,h);
            MiningBookProof.Run(w);
            if (Application.isBatchMode) EditorApplication.Exit(0); else EditorApplication.ExitPlaymode();
        }
        catch(System.Exception e) { Debug.LogException(e); File.AppendAllText("Logs/WorkshopChecks.txt",e.ToString()); if (Application.isBatchMode) EditorApplication.Exit(1); else EditorApplication.ExitPlaymode(); }
    }
}
