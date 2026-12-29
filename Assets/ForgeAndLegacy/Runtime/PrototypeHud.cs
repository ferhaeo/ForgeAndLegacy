using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed class PrototypeHud : MonoBehaviour
    {
        public WorldClock Clock { get; } = new WorldClock();
        public Wallet Purse { get; } = new Wallet();
        Workshop room;
        void Start()
        {
            Clock.Restore(720);
            Purse.Credit(95);
            room = gameObject.AddComponent<Workshop>();
        }
        void Update() { if(room && !room.Intro && !room.Resting) Clock.Advance(Time.deltaTime*room.ClockRate); }
        public void AdvanceDay()
        {
            Clock.Advance(2880);
            room.Ores.Tick(2880);
            room.Journey.Tick(2880);
        }
        void OnGUI()
        {
            if (!room) return;
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Tab)
            {
                room.Toggle();
                Event.current.Use();
            }
            if (Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.E || Event.current.keyCode == KeyCode.Q || Event.current.keyCode == KeyCode.F || Event.current.keyCode == KeyCode.G))
            {
                room.HandleOreKey(Event.current.keyCode);
                Event.current.Use();
            }
            room.DrawJourney();
        }
    }
}
