using System;
using System.Text;

namespace NovaForge.HueHaven
{
    /// <summary>Fixed topology of a puzzle: container kinds, their parameters and the shared capacity.</summary>
    public sealed class HueBoard
    {
        public readonly int Capacity;
        public readonly TubeKind[] Kinds;
        public readonly int[] Params;

        public HueBoard(int capacity, TubeKind[] kinds, int[] parameters)
        {
            if (capacity < 2) throw new ArgumentOutOfRangeException(nameof(capacity));
            if (kinds.Length != parameters.Length) throw new ArgumentException("kinds/params length");
            Capacity = capacity;
            Kinds = kinds;
            Params = parameters;
        }

        public int Count => Kinds.Length;

        public HueBoard WithExtraTube()
        {
            var k = new TubeKind[Kinds.Length + 1];
            var p = new int[Params.Length + 1];
            Array.Copy(Kinds, k, Kinds.Length);
            Array.Copy(Params, p, Params.Length);
            k[Kinds.Length] = TubeKind.Normal;
            p[Params.Length] = -1;
            return new HueBoard(Capacity, k, p);
        }
    }

    /// <summary>Liquid in every container: <c>Cells[t * Capacity + i]</c> is layer i (bottom up) of tube t, -1 = empty.</summary>
    public sealed class HueState
    {
        public readonly int Capacity;
        public readonly int[] Cells;
        public readonly int[] Counts;

        public HueState(int tubes, int capacity)
        {
            Capacity = capacity;
            Cells = new int[tubes * capacity];
            Counts = new int[tubes];
            for (int i = 0; i < Cells.Length; i++) Cells[i] = -1;
        }

        private HueState(int capacity, int[] cells, int[] counts)
        {
            Capacity = capacity;
            Cells = cells;
            Counts = counts;
        }

        public int Tubes => Counts.Length;

        public HueState Clone() => new HueState(Capacity, (int[])Cells.Clone(), (int[])Counts.Clone());

        public HueState WithExtraTube()
        {
            var s = new HueState(Tubes + 1, Capacity);
            Array.Copy(Cells, s.Cells, Cells.Length);
            Array.Copy(Counts, s.Counts, Counts.Length);
            return s;
        }

        public int At(int tube, int layer) => layer < Counts[tube] ? Cells[tube * Capacity + layer] : -1;

        public void Push(int tube, int color)
        {
            Cells[tube * Capacity + Counts[tube]] = color;
            Counts[tube]++;
        }

        public int Pop(int tube)
        {
            Counts[tube]--;
            int i = tube * Capacity + Counts[tube];
            int c = Cells[i];
            Cells[i] = -1;
            return c;
        }
    }

    /// <summary>The single source of truth for the pouring rules (used by the game, the solver and the generator).</summary>
    public static class HueRules
    {
        public static int Top(HueState s, int t) => s.Counts[t] == 0 ? -1 : s.Cells[t * s.Capacity + s.Counts[t] - 1];

        /// <summary>How many layers of the top colour sit together at the top.</summary>
        public static int TopRun(HueState s, int t)
        {
            int n = s.Counts[t];
            if (n == 0) return 0;
            int c = s.Cells[t * s.Capacity + n - 1], run = 1;
            for (int i = n - 2; i >= 0 && s.Cells[t * s.Capacity + i] == c; i--) run++;
            return run;
        }

        /// <summary>Full of a single colour: sealed, it can no longer be poured from.</summary>
        public static bool IsComplete(HueState s, int t) => s.Counts[t] == s.Capacity && TopRun(s, t) == s.Capacity;

        public static int CompletedCount(HueState s)
        {
            int n = 0;
            for (int t = 0; t < s.Tubes; t++) if (IsComplete(s, t)) n++;
            return n;
        }

        public static bool IsColorDone(HueState s, int color)
        {
            for (int t = 0; t < s.Tubes; t++) if (IsComplete(s, t) && Top(s, t) == color) return true;
            return false;
        }

        /// <summary>Locked and frozen containers wake up once their condition holds (completions are permanent).</summary>
        public static bool IsActive(HueBoard b, HueState s, int t)
        {
            switch (b.Kinds[t])
            {
                case TubeKind.Locked: return IsColorDone(s, b.Params[t]);
                case TubeKind.Frozen: return CompletedCount(s) >= b.Params[t];
                default: return true;
            }
        }

        public static bool CanPour(HueBoard b, HueState s, int from, int to) => Amount(b, s, from, to) > 0;

        /// <summary>Layers a pour from <paramref name="from"/> to <paramref name="to"/> would move (0 = illegal).</summary>
        public static int Amount(HueBoard b, HueState s, int from, int to)
        {
            if (from == to || from < 0 || to < 0 || from >= s.Tubes || to >= s.Tubes) return 0;
            if (s.Counts[from] == 0 || s.Counts[to] >= s.Capacity) return 0;
            if (b.Kinds[from] == TubeKind.InOnly || b.Kinds[to] == TubeKind.OutOnly) return 0;
            if (!IsActive(b, s, from) || !IsActive(b, s, to) || IsComplete(s, from)) return 0;
            int color = Top(s, from);
            int target = Top(s, to);
            if (target != -1 && target != color) return 0;
            if (b.Kinds[to] == TubeKind.Restricted && b.Params[to] != color) return 0;
            return Math.Min(TopRun(s, from), s.Capacity - s.Counts[to]);
        }

        /// <summary>Applies a pour; returns the number of layers moved (0 when illegal, state untouched).</summary>
        public static int Pour(HueBoard b, HueState s, int from, int to)
        {
            int n = Amount(b, s, from, to);
            for (int i = 0; i < n; i++) s.Push(to, s.Pop(from));
            return n;
        }

        public static bool IsWon(HueState s)
        {
            for (int t = 0; t < s.Tubes; t++)
                if (s.Counts[t] != 0 && !IsComplete(s, t)) return false;
            return true;
        }

        public static bool HasMove(HueBoard b, HueState s)
        {
            for (int f = 0; f < s.Tubes; f++)
                for (int t = 0; t < s.Tubes; t++)
                    if (CanPour(b, s, f, t)) return true;
            return false;
        }

        /// <summary>
        /// Canonical key: plain containers are interchangeable, so their contents are sorted; special containers keep
        /// their position because their behaviour differs.
        /// </summary>
        public static string Key(HueBoard b, HueState s)
        {
            var plain = new System.Collections.Generic.List<string>();
            var sb = new StringBuilder();
            var special = new StringBuilder();
            for (int t = 0; t < s.Tubes; t++)
            {
                sb.Clear();
                for (int i = 0; i < s.Counts[t]; i++) sb.Append((char)('a' + s.Cells[t * s.Capacity + i]));
                if (b.Kinds[t] == TubeKind.Normal) plain.Add(sb.ToString());
                else special.Append(t).Append(':').Append(sb).Append('|');
            }
            plain.Sort(StringComparer.Ordinal);
            return special + "#" + string.Join("|", plain);
        }
    }
}
