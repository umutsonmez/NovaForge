using System.Linq;
using NUnit.Framework;

namespace NovaForge.HueHaven.Tests
{
    public class HueRulesTests
    {
        private static LevelDef Level(int cap, params TubeDef[] tubes) => new LevelDef { Capacity = cap, Colors = 3, Tubes = tubes };
        private static TubeDef T(params int[] layers) => new TubeDef { Layers = layers, Hidden = new bool[layers.Length] };
        private static TubeDef T(TubeKind kind, int param, params int[] layers) => new TubeDef { Kind = kind, Param = param, Layers = layers, Hidden = new bool[layers.Length] };

        [Test]
        public void PoursWholeTopRunThatFits()
        {
            var g = new HueGame(Level(4, T(0, 1, 1), T(2, 2, 1), T()));
            Assert.IsTrue(g.Pour(0, 1, out var r));
            Assert.AreEqual(1, r.Amount, "only one free slot in the target");
            Assert.AreEqual(2, g.Count(0));
            Assert.AreEqual(4, g.Count(1));
            Assert.IsTrue(g.Pour(0, 2, out r));
            Assert.AreEqual(1, r.Amount);
            Assert.AreEqual(1, g.Top(2));
        }

        [Test]
        public void RejectsDifferentColourFullAndSameTube()
        {
            var g = new HueGame(Level(4, T(0, 1), T(2), T(0, 0, 2, 2)));
            Assert.IsFalse(g.CanPour(0, 1), "colour mismatch");
            Assert.IsFalse(g.CanPour(1, 2), "target full");
            Assert.IsFalse(g.CanPour(0, 0), "same tube");
            Assert.IsFalse(g.Pour(0, 1, out _));
            Assert.AreEqual(0, g.Moves);
        }

        [Test]
        public void CompletedTubeIsSealedAndWinDetected()
        {
            var g = new HueGame(Level(3, T(0, 0), T(0), T(1, 1, 1)));
            Assert.IsFalse(g.CanPour(2, 0), "complete tube is sealed");
            Assert.IsTrue(g.Pour(1, 0, out var r));
            Assert.IsTrue(r.Completed);
            Assert.AreEqual(HueStatus.Won, g.Status);
            Assert.IsFalse(g.CanUndo, "no undo after winning");
        }

        [Test]
        public void SolvableProbe_FindsDeadEndAndExtraTubeWayOut()
        {
            var g = new HueGame(Level(2, T(0, 1), T(1, 0)));
            Assert.IsFalse(g.HasMove);
            Assert.IsFalse(g.SolvableProbe(10_000)(), "full tubes with mixed colours: stuck");
            Assert.IsTrue(g.AddTube());
            var probe = g.SolvableProbe(10_000);
            Assert.IsTrue(g.Pour(0, 2, out _), "probe copied the position");
            Assert.IsTrue(probe(), "an empty tube solves it");
        }

        [Test]
        public void UndoRestoresStateAndMoves()
        {
            var g = new HueGame(Level(4, T(0, 1), T(1), T()));
            g.Pour(0, 1, out _);
            g.Pour(0, 2, out _);
            Assert.AreEqual(2, g.Moves);
            Assert.IsTrue(g.Undo());
            Assert.AreEqual(1, g.Moves);
            Assert.AreEqual(1, g.Count(0));
            Assert.AreEqual(0, g.Count(2));
            Assert.IsTrue(g.Undo());
            Assert.AreEqual(new[] { 0, 1 }, new[] { g.ColorAt(0, 0), g.ColorAt(0, 1) });
            Assert.IsFalse(g.Undo());
        }

        [Test]
        public void ExtraTubeIsEmptyAndSurvivesUndo()
        {
            var g = new HueGame(Level(4, T(0, 1, 0, 1), T(1, 0, 1, 0)));
            Assert.IsTrue(g.AddTube());
            Assert.AreEqual(3, g.TubeCount);
            Assert.IsTrue(g.Pour(0, 2, out _));
            Assert.IsTrue(g.Undo());
            Assert.AreEqual(3, g.TubeCount);
            Assert.AreEqual(0, g.Count(2));
            Assert.IsTrue(g.AddTube());
            Assert.IsFalse(g.AddTube(), "at most two extra tubes");
            Assert.AreEqual(2, g.Assists);
        }

        [Test]
        public void HiddenLayersRevealWhenExposed()
        {
            var tube = new TubeDef { Layers = new[] { 2, 1, 0 }, Hidden = new[] { true, true, true } };
            var g = new HueGame(Level(4, tube, T(), T()));
            Assert.IsTrue(g.IsHidden(0, 0));
            Assert.IsTrue(g.IsHidden(0, 1));
            Assert.IsFalse(g.IsHidden(0, 2), "the top layer is always visible");
            g.Pour(0, 1, out var r);
            Assert.IsTrue(r.Revealed);
            Assert.IsFalse(g.IsHidden(0, 1));
            Assert.IsTrue(g.IsHidden(0, 0));
        }

        [Test]
        public void LockedTubeOpensWhenItsColourIsDone()
        {
            var g = new HueGame(Level(2, T(TubeKind.Locked, 0, 1), T(0), T(0), T(1)));
            Assert.IsFalse(g.IsActive(0));
            Assert.IsFalse(g.CanPour(3, 0));
            Assert.IsTrue(g.Pour(1, 2, out var r));
            CollectionAssert.AreEqual(new[] { 0 }, r.Woken.ToArray());
            Assert.IsTrue(g.Pour(3, 0, out _));
            Assert.AreEqual(HueStatus.Won, g.Status);
        }

        [Test]
        public void FrozenTubeThawsAfterCompletions()
        {
            var g = new HueGame(Level(2, T(TubeKind.Frozen, 1, 1), T(0), T(0), T(1)));
            Assert.AreEqual(1, g.FrozenLeft(0));
            Assert.IsFalse(g.CanPour(0, 3));
            g.Pour(1, 2, out var r);
            Assert.AreEqual(0, g.FrozenLeft(0));
            CollectionAssert.Contains(r.Woken.ToArray(), 0);
            Assert.IsTrue(g.CanPour(0, 3));
        }

        [Test]
        public void RestrictedAndValveTubes()
        {
            var g = new HueGame(Level(4, T(0, 1), T(TubeKind.Restricted, 0), T(TubeKind.InOnly, -1, 1), T(TubeKind.OutOnly, -1, 0)));
            Assert.IsFalse(g.CanPour(0, 1), "restricted to colour 0, top is 1");
            Assert.IsTrue(g.CanPour(0, 2), "in-only accepts");
            Assert.IsFalse(g.CanPour(2, 0), "in-only never gives");
            Assert.IsFalse(g.CanPour(0, 3), "out-only never receives");
            Assert.IsTrue(g.CanPour(3, 1), "out-only gives, restricted accepts its colour");
        }

        [Test]
        public void MoveLimitEndsAndContinueAddsMoves()
        {
            var level = Level(4, T(0, 1), T(1), T(0));
            level.MoveLimit = 1;
            var g = new HueGame(level);
            g.Pour(0, 1, out _);
            Assert.AreEqual(HueStatus.OutOfMoves, g.Status);
            Assert.IsFalse(g.CanPour(0, 2));
            g.AddMoves(3);
            Assert.AreEqual(HueStatus.Playing, g.Status);
            Assert.IsTrue(g.Pour(0, 2, out _));
        }

        [Test]
        public void SolverFindsSolutionAndHintIsLegal()
        {
            var g = new HueGame(Level(4, T(0, 1, 2, 0), T(1, 2, 0, 1), T(2, 0, 1, 2), T(), T()));
            var hint = g.Hint();
            Assert.IsTrue(hint.HasValue);
            Assert.IsTrue(g.CanPour(hint.Value.from, hint.Value.to));
            var r = HueSolver.Solve(g.Board, g.State);
            Assert.IsTrue(r.Solved);
            foreach (var (f, t) in r.Moves) Assert.IsTrue(g.Pour(f, t, out _));
            Assert.AreEqual(HueStatus.Won, g.Status);
        }
    }
}
