using System;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;

namespace NovaForge.HueHaven.Tests
{
    public class HueLevelTests
    {
        private static void AssertSolutionWins(LevelDef level)
        {
            var g = new HueGame(level);
            foreach (var (f, t) in level.Solution)
                Assert.IsTrue(g.Pour(f, t, out _), $"{level.Id}: illegal solution move {f}->{t} at move {g.Moves}");
            Assert.AreEqual(HueStatus.Won, g.Status, level.Id);
            if (level.MoveLimit > 0) Assert.LessOrEqual(level.Solution.Count, level.MoveLimit, level.Id);
        }

        private static void AssertWellFormed(LevelDef level)
        {
            var counts = new int[level.Colors];
            foreach (var t in level.Tubes)
            {
                Assert.LessOrEqual(t.Layers.Length, level.Capacity);
                foreach (var c in t.Layers) counts[c]++;
            }
            foreach (var c in counts) Assert.AreEqual(level.Capacity, c, level.Id + " every colour fills exactly one tube");
            var g = new HueGame(level);
            for (int t = 0; t < g.TubeCount; t++) Assert.IsFalse(g.IsComplete(t), level.Id + " starts with a finished tube");
        }

        [Test]
        public void JourneyLevelsAreSolvableAndWellFormed()
        {
            var sw = Stopwatch.StartNew();
            for (int n = 1; n <= 160; n++)
            {
                var l = HueLevels.Get(GameMode.Relax, n);
                AssertWellFormed(l);
                AssertSolutionWins(l);
            }
            TestContext.WriteLine($"160 journey levels in {sw.ElapsedMilliseconds} ms");
        }

        [Test]
        public void OtherModesAreSolvable()
        {
            for (int n = 1; n <= 60; n += 3)
            {
                var c = HueLevels.Get(GameMode.Challenge, n);
                AssertWellFormed(c);
                AssertSolutionWins(c);
                Assert.Greater(c.MoveLimit, 0, "challenge levels have a move limit");
            }
            for (int n = 1; n <= 30; n += 4)
            {
                var m = HueLevels.Get(GameMode.Master, n);
                Assert.AreEqual(5, m.Capacity);
                AssertWellFormed(m);
                AssertSolutionWins(m);
            }
            var d = HueLevels.Get(GameMode.Daily, HueLevels.DailyNumber(new DateTime(2026, 12, 7)));
            AssertWellFormed(d);
            AssertSolutionWins(d);
        }

        [Test]
        public void GenerationIsDeterministic()
        {
            var a = HueLevels.Generate(HueLevels.Spec(GameMode.Relax, 37));
            var b = HueLevels.Generate(HueLevels.Spec(GameMode.Relax, 37));
            Assert.AreEqual(a.Tubes.Length, b.Tubes.Length);
            for (int i = 0; i < a.Tubes.Length; i++) CollectionAssert.AreEqual(a.Tubes[i].Layers, b.Tubes[i].Layers);
            Assert.AreEqual(a.Solution, b.Solution);
        }

        [Test]
        public void MechanicsArriveOnTheirLevels()
        {
            Assert.IsFalse(HueLevels.Get(GameMode.Relax, HueLevels.FirstHidden - 1).HasHidden);
            Assert.IsTrue(HueLevels.Get(GameMode.Relax, HueLevels.FirstHidden).HasHidden);
            Assert.IsTrue(HueLevels.Get(GameMode.Relax, HueLevels.FirstLocked).Uses(TubeKind.Locked));
            Assert.IsTrue(HueLevels.Get(GameMode.Relax, HueLevels.FirstFrozen).Uses(TubeKind.Frozen));
            Assert.IsTrue(HueLevels.Get(GameMode.Relax, HueLevels.FirstRestricted).Uses(TubeKind.Restricted));
            Assert.IsTrue(HueLevels.Get(GameMode.Relax, HueLevels.FirstValves).Uses(TubeKind.OutOnly));
            for (int n = 1; n < HueLevels.FirstLocked; n++)
                Assert.IsTrue(HueLevels.Get(GameMode.Relax, n).Tubes.All(t => t.Kind == TubeKind.Normal), "no special tubes before level 41: " + n);
        }

        [Test]
        public void IdsRoundTrip()
        {
            foreach (var mode in new[] { GameMode.Relax, GameMode.Challenge, GameMode.Master, GameMode.Daily })
            {
                var id = HueLevels.Id(mode, 20261207);
                Assert.IsTrue(HueLevels.TryParse(id, out var m, out var n));
                Assert.AreEqual(mode, m);
                Assert.AreEqual(20261207, n);
            }
        }
    }
}

namespace NovaForge.HueHaven.Tests
{
    public class HueDifficultyReport
    {
        [Test]
        public void Report()
        {
            foreach (int n in new[] { 1, 2, 3, 5, 8, 9, 12, 19, 21, 29, 35, 41, 49, 61, 81, 101, 150, 300 })
            {
                var l = HueLevels.Get(GameMode.Relax, n);
                var kinds = string.Join(",", System.Linq.Enumerable.Select(l.Tubes, t => t.Kind.ToString()[0]));
                NUnit.Framework.TestContext.WriteLine($"R{n}: colors={l.Colors} tubes={l.Tubes.Length} sol={l.Solution.Count} diff={l.Difficulty:0.00} hidden={l.HasHidden} [{kinds}]");
            }
            foreach (int n in new[] { 1, 30, 100 })
            {
                var l = HueLevels.Get(GameMode.Challenge, n);
                NUnit.Framework.TestContext.WriteLine($"C{n}: colors={l.Colors} sol={l.Solution.Count} limit={l.MoveLimit} diff={l.Difficulty:0.00}");
            }
        }
    }
}
