namespace LanternHollow
{
    using UnityEngine;

    public class Target : MonoBehaviour
    {
        private Breakable breakable;
        private GameManager gameManager;
        private bool dead;
        private bool dazed;
        private SpriteRenderer sprite;
        private Sprite dazedSprite;

        // Cache references. The GameManager lives in the scene, so it is found at runtime.
        private void Awake()
        {
            breakable = GetComponent<Breakable>();
            gameManager = UnityEngine.Object.FindFirstObjectByType<GameManager>();
            sprite = GetComponent<SpriteRenderer>();
            dazedSprite = Resources.Load<Sprite>("Art/target_manager_dazed");
        }

        // Die when the target falls below KillY or leaves the side bounds.
        private void Update()
        {
            if (!dazed && dazedSprite != null && sprite != null && breakable.health <= Tuning.TargetHealth * Tuning.TargetDazedFraction)
            {
                dazed = true;
                sprite.sprite = dazedSprite;
            }

            Vector2 pos = transform.position;
            if (pos.y < Tuning.KillY || pos.x < -Tuning.BoundsX || pos.x > Tuning.BoundsX)
            {
                Die();
            }
        }

        // Called once by Breakable when health reaches zero, or by Die(). Tells GameManager.
        public void NotifyDestroyed()
        {
            if (dead) return;
            dead = true;
            if (gameManager != null)
            {
                gameManager.TargetDestroyed();
            }
        }

        // Force the target to die through the normal Breakable path.
        public void Die()
        {
            if (dead) return;
            breakable.ApplyDamage(breakable.health + 1f);
        }
    }
}
