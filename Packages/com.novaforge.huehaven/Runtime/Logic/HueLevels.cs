using System;
using System.Collections.Generic;

namespace NovaForge.HueHaven
{
    /// <summary>What the generator should build for one level.</summary>
    public sealed class LevelSpec
    {
        public GameMode Mode;
        public int Number;
        public int Colors;
        public int Capacity = 4;
        public int Empties = 2;
        public int HiddenTubes;
        public int Locked, Frozen, Restricted, Valves;
        public bool Hard;
        /// <summary>Extra moves over the shortest known solution (challenge); 0 = no limit.</summary>
        public int MoveSlack;
        public ulong Seed;
    }

    /// <summary>
    /// Endless, deterministic levels for every mode. Each candidate is dealt from a shuffled pool, checked so it does
    /// not start half-solved, decorated with the mode's mechanics and then solved: only levels with a verified solution
    /// are returned. Several candidates are scored by search effort and the one that fits the level's difficulty wins.
    /// </summary>
    public static class HueLevels
    {
        public const int JourneyCount = 3000, ChallengeCount = 600, MasterCount = 400;
        public const int MaxColors = 14;

        /// <summary>Journey level where each mechanic first appears (with a tutorial).</summary>
        public const int FirstHidden = 21, FirstLocked = 41, FirstFrozen = 61, FirstRestricted = 81, FirstValves = 101;

        private static readonly Dictionary<string, LevelDef> Cache = new Dictionary<string, LevelDef>();
        private static readonly object Gate = new object();

        public static string Id(GameMode mode, int number) => mode switch
        {
            GameMode.Relax => "r" + number.ToString("D4"),
            GameMode.Challenge => "c" + number.ToString("D4"),
            GameMode.Master => "m" + number.ToString("D4"),
            GameMode.Event => "e" + number.ToString("D6"),
            _ => "d" + number.ToString("D8"),
        };

        public static bool TryParse(string id, out GameMode mode, out int number)
        {
            mode = GameMode.Relax;
            number = 0;
            if (string.IsNullOrEmpty(id) || id.Length < 2 || !int.TryParse(id.Substring(1), out number)) return false;
            switch (char.ToUpperInvariant(id[0]))
            {
                case 'R': mode = GameMode.Relax; return true;
                case 'C': mode = GameMode.Challenge; return true;
                case 'M': mode = GameMode.Master; return true;
                case 'D': mode = GameMode.Daily; return true;
                case 'E': mode = GameMode.Event; return true;
                default: return false;
            }
        }

        public static int CountOf(GameMode mode) => mode switch
        {
            GameMode.Relax => JourneyCount,
            GameMode.Challenge => ChallengeCount,
            GameMode.Master => MasterCount,
            _ => int.MaxValue,
        };

        /// <summary>Every 10th journey level from 9 on is a hard one (more colours, pays more).</summary>
        public static bool IsHard(GameMode mode, int n) => mode == GameMode.Relax && n >= 9 && n % 10 == 9;

        /// <summary>Daily puzzle number for a calendar date (yyyymmdd): the same puzzle for every player that day.</summary>
        public static int DailyNumber(DateTime date) => date.Year * 10000 + date.Month * 100 + date.Day;

        public static LevelDef Get(GameMode mode, int number)
        {
            var id = Id(mode, number);
            lock (Gate)
            {
                if (Cache.TryGetValue(id, out var cached)) return cached;
            }
            var level = Generate(Spec(mode, number));
            lock (Gate)
            {
                if (Cache.Count > 64) Cache.Clear();
                Cache[id] = level;
            }
            return level;
        }

        public static LevelDef Get(string id) => TryParse(id, out var m, out var n) ? Get(m, n) : throw new ArgumentException("bad level id " + id);

        public static LevelSpec Spec(GameMode mode, int n)
        {
            var s = new LevelSpec { Mode = mode, Number = n, Seed = (ulong)n * 7919UL + (ulong)mode * 1_000_003UL + 17UL };
            switch (mode)
            {
                case GameMode.Relax:
                {
                    int c = n <= 1 ? 2 : n <= 3 ? 3 : n <= 6 ? 4 : n <= 10 ? 5 : n <= 16 ? 6 : n <= 25 ? 7 : n <= 40 ? 8
                        : n <= 60 ? 9 : n <= 90 ? 10 : n <= 140 ? 11 : 12;
                    s.Hard = IsHard(mode, n);
                    if (s.Hard) c++;
                    else if (n > 10 && n % 10 == 0) c--; // breather after a hard level
                    s.Colors = Math.Min(MaxColors - 1, c);
                    s.Empties = n == 1 ? 1 : 2;
                    var r = new HueRandom(s.Seed ^ 0xA5A5UL);
                    if (n >= FirstHidden) s.HiddenTubes = n == FirstHidden ? 2 : r.Chance(0.35) ? 1 + r.Range(Math.Min(4, s.Colors / 3)) : 0;
                    if (n >= FirstLocked) s.Locked = n == FirstLocked || r.Chance(0.2) ? 1 : 0;
                    if (n >= FirstFrozen) s.Frozen = n == FirstFrozen || r.Chance(0.2) ? 1 : 0;
                    if (n >= FirstRestricted) s.Restricted = n == FirstRestricted || r.Chance(0.18) ? 1 : 0;
                    if (n >= FirstValves) s.Valves = n == FirstValves || r.Chance(0.15) ? 1 : 0;
                    // Introduce one new mechanic at a time: its first level has nothing else special.
                    if (n == FirstLocked || n == FirstFrozen || n == FirstRestricted || n == FirstValves)
                    {
                        s.HiddenTubes = 0;
                        if (n != FirstLocked) s.Locked = 0;
                        if (n != FirstFrozen) s.Frozen = 0;
                        if (n != FirstRestricted) s.Restricted = 0;
                        if (n != FirstValves) s.Valves = 0;
                    }
                    break;
                }
                case GameMode.Challenge:
                {
                    var r = new HueRandom(s.Seed ^ 0x5151UL);
                    s.Colors = Math.Min(12, 4 + n / 12);
                    s.MoveSlack = Math.Max(2, 8 - n / 40);
                    s.HiddenTubes = n >= 6 && r.Chance(0.4) ? 1 + r.Range(3) : 0;
                    s.Locked = n >= 10 && r.Chance(0.3) ? 1 : 0;
                    s.Frozen = n >= 15 && r.Chance(0.3) ? 1 : 0;
                    s.Restricted = n >= 20 && r.Chance(0.25) ? 1 : 0;
                    s.Valves = n >= 25 && r.Chance(0.25) ? 1 : 0;
                    break;
                }
                case GameMode.Master:
                {
                    var r = new HueRandom(s.Seed ^ 0x7373UL);
                    s.Capacity = 5;
                    s.Colors = Math.Min(MaxColors - 1, 7 + n / 25);
                    s.Hard = true;
                    s.HiddenTubes = r.Chance(0.5) ? 2 + r.Range(3) : 0;
                    s.Locked = r.Chance(0.4) ? 1 : 0;
                    s.Frozen = r.Chance(0.35) ? 1 : 0;
                    s.Restricted = r.Chance(0.3) ? 1 : 0;
                    s.Valves = r.Chance(0.3) ? 1 : 0;
                    break;
                }
                case GameMode.Event:
                {
                    // Ten steps per season, from relaxed to rich (step = number % 100).
                    var r = new HueRandom(s.Seed ^ 0x6E6EUL);
                    int step = n % 100;
                    s.Colors = Math.Min(11, 5 + step / 2);
                    s.HiddenTubes = step >= 3 && r.Chance(0.5) ? 1 + r.Range(2) : 0;
                    s.Locked = step >= 5 && r.Chance(0.3) ? 1 : 0;
                    s.Frozen = step >= 6 && r.Chance(0.3) ? 1 : 0;
                    s.Hard = step == 9;
                    break;
                }
                default:
                {
                    var r = new HueRandom(s.Seed ^ 0x3C3CUL);
                    s.Colors = 8 + r.Range(2);
                    s.HiddenTubes = 2;
                    switch (r.Range(4))
                    {
                        case 0: s.Locked = 1; break;
                        case 1: s.Frozen = 1; break;
                        case 2: s.Restricted = 1; break;
                        default: s.Valves = 1; break;
                    }
                    break;
                }
            }
            return s;
        }

        public static LevelDef Generate(LevelSpec spec)
        {
            var rng = new HueRandom(spec.Seed);
            LevelDef best = null;
            float bestScore = float.MaxValue;
            int wanted = spec.Hard ? 4 : spec.Mode == GameMode.Relax && spec.Number <= 10 ? 2 : 3;
            int found = 0;
            for (int attempt = 0; attempt < 40 && found < wanted; attempt++)
            {
                var level = TryBuild(spec, rng);
                if (level == null) continue;
                found++;
                // Hard levels keep the hardest candidate, others the one closest to a moderate effort.
                float target = spec.Hard ? 2f : 0.45f;
                float score = Math.Abs(level.Difficulty - target);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = level;
                }
            }
            if (best == null)
            {
                // Fallback: drop the mechanics, keep the colours (always solvable with two empty tubes in practice).
                var plain = new LevelSpec { Mode = spec.Mode, Number = spec.Number, Colors = spec.Colors, Capacity = spec.Capacity, Empties = Math.Max(2, spec.Empties), Seed = spec.Seed + 1, MoveSlack = spec.MoveSlack };
                for (int attempt = 0; attempt < 200 && best == null; attempt++) best = TryBuild(plain, rng);
                if (best == null) throw new InvalidOperationException("could not generate level " + Id(spec.Mode, spec.Number));
            }
            best.Number = spec.Number;
            best.Mode = spec.Mode;
            best.Id = Id(spec.Mode, spec.Number);
            best.Seed = spec.Seed;
            return best;
        }

        private static LevelDef TryBuild(LevelSpec spec, HueRandom rng)
        {
            int cap = spec.Capacity, colors = spec.Colors;
            var pool = new List<int>(colors * cap);
            for (int c = 0; c < colors; c++)
                for (int i = 0; i < cap; i++) pool.Add(c);
            rng.Shuffle(pool);

            var tubes = new List<TubeDef>();
            for (int t = 0; t < colors; t++)
            {
                var layers = pool.GetRange(t * cap, cap).ToArray();
                tubes.Add(new TubeDef { Layers = layers, Hidden = new bool[cap] });
            }
            // Reject deals that start half-solved: a complete tube or long same-colour runs.
            int runs = 0;
            foreach (var t in tubes)
            {
                int run = 1, longest = 1;
                for (int i = 1; i < t.Layers.Length; i++)
                {
                    run = t.Layers[i] == t.Layers[i - 1] ? run + 1 : 1;
                    longest = Math.Max(longest, run);
                }
                if (longest >= cap) return null;
                if (longest >= 3) runs++;
            }
            if (runs > Math.Max(1, colors / 4)) return null;

            for (int e = 0; e < spec.Empties; e++) tubes.Add(new TubeDef { Hidden = new bool[0] });

            // Mechanics.
            var filled = new List<int>();
            for (int t = 0; t < colors; t++) filled.Add(t);
            rng.Shuffle(filled);
            int next = 0;
            for (int i = 0; i < spec.HiddenTubes && i < colors; i++)
            {
                var t = tubes[filled[(next + i) % filled.Count]];
                for (int k = 0; k < t.Layers.Length - 1; k++) t.Hidden[k] = true;
            }
            if (spec.Locked > 0)
            {
                var t = tubes[filled[next++ % filled.Count]];
                var absent = new List<int>();
                for (int c = 0; c < colors; c++) if (Array.IndexOf(t.Layers, c) < 0) absent.Add(c);
                if (absent.Count == 0) return null;
                t.Kind = TubeKind.Locked;
                t.Param = absent[rng.Range(absent.Count)];
            }
            if (spec.Frozen > 0)
            {
                var t = tubes[filled[next++ % filled.Count]];
                if (t.Kind != TubeKind.Normal) return null;
                t.Kind = TubeKind.Frozen;
                t.Param = 1 + rng.Range(Math.Min(2, Math.Max(1, colors / 4)));
            }
            if (spec.Restricted > 0)
            {
                var empty = tubes[colors];
                empty.Kind = TubeKind.Restricted;
                empty.Param = rng.Range(colors);
            }
            if (spec.Valves > 0)
            {
                // An out-only source among the filled tubes and an in-only collector among the empties.
                var src = tubes[filled[next++ % filled.Count]];
                if (src.Kind != TubeKind.Normal) return null;
                src.Kind = TubeKind.OutOnly;
                var sink = tubes[tubes.Count - 1];
                if (sink.Kind == TubeKind.Normal && spec.Empties >= 2) sink.Kind = TubeKind.InOnly;
            }

            // Shuffle container order so empties and specials are not always at the end.
            var order = new List<TubeDef>(tubes);
            if (spec.Mode != GameMode.Relax || spec.Number > 3) rng.Shuffle(order);

            var level = new LevelDef { Colors = colors, Capacity = cap, Tubes = order.ToArray() };
            var game = new HueGame(level);
            var result = HueSolver.SolveShort(game.Board, game.State, spec.MoveSlack > 0 ? 4 : 2, rng.Next(), 120_000);
            if (!result.Solved) return null;
            level.Solution = result.Moves;
            if (spec.MoveSlack > 0) level.MoveLimit = result.Moves.Count + spec.MoveSlack;
            // Effort: search nodes (dead ends) and solution length relative to the amount of liquid.
            float effort = (float)Math.Log10(Math.Max(10, result.Nodes)) - 1f;
            float length = result.Moves.Count / (float)(colors * cap) * 2f;
            level.Difficulty = Math.Max(0f, effort * 0.6f + length * 0.4f);
            return level;
        }
    }
}
