namespace LanternHollow
{
    using UnityEngine;

    public class SlingshotLauncher : MonoBehaviour
    {
        [Header("References")]
        public GameObject BirdPrefab;
        public Transform LaunchAnchor;
        public GameManager GameManager;

        private Bird currentBird;

        // Instantiate a bird at the anchor and wire its references.
        public void SpawnBird()
        {
            if (currentBird != null)
            {
                Destroy(currentBird.gameObject);
                currentBird = null;
            }

            var birdGO = UnityEngine.Object.Instantiate(BirdPrefab, LaunchAnchor.position, Quaternion.identity);
            currentBird = birdGO.GetComponent<Bird>();
            currentBird.LaunchAnchor = LaunchAnchor;
            currentBird.GameManager = GameManager;
        }

        // Spawn a bird and immediately set it flying with the given velocity (debug only).
        public void DebugLaunch(Vector2 velocity)
        {
            if (currentBird != null)
            {
                Destroy(currentBird.gameObject);
                currentBird = null;
            }

            var birdGO = UnityEngine.Object.Instantiate(BirdPrefab, LaunchAnchor.position, Quaternion.identity);
            currentBird = birdGO.GetComponent<Bird>();
            currentBird.LaunchAnchor = LaunchAnchor;
            currentBird.GameManager = GameManager;
            currentBird.skipStart = true;

            currentBird.GetComponent<Rigidbody2D>().isKinematic = false;
            currentBird.GetComponent<Rigidbody2D>().linearVelocity = velocity;
            currentBird.state = Bird.State.Flying;
            currentBird.launchTime = Time.time;
            GameManager.OnBirdLaunched();
        }
    }
}
