namespace LanternHollow
{
    using UnityEngine;

    public class Bird : MonoBehaviour
    {
        public enum State { Ready, Dragging, Flying, Done }

        [Header("References")]
        public Transform LaunchAnchor;
        public GameManager GameManager;

        [Header("State")]
        [SerializeField] public State state = State.Ready;

        private Rigidbody2D body;
        private AimPreview aim;
        private float stoppedTimer;
        public float launchTime;
        private float destroyTimer;
        public bool skipStart;
        // Cache the rigidbody reference.
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            aim = new GameObject("AimPreview").AddComponent<AimPreview>();
        }

        // Remove the aim dots together with the bird.
        private void OnDestroy()
        {
            if (aim != null)
            {
                Destroy(aim.gameObject);
            }
        }

        // Place the bird at the anchor and set it to Ready. Skipped if DebugLaunch already configured the bird.
        private void Start()
        {
            if (skipStart) return;
            skipStart = true;
            transform.position = LaunchAnchor.position;
            body.isKinematic = true;
            state = State.Ready;
        }

        // Update the bird state machine each frame.
        private void Update()
        {
            switch (state)
            {
                case State.Ready:
                    UpdateReady();
                    break;
                case State.Dragging:
                    UpdateDragging();
                    break;
                case State.Flying:
                    UpdateFlying();
                    break;
                case State.Done:
                    UpdateDone();
                    break;
            }
        }

        // Start dragging when the mouse goes down within GrabRadius and the game is Playing.
        private void UpdateReady()
        {
            if (GameManager == null || GameManager.state != GameManager.State.Playing) return;
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                float dist = Vector2.Distance(mouseWorld, LaunchAnchor.position);
                if (dist < Tuning.GrabRadius)
                {
                    state = State.Dragging;
                }
            }
        }

        // Follow the mouse while dragging, clamped to MaxDragRadius. Launch or return on release.
        private void UpdateDragging()
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 offset = mouseWorld - (Vector2)LaunchAnchor.position;
            float dist = offset.magnitude;

            if (dist > Tuning.MaxDragRadius)
            {
                offset = offset.normalized * Tuning.MaxDragRadius;
            }

            transform.position = (Vector2)LaunchAnchor.position + offset;

            // Show the predicted path while the pull is long enough to launch.
            if (dist >= Tuning.MinDrag)
            {
                Vector2 aimVelocity = ((Vector2)LaunchAnchor.position - (Vector2)transform.position) * Tuning.LaunchPower;
                aim.Show(transform.position, aimVelocity, body.gravityScale);
            }
            else
            {
                aim.Hide();
            }

            if (Input.GetMouseButtonUp(0))
            {
                aim.Hide();
                if (dist < Tuning.MinDrag)
                {
                    // Return to anchor, no bird used.
                    transform.position = LaunchAnchor.position;
                    state = State.Ready;
                }
                else
                {
                    // Launch toward and past the anchor.
                    Vector2 velocity = ((Vector2)LaunchAnchor.position - (Vector2)transform.position) * Tuning.LaunchPower;
                    body.isKinematic = false;
                    body.linearVelocity = velocity;
                    state = State.Flying;
                    launchTime = Time.time;
                    GameManager.OnBirdLaunched();
                }
            }
        }

        // Monitor finished conditions while flying.
        private void UpdateFlying()
        {
            bool finished = false;

            if (body.linearVelocity.magnitude < Tuning.BirdStopSpeed)
            {
                stoppedTimer += Time.deltaTime;
                if (stoppedTimer >= Tuning.BirdStopSeconds)
                {
                    finished = true;
                }
            }
            else
            {
                stoppedTimer = 0f;
            }

            if (Time.time - launchTime > Tuning.BirdMaxFlightSeconds)
            {
                finished = true;
            }

            Vector2 pos = transform.position;
            if (pos.x < -Tuning.BoundsX || pos.x > Tuning.BoundsX || pos.y < Tuning.KillY)
            {
                finished = true;
            }

            if (finished)
            {
                state = State.Done;
                GameManager.OnBirdFinished();
            }
        }

        // Wait BirdDestroyDelay, then destroy the bird object.
        private void UpdateDone()
        {
            destroyTimer += Time.deltaTime;
            if (destroyTimer >= Tuning.BirdDestroyDelay)
            {
                Destroy(gameObject);
            }
        }
    }
}
