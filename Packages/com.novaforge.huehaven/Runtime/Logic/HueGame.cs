using System;
using System.Collections.Generic;

namespace NovaForge.HueHaven
{
    public enum HueStatus { Playing, Won, OutOfMoves }

    /// <summary>What a pour did (for animation, sound and messages).</summary>
    public readonly struct PourResult
    {
        public readonly int From, To, Amount, Color;
        public readonly bool Completed;
        /// <summary>Tubes that became usable because of this pour (locked / frozen).</summary>
        public readonly IReadOnlyList<int> Woken;
        /// <summary>A hidden layer in the source became visible.</summary>
        public readonly bool Revealed;

        public PourResult(int from, int to, int amount, int color, bool completed, IReadOnlyList<int> woken, bool revealed)
        {
            From = from; To = to; Amount = amount; Color = color; Completed = completed; Woken = woken; Revealed = revealed;
        }
    }

    /// <summary>
    /// One play of a level: pours, undo, extra tube, move limit, hidden colours. All rules come from
    /// <see cref="HueRules"/>; this class adds history and the player-facing state.
    /// </summary>
    public sealed class HueGame
    {
        public const int MaxExtraTubes = 2;

        private sealed class Snapshot
        {
            public HueState State;
            public bool[] Hidden;
            public int Moves;
        }

        private readonly List<Snapshot> _history = new List<Snapshot>();
        private bool[] _hidden;

        public LevelDef Level { get; }
        public HueBoard Board { get; private set; }
        public HueState State { get; private set; }
        public HueStatus Status { get; private set; }
        public int Moves { get; private set; }
        public int MoveLimit { get; private set; }
        public int ExtraTubes { get; private set; }
        /// <summary>Help used in this play (extra tubes, hints, extra moves): lowers the stars.</summary>
        public int Assists { get; private set; }
        public int Undos { get; private set; }

        public HueGame(LevelDef level)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            int n = level.Tubes.Length;
            var kinds = new TubeKind[n];
            var ps = new int[n];
            State = new HueState(n, level.Capacity);
            _hidden = new bool[n * level.Capacity];
            for (int t = 0; t < n; t++)
            {
                var def = level.Tubes[t];
                kinds[t] = def.Kind;
                ps[t] = def.Param;
                if (def.Layers.Length > level.Capacity) throw new ArgumentException($"tube {t} over capacity");
                for (int i = 0; i < def.Layers.Length; i++)
                {
                    State.Push(t, def.Layers[i]);
                    _hidden[t * level.Capacity + i] = i < def.Hidden.Length && def.Hidden[i] && i < def.Layers.Length - 1;
                }
            }
            Board = new HueBoard(level.Capacity, kinds, ps);
            MoveLimit = level.MoveLimit;
            UpdateStatus();
        }

        public int TubeCount => State.Tubes;
        public int Capacity => State.Capacity;
        public int Count(int tube) => State.Counts[tube];
        public int ColorAt(int tube, int layer) => State.At(tube, layer);
        public bool IsHidden(int tube, int layer) => layer < State.Counts[tube] && _hidden[tube * Capacity + layer];
        public TubeKind Kind(int tube) => Board.Kinds[tube];
        public int Param(int tube) => Board.Params[tube];
        public bool IsActive(int tube) => HueRules.IsActive(Board, State, tube);
        public bool IsComplete(int tube) => HueRules.IsComplete(State, tube);
        public int Top(int tube) => HueRules.Top(State, tube);
        public int CompletedCount => HueRules.CompletedCount(State);
        public int MovesLeft => MoveLimit <= 0 ? int.MaxValue : Math.Max(0, MoveLimit - Moves);
        public bool CanUndo => _history.Count > 0 && Status != HueStatus.Won;
        public bool CanAddTube => ExtraTubes < MaxExtraTubes && Status == HueStatus.Playing;
        public bool HasMove => HueRules.HasMove(Board, State);
        public bool IsExtraTube(int tube) => tube >= Level.Tubes.Length;

        /// <summary>Completions still needed before frozen tube <paramref name="tube"/> thaws.</summary>
        public int FrozenLeft(int tube) => Kind(tube) == TubeKind.Frozen ? Math.Max(0, Param(tube) - CompletedCount) : 0;

        public bool CanPour(int from, int to) => Status == HueStatus.Playing && HueRules.CanPour(Board, State, from, to);

        public bool Pour(int from, int to, out PourResult result)
        {
            result = default;
            if (!CanPour(from, to)) return false;
            var inactive = new List<int>();
            for (int t = 0; t < TubeCount; t++) if (!IsActive(t)) inactive.Add(t);

            _history.Add(new Snapshot { State = State.Clone(), Hidden = (bool[])_hidden.Clone(), Moves = Moves });
            int color = Top(from);
            int n = HueRules.Pour(Board, State, from, to);
            Moves++;

            // Newly exposed source layer becomes visible.
            bool revealed = false;
            int top = State.Counts[from] - 1;
            if (top >= 0 && _hidden[from * Capacity + top])
            {
                _hidden[from * Capacity + top] = false;
                revealed = true;
            }
            for (int i = State.Counts[from]; i < Capacity; i++) _hidden[from * Capacity + i] = false;
            for (int i = 0; i < Capacity; i++) if (i >= State.Counts[to] - n) _hidden[to * Capacity + i] = false;

            var woken = new List<int>();
            foreach (int t in inactive) if (IsActive(t)) woken.Add(t);
            result = new PourResult(from, to, n, color, IsComplete(to), woken, revealed);
            UpdateStatus();
            return true;
        }

        public bool Undo()
        {
            if (!CanUndo) return false;
            var s = _history[_history.Count - 1];
            _history.RemoveAt(_history.Count - 1);
            State = s.State;
            _hidden = s.Hidden;
            Moves = s.Moves;
            Undos++;
            Status = HueStatus.Playing;
            UpdateStatus();
            return true;
        }

        /// <summary>Adds an empty plain container (booster / continue). History keeps working with it.</summary>
        public bool AddTube()
        {
            if (!CanAddTube) return false;
            Board = Board.WithExtraTube();
            State = State.WithExtraTube();
            _hidden = Grow(_hidden, Capacity);
            foreach (var s in _history)
            {
                s.State = s.State.WithExtraTube();
                s.Hidden = Grow(s.Hidden, Capacity);
            }
            ExtraTubes++;
            Assists++;
            return true;
        }

        /// <summary>Continue after running out of moves (challenge mode).</summary>
        public void AddMoves(int moves)
        {
            if (MoveLimit <= 0 || moves <= 0) return;
            MoveLimit += moves;
            Assists++;
            if (Status == HueStatus.OutOfMoves) Status = HueStatus.Playing;
            UpdateStatus();
        }

        public void CountAssist() => Assists++;

        /// <summary>Next useful move from here (null = dead end: add a tube or start over).</summary>
        public (int from, int to)? Hint() => Status == HueStatus.Playing ? HueSolver.Hint(Board, State) : null;

        /// <summary>
        /// Thread-safe solvability probe: copies the position on the calling thread and returns a function that can
        /// run on a worker thread while play continues. The function returns false only when the solver searched
        /// <paramref name="nodeLimit"/> positions without reaching a win.
        /// </summary>
        public Func<bool> SolvableProbe(int nodeLimit)
        {
            var board = Board;
            var state = State.Clone();
            return () => HueRules.IsWon(state) || HueSolver.Hint(board, state, nodeLimit).HasValue;
        }

        /// <summary>1-3 stars: fewer moves and no help is better.</summary>
        public int Stars()
        {
            int par = Math.Max(1, Level.Solution.Count);
            int stars = Moves <= par + 2 ? 3 : Moves <= par + par / 2 + 4 ? 2 : 1;
            return Math.Max(1, stars - Math.Min(2, Assists));
        }

        private void UpdateStatus()
        {
            if (HueRules.IsWon(State)) Status = HueStatus.Won;
            else if (MoveLimit > 0 && Moves >= MoveLimit) Status = HueStatus.OutOfMoves;
            else Status = HueStatus.Playing;
        }

        private static bool[] Grow(bool[] a, int by)
        {
            var g = new bool[a.Length + by];
            Array.Copy(a, g, a.Length);
            return g;
        }
    }
}
