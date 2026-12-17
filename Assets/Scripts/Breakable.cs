namespace LanternHollow
{
    using UnityEngine;

    public class Breakable : MonoBehaviour
    {
        public enum Kind { Plank, Trunk, Target }

        [SerializeField] public Kind kind = Kind.Plank;
        [SerializeField] public float health;
        [SerializeField] public float minImpulse;
        private bool broken;

        // Selects health and minImpulse from Tuning.cs based on Kind
        private void Awake()
        {
            switch (kind)
            {
                case Kind.Plank:
                    health = Tuning.PlankHealth;
                    minImpulse = Tuning.PlankMinImpulse;
                    break;
                case Kind.Trunk:
                    health = Tuning.TrunkHealth;
                    minImpulse = Tuning.TrunkMinImpulse;
                    break;
                case Kind.Target:
                    health = Tuning.TargetHealth;
                    minImpulse = Tuning.TargetMinImpulse;
                    break;
            }
        }

        // Reduces health by amount; destroys the object when health reaches zero
        public void ApplyDamage(float amount)
        {
            if (broken) return;
            health -= amount;
            if (health <= 0f)
            {
                broken = true;
                if (kind == Kind.Trunk && GameManager.Instance != null)
                    GameManager.Instance.AddScore(Tuning.TrunkPoints);
                var target = GetComponent<Target>();
                if (target != null)
                    target.NotifyDestroyed();
                Destroy(gameObject);
            }
        }

        // Breakable rule: sum contact normalImpulse; ignore if below minImpulse; otherwise apply damage
        private void OnCollisionEnter2D(Collision2D collision)
        {
            float impulse = 0f;
            for (int i = 0; i < collision.contacts.Length; i++)
                impulse += collision.contacts[i].normalImpulse;
            if (impulse < minImpulse) return;
            ApplyDamage(impulse);
        }
    }
}
