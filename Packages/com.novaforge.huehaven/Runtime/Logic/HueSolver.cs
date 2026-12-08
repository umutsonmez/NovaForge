using System;
using System.Collections.Generic;

namespace NovaForge.HueHaven
{
    /// <summary>
    /// Depth-first solver with a visited set over canonical states and good move ordering (finish tubes first, avoid
    /// pointless pours). It finds a solution quickly; <see cref="SolveShort"/> repeats it with shuffled tie-breaks and
    /// keeps the shortest, which gives a fair move limit for challenge levels.
    /// </summary>
    public static class HueSolver
    {
        public const int DefaultNodeLimit = 250_000;

        public sealed class Result
        {
            public List<(int from, int to)> Moves;
            public int Nodes;
            public bool Solved => Moves != null;
        }

        public static Result Solve(HueBoard b, HueState start, int nodeLimit = DefaultNodeLimit, HueRandom rng = null)
        {
            var visited = new HashSet<string>();
            var path = new List<(int, int)>();
            int nodes = 0;
            var s = start.Clone();
            bool ok = Dfs(b, s, visited, path, ref nodes, nodeLimit, rng);
            return new Result { Moves = ok ? path : null, Nodes = nodes };
        }

        /// <summary>Several orderings, shortest solution wins.</summary>
        public static Result SolveShort(HueBoard b, HueState start, int tries, ulong seed, int nodeLimit = DefaultNodeLimit)
        {
            Result best = Solve(b, start, nodeLimit);
            if (!best.Solved) return best;
            var rng = new HueRandom(seed);
            for (int i = 1; i < tries; i++)
            {
                var r = Solve(b, start, nodeLimit / 2, rng);
                best.Nodes += r.Nodes;
                if (r.Solved && r.Moves.Count < best.Moves.Count) best.Moves = r.Moves;
            }
            return best;
        }

        /// <summary>Next move towards a solution from the current position, or null when none was found.</summary>
        public static (int from, int to)? Hint(HueBoard b, HueState s, int nodeLimit = 60_000)
        {
            var r = Solve(b, s, nodeLimit);
            return r.Solved && r.Moves.Count > 0 ? r.Moves[0] : ((int, int)?)null;
        }

        private static bool Dfs(HueBoard b, HueState s, HashSet<string> visited, List<(int, int)> path, ref int nodes, int limit, HueRandom rng)
        {
            if (HueRules.IsWon(s)) return true;
            if (++nodes > limit) return false;
            if (!visited.Add(HueRules.Key(b, s))) return false;

            var moves = Candidates(b, s, rng);
            foreach (var (from, to, _) in moves)
            {
                int n = HueRules.Pour(b, s, from, to);
                path.Add((from, to));
                if (Dfs(b, s, visited, path, ref nodes, limit, rng)) return true;
                path.RemoveAt(path.Count - 1);
                for (int i = 0; i < n; i++) s.Push(from, s.Pop(to));
                if (nodes > limit) return false;
            }
            return false;
        }

        /// <summary>Legal, useful moves, best first.</summary>
        public static List<(int from, int to, int score)> Candidates(HueBoard b, HueState s, HueRandom rng = null)
        {
            var list = new List<(int, int, int)>();
            bool emptyTried = false;
            int cap = s.Capacity;
            for (int from = 0; from < s.Tubes; from++)
            {
                int run = HueRules.TopRun(s, from);
                if (run == 0) continue;
                bool uniform = run == s.Counts[from];
                for (int to = 0; to < s.Tubes; to++)
                {
                    int amount = HueRules.Amount(b, s, from, to);
                    if (amount == 0) continue;
                    bool targetEmpty = s.Counts[to] == 0;
                    // Moving a whole single-colour stack into an empty plain tube changes nothing.
                    if (targetEmpty && uniform && b.Kinds[to] == TubeKind.Normal && b.Kinds[from] == TubeKind.Normal) continue;
                    int score = 0;
                    if (!targetEmpty) score += 40;
                    if (s.Counts[to] + amount == cap && HueRules.TopRun(s, to) + amount == cap) score += 100; // completes
                    if (amount == run) score += 20;          // takes the whole run
                    if (uniform && !targetEmpty) score += 15; // empties a source into its match
                    if (amount < run) score -= 25;            // splits a run
                    if (targetEmpty)
                    {
                        // Only one representative empty plain tube: they are interchangeable.
                        if (b.Kinds[to] == TubeKind.Normal)
                        {
                            if (emptyTried) continue;
                            emptyTried = true;
                        }
                        score -= 10;
                    }
                    if (rng != null) score += (int)(rng.Next() % 30);
                    list.Add((from, to, score));
                }
                emptyTried = false;
            }
            list.Sort((x, y) => y.Item3.CompareTo(x.Item3));
            return list;
        }
    }

    /// <summary>Small deterministic xorshift generator (same sequence on every platform).</summary>
    public sealed class HueRandom
    {
        private ulong _s;

        public HueRandom(ulong seed) { _s = seed * 0x9E3779B97F4A7C15UL + 0x632BE59BD9B4E019UL; if (_s == 0) _s = 1; }

        public ulong Next()
        {
            _s ^= _s << 13;
            _s ^= _s >> 7;
            _s ^= _s << 17;
            return _s;
        }

        public int Range(int max) => max <= 1 ? 0 : (int)(Next() % (ulong)max);
        public int Range(int min, int maxExclusive) => min + Range(maxExclusive - min);
        public double Unit() => (Next() >> 11) * (1.0 / (1UL << 53));
        public bool Chance(double p) => Unit() < p;

        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Range(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
