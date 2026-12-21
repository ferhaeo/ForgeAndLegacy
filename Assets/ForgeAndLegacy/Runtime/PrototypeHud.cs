using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed class PrototypeHud : MonoBehaviour
    {
        private readonly WorldClock clock = new WorldClock();
        private readonly Wallet wallet = new Wallet();

        private void Start()
        {
            clock.Advance(6 * 60 * 2);
            wallet.Credit(95);
        }

        private void Update() => clock.Advance(Time.deltaTime);

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16, 16, 250, 140), GUI.skin.box);
            GUILayout.Label($"D{clock.Day}    {clock.Hour:00}:{clock.Minute:00}");
            GUILayout.Label($"Au  {wallet.Gold}      Ag  {wallet.Silver}");
            if (GUILayout.Button("+ 5 Ag")) wallet.Credit(5);
            if (GUILayout.Button("- 10 Ag")) wallet.TrySpend(10);
            if (GUILayout.Button("+ 24 h")) clock.Advance(2880);
            GUILayout.EndArea();
        }
    }
}
