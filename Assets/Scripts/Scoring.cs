namespace LanternHollow
{
    using UnityEngine;

    // Pure score rules, kept apart from GameManager so tests can check them without Play mode.
    public static class Scoring
    {
        // Highest possible score of a level: every manager and every trunk.
        public static int MaxScore(int targets, int trunks)
        {
            return targets * Tuning.TargetPoints + trunks * Tuning.TrunkPoints;
        }

        // Colour of the score number: dark green at 0, neon green (#39FF14) at the maximum.
        public static Color ShadeFor(int score, int maxScore)
        {
            float t = maxScore > 0 ? Mathf.Clamp01((float)score / maxScore) : 0f;
            Color dark = new Color32(31, 107, 42, 255);
            Color neon = new Color32(57, 255, 20, 255);
            return Color.Lerp(dark, neon, t);
        }
    }
}
