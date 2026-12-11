using UnityEngine;
using UnityEngine.InputSystem;

namespace MMZ5
{
    /// <summary>Test room only: shows the hero's health and state, and triggers rare events from the keyboard.</summary>
    public sealed class SandboxDebug : MonoBehaviour
    {
        [Tooltip("The hero to watch and poke.")]
        public PlayerController player;

        [Tooltip("Hit points removed by the test hit.")]
        [SerializeField] int testDamage = 4;

        [Tooltip("Seconds the test paralysis lasts.")]
        [SerializeField] float testParalysis = 2f;

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null || player == null) return;
            if (keys.hKey.wasPressedThisFrame) player.Health.TakeDamage(new DamageInfo(testDamage, -player.Facing, Team.Enemy));
            if (keys.pKey.wasPressedThisFrame) player.Paralyze(testParalysis);
            if (keys.tKey.wasPressedThisFrame) player.TeleportOut(player.ReturnToSpawn);
        }

        void OnGUI()
        {
            if (player == null || player.Health == null) return;
            string state = player.Machine.Current.GetType().Name.Replace("State", "");
            GUI.Label(new Rect(12f, 10f, 700f, 50f),
                "HP " + player.Health.Current + "/" + player.Health.Max + "   " + state +
                "\nH: take a hit   P: paralyse   T: teleport out and back");
        }
    }
}
