using UnityEngine;

namespace MMZ5
{
    /// <summary>Sets how often the game simulates and draws.</summary>
    public static class GameClock
    {
        /// <summary>Simulation steps, and the frame rate cap, per second.</summary>
        public const int StepsPerSecond = 120;

        /// <summary>Applies the rate before the first scene loads.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Apply()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = StepsPerSecond;
            Time.fixedDeltaTime = 1f / StepsPerSecond;
        }
    }
}
