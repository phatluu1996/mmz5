using UnityEngine;

namespace MMZ5
{
    /// <summary>Practice target: flashes when hit and refills after being destroyed.</summary>
    [RequireComponent(typeof(Health), typeof(SpriteRenderer))]
    public sealed class TrainingDummy : MonoBehaviour
    {
        /// <summary>Seconds the dummy stays white after a hit.</summary>
        const float FlashTime = 0.12f;

        /// <summary>Seconds before a destroyed dummy refills.</summary>
        const float ReviveTime = 0.6f;

        /// <summary>Hit points of this dummy.</summary>
        Health health;

        /// <summary>Sprite that is tinted.</summary>
        SpriteRenderer body;

        /// <summary>Tint when unharmed.</summary>
        Color baseColor;

        /// <summary>Seconds of flash left.</summary>
        float flash;

        void Awake()
        {
            health = GetComponent<Health>();
            body = GetComponent<SpriteRenderer>();
            baseColor = body.color;
            health.Damaged += _ => flash = FlashTime;
            health.Died += () => Invoke(nameof(Revive), ReviveTime);
        }

        void Update()
        {
            flash -= Time.deltaTime;
            body.color = flash > 0f ? Color.white : health.Dead ? Color.black : baseColor;
        }

        /// <summary>Refills the dummy.</summary>
        void Revive() => health.Restore();
    }
}
