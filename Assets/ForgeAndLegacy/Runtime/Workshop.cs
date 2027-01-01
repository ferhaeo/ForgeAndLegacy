using UnityEngine;
using UnityEngine.InputSystem;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop : MonoBehaviour
    {
        public Ledger Book {get; private set;}=new Ledger();
        Camera view;
        CharacterController player;
        GameObject marker;
        WorkshopArt room;
        public OreField Ores { get; private set; }
        public bool TakeOre() => !Isometric && Ores.Take(Position);
        public bool DropOre() => !Isometric && Ores.Drop(Position,player.transform.forward);
        public bool UseForge()
        {
            bool used=!Isometric && Journey.stage!=Stage.Heating && Ores.UseForge(Position,Book);
            if(used && Ores.Forge.State==HeatState.Smelting)BreathSound();
            if(used){room.Reach();Sound(Ores.Forge.State==HeatState.Smelting?"Stone":"Ring",.25f);}
            return used;
        }
        public bool DropIngot() => !Isometric && Ores.Drop(Position,player.transform.forward,true);
        float yaw, pitch = 10;
        bool captured;
        public bool Isometric { get; private set; }
        public Vector3 Position => player.transform.position;

        void Awake()
        {
            roster=LoadTown();
            view = Camera.main;
            room = new WorkshopArt(transform);
            room.Build();
            Ores = new OreField(room);
            var body = new GameObject("Blacksmith");
            body.layer=LayerMask.NameToLayer("Ignore Raycast"); // The camera sits inside this capsule.
            body.transform.SetParent(transform);
            body.transform.position = new Vector3(0,0.02f,-2.65f);
            player = body.AddComponent<CharacterController>();
            player.height = 1.8f;
            player.center = Vector3.up * .9f;
            player.radius = .32f;
            player.stepOffset = .18f;
            marker = room.Smith(body.transform);
            smithHeight=marker.transform.localScale.y;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.09f,.125f,.16f);
            view.nearClipPlane = .035f;
            view.fieldOfView = 67;
            room.BuildJourney(view);
            room.Detail(view);
            SetupJourney();
            LoadSettings();
            SetMode(false);
        }

        void Capture(bool value)
        {
            captured = value;
            if (Testing) return;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }

        public void SetMode(bool overview)
        {
            if (Outside && overview) return;
            ResetMotion();
            Isometric = overview;
            view.orthographic = overview;
            ShowSmith(overview,!intro || overview);
            room.NearWalls.SetActive(!overview);
            Capture(!overview && !intro);
            Aim();
        }

        Renderer[] modelParts;
        void ShowSmith(bool visible,bool active)
        {
            modelParts ??= marker.GetComponentsInChildren<Renderer>(true);
            foreach(var part in modelParts)
            {
                part.shadowCastingMode=visible ? UnityEngine.Rendering.ShadowCastingMode.On :
                    UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                if(part is SkinnedMeshRenderer skin)skin.updateWhenOffscreen=true;
            }
            marker.SetActive(active);
        }

        void Aim()
        {
            if (Isometric)
            {
                var rotation = Quaternion.Euler(35.264f,45,0);
                view.orthographicSize = Mathf.Max(6.5f,8.7f/view.aspect);
                view.transform.SetPositionAndRotation(Vector3.up * 1.1f - rotation * Vector3.forward * 22, rotation);
            }
            else view.transform.SetPositionAndRotation(Position + Vector3.up * (player.height-.18f),Quaternion.Euler(pitch,yaw,0));
        }

        public void Step(Vector2 input, Vector2 look, float dt)
        {
            if (Isometric) { Aim(); return; }
            yaw += look.x * .11f;
            pitch = Mathf.Clamp(pitch - look.y * .11f,-80,80);
            player.transform.rotation = Quaternion.Euler(0,yaw,0);
            Vector3 dir = Vector3.ClampMagnitude(new Vector3(input.x,0,input.y),1);
            var beforeMove=Position;
            Walk(dir,dt);
            if(Outside && Underground<0 && (!Cadia.Inside(Position.x,Position.z) || Position.y<Cadia.Water-.19f))
            {
                player.enabled=false; player.transform.position=beforeMove; player.enabled=true;
                Tell(Position.y<Cadia.Water+.5f?"Derin su   •   Köprüden geç":"Cadia sınırı");
            }
            if(Hitched && !Tow())
            {
                player.enabled=false;player.transform.position=beforeMove;player.enabled=true;
                Tell("Araba takıldı   •   J ile bırak");
            }
            Motion(player.isGrounded?Position-beforeMove:Vector3.zero,input,look,dt);
            Aim();
        }

        void LateUpdate() { if(InTour){PanoramaAt(tourTime);return;} ShopFrame();room.DisplayPost(hud.Clock.Events);room.TimeOfDay(hud.Clock.Elapsed,Outside,Isometric); if(Underground>=0)room.UndergroundLight();else if(Outside)room.ValleyFrame(view);room.Flicker(Time.time); UpdateTools(); }
        int lastAction = -5;
        public void HandleOreKey(KeyCode key)
        {
            if (Blocked || LedgerOpen || AtlasOpen || Resting || intro || menu || !captured || Isometric || Time.frameCount-lastAction <= 1) return;
            lastAction = Time.frameCount;
            if (key == KeyCode.E) { if(TakeOre()){Sound("Stone",.32f); room.Reach();} }
            else if (key == KeyCode.Q) DropOre();
            else if (key == KeyCode.F) UseForge();
            else if (key == KeyCode.G) DropIngot();
        }
        int lastSwitch = -5;
        public void Toggle()
        {
            if (Blocked || LedgerOpen || AtlasOpen || Resting || intro || menu || Time.frameCount - lastSwitch <= 1) return;
            lastSwitch = Time.frameCount;
            SetMode(!Isometric);
        }
        void Update()
        {
            if(draft!=null){SettingsInput();return;}
            if(InTour){TourUpdate();return;}
            if(admin)frameSeconds=Mathf.Lerp(frameSeconds,Time.unscaledDeltaTime,.1f);
            if(SpecialInput())return;
            if(!intro && !menu && !Testing && !LedgerOpen && !AtlasOpen && !Resting && !Blocked &&
                Time.unscaledTime>=noticeTime && personal.PopReminder(out int client,out bool late))
            {
                Tell(Guilds.Name(client)+(late?" için verdiğin sözün süresi geçti.":
                    " için son iki saat    ·    B   Sözlerim"));
                noticeTime=Time.unscaledTime+4;
            }
            if(LedgerOpen)
            {
                if(Down(KeyCode.B)||Down(KeyCode.Escape))OpenLedger(false);
                return;
            }
            if(!intro && !menu && !Resting && !AtlasOpen && Down(KeyCode.B))
            {
                if(Story && !tale.quiet && !tale.readEnding){StoryLedger();return;}
                if(Outside)Browse(Page.Mining,Ware.Iron);
                OpenLedger(true);
                return;
            }
            if(AtlasOpen)
            {
                if(Down(KeyCode.M)||Down(KeyCode.Escape)) Atlas(false);
                return;
            }
            if(!intro) Ores.Tick(Time.deltaTime);
            if (JourneyUpdate()) return;
            if (Down(KeyCode.Tab)) { Toggle(); return; }
            if (Isometric) { Aim(); return; }
            if (Down(KeyCode.Escape)) Capture(false);
            if (captured && Cursor.lockState != CursorLockMode.Locked) Capture(false);
            if (!captured)
            {
                if (Down(KeyCode.Mouse1)) Capture(true);
                return;
            }
            if (Down(KeyCode.E)) HandleOreKey(KeyCode.E);
            else if (Down(KeyCode.Q)) HandleOreKey(KeyCode.Q);
            else if (Down(KeyCode.F)) HandleOreKey(KeyCode.F);
            else if (Down(KeyCode.G)) HandleOreKey(KeyCode.G);
            float dt=Mathf.Min(Time.deltaTime,.05f);
            var intent=new Vector2(Axis(KeyCode.D,KeyCode.A),Axis(KeyCode.W,KeyCode.S));
            var m=Mouse.current;
            Step(EaseInput(intent,dt),m==null?Vector2.zero:Look(m.delta.ReadValue()),dt);
            BodyCamera();
        }
        void OnApplicationFocus(bool focus) { if (!focus) Capture(false); }
        void OnDisable() { Time.timeScale=1; Capture(false); }
        void OnDestroy() { if(vellum)Destroy(vellum);room?.Dispose(); }
    }
}
