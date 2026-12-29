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
            SteadyCamera=PlayerPrefs.GetInt("Cadia.SteadyCamera",0)==1;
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

        void LateUpdate() { if(InTour){PanoramaAt(tourTime);return;} room.TimeOfDay(hud.Clock.Elapsed,Outside,Isometric); if(Underground>=0)room.UndergroundLight();else if(Outside)room.ValleyFrame(view);room.Flicker(Time.time); UpdateTools(); }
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
            if(InTour){TourUpdate();return;}
            if(admin)frameSeconds=Mathf.Lerp(frameSeconds,Time.unscaledDeltaTime,.1f);
            if(SpecialInput())return;
            if(LedgerOpen)
            {
                if(Input.GetKeyDown(KeyCode.B)||Input.GetKeyDown(KeyCode.Escape))OpenLedger(false);
                return;
            }
            if(!intro && !menu && !Resting && !AtlasOpen && Input.GetKeyDown(KeyCode.B))
            {
                if(Story && !tale.quiet && !tale.readEnding){StoryLedger();return;}
                if(Outside)Browse(Page.Mining,Ware.Iron);
                OpenLedger(true);
                return;
            }
            if(AtlasOpen)
            {
                if(Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Escape)) Atlas(false);
                return;
            }
            if(!intro) Ores.Tick(Time.deltaTime);
            if (JourneyUpdate()) return;
            var k = Keyboard.current;
            var m = Mouse.current;
            if ((k != null && k.tabKey.wasPressedThisFrame) || Input.GetKeyDown(KeyCode.Tab)) { Toggle(); return; }
            if (Isometric) { Aim(); return; }
            if (k != null && k.escapeKey.wasPressedThisFrame) Capture(false);
            if (captured && Cursor.lockState != CursorLockMode.Locked) Capture(false);
            if (!captured)
            {
                if (m != null && m.rightButton.wasPressedThisFrame) Capture(true);
                return;
            }
            if (k == null) return;
            if (k.eKey.wasPressedThisFrame || Input.GetKeyDown(KeyCode.E)) HandleOreKey(KeyCode.E);
            else if (k.qKey.wasPressedThisFrame || Input.GetKeyDown(KeyCode.Q)) HandleOreKey(KeyCode.Q);
            else if (k.fKey.wasPressedThisFrame || Input.GetKeyDown(KeyCode.F)) HandleOreKey(KeyCode.F);
            else if (k.gKey.wasPressedThisFrame || Input.GetKeyDown(KeyCode.G)) HandleOreKey(KeyCode.G);
            float dt=Mathf.Min(Time.deltaTime,.05f);
            var intent=new Vector2(k.dKey.ReadValue()-k.aKey.ReadValue(),k.wKey.ReadValue()-k.sKey.ReadValue());
            Step(EaseInput(intent,dt),m == null ? Vector2.zero : m.delta.ReadValue(),dt);
            BodyCamera();
        }
        void OnApplicationFocus(bool focus) { if (!focus) Capture(false); }
        void OnDisable() { Time.timeScale=1; Capture(false); }
        void OnDestroy() { if(vellum)Destroy(vellum);room?.Dispose(); }
    }
}
