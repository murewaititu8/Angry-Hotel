namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 2.2f;   // units per second
        public const float Gravity = 18f;      // units per second, per second
        public const float JumpSpeed = 5.88f;  // units per second, upwards
        public const float BirdsPerLevel = 5;
        public const float LaunchPower = 9.0f;
        public const float MaxDragRadius = 2.0f;
        public const float MinDrag = 0.3f;
        public const float GrabRadius = 1.0f;
        public const float BirdStopSpeed = 0.25f;
        public const float BirdStopSeconds = 1.0f;
        public const float BirdMaxFlightSeconds = 8f;
        public const float BoundsX = 12f;
        public const float KillY = -7f;
        public const float BirdDestroyDelay = 0.5f;
        public const float NextBirdDelay = 0.75f;
        public const float SettleSpeed = 0.3f;
        public const float SettleMaxSeconds = 5f;
        public const float WinDelay = 0.8f;
        public const float PlankHealth = 14f;
        public const float PlankMinImpulse = 2.0f;
        public const float TrunkHealth = 18f;
        public const float TrunkMinImpulse = 2.5f;
        public const float TargetHealth = 6f;
        public const float TargetMinImpulse = 1.0f;
        public const float AimDotCount = 14f;
        public const float BorderThickness = 2f;  // invisible wall thickness around the camera view
        public const float AimDotScale = 0.12f;      // world size of one aim dot
        public const float AimDotTimeStep = 0.12f;   // seconds between aim dots along the predicted path
        public const float AimMinY = -3.5f;          // aim dots below this height (the ground) are hidden
        public const int AimDotSortingOrder = 6;
        public const float TargetDazedFraction = 0.5f; // manager shows the dazed face at or below this share of its health
        public const int TargetPoints = 2;           // score for each grumpy manager
        public const int TrunkPoints = 5;            // score for each trunk (box)
        public const float MusicVolume = 0.4f;       // background music volume, 0 to 1
        public const float ScoreFontSize = 56f;      // score text size, same as the birds counter
        public const float ScoreBoxWidth = 600f;     // width of the score text box
        public const float ScoreBoxHeight = 84f;     // height of the score text box
    }
}
