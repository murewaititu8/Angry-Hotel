using LanternHollow;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LanternHollow.Tests
{
    // Tests for the numbers of the launcher, breaking and score systems.
    // Each assert fails if the matching number in Tuning.cs is changed to a silly value.
    public class GameRulesTests
    {
        [Test]
        public void Level_Has_Five_Birds()
        {
            Assert.That(Tuning.BirdsPerLevel, Is.EqualTo(5f));
        }

        [Test]
        public void Launch_Speed_Is_Strong_Enough_To_Reach_The_Structures()
        {
            // Maximum launch speed is the full pull times LaunchPower. 18 units per second at the moment.
            float maxSpeed = Tuning.MaxDragRadius * Tuning.LaunchPower;
            Assert.That(maxSpeed, Is.InRange(14f, 22f));
        }

        [Test]
        public void Score_Values_Are_Two_And_Five()
        {
            Assert.That(Tuning.TargetPoints, Is.EqualTo(2));
            Assert.That(Tuning.TrunkPoints, Is.EqualTo(5));
        }

        [Test]
        public void Max_Score_Of_Level_01_Is_Eleven()
        {
            var level = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level01.prefab");
            Assert.That(level, Is.Not.Null);

            int targets = level.GetComponentsInChildren<Target>().Length;
            int trunks = 0;
            foreach (var b in level.GetComponentsInChildren<Breakable>())
                if (b.kind == Breakable.Kind.Trunk) trunks++;

            Assert.That(targets, Is.EqualTo(3));
            Assert.That(trunks, Is.EqualTo(1));
            Assert.That(Scoring.MaxScore(targets, trunks), Is.EqualTo(11));
        }

        [Test]
        public void Score_Colour_Runs_From_Dark_Green_To_Neon_Green()
        {
            Color neon = new Color32(57, 255, 20, 255);
            Assert.That(Scoring.ShadeFor(11, 11), Is.EqualTo(neon));

            Color zero = Scoring.ShadeFor(0, 11);
            Color half = Scoring.ShadeFor(5, 11);
            Assert.That(zero.g, Is.LessThan(half.g));
            Assert.That(half.g, Is.LessThan(neon.g));
        }

        [Test]
        public void Blocks_Are_Tougher_Than_Managers()
        {
            Assert.That(Tuning.TrunkHealth, Is.GreaterThan(Tuning.PlankHealth));
            Assert.That(Tuning.PlankHealth, Is.GreaterThan(Tuning.TargetHealth));
        }

        [Test]
        public void Damage_Below_Health_Reduces_Health_Without_Destroying()
        {
            var go = new GameObject("TestPlank");
            var breakable = go.AddComponent<Breakable>();
            breakable.health = Tuning.PlankHealth;

            breakable.ApplyDamage(4f);

            Assert.That(breakable.health, Is.EqualTo(Tuning.PlankHealth - 4f).Within(0.001f));
            Object.DestroyImmediate(go);
        }
    }
}
