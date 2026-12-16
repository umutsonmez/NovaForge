using System.Collections.Generic;

namespace NovaForge.Tiltwell
{
    public enum PuzzleStatus { Playing, Solved, OutOfMoves, Stuck }

    /// <summary>
    /// One attempt at a level: current state, move count, history, hints. Engine-free; the Unity view only
    /// forwards input and animates the returned <see cref="TiltResult"/>.
    /// There is no free undo or restart: a lost attempt (out of moves, or no way to finish) either ends, or
    /// (rewarded ad) rewinds to the last state from which the level can still be finished within the move limit.
    /// </summary>
    public sealed class PuzzleSession
    {
        /// <summary>_history[i] = state after i moves (index 0 is the start); the current state is not in it.</summary>
        private readonly List<PuzzleState> _history = new List<PuzzleState>();
        private bool _deadEnd;

        public LevelData Level { get; }
        public Board Board { get; }
        public PuzzleState Start { get; }
        public PuzzleState State { get; private set; }
        public int Moves => _history.Count;
        public int MoveLimit => Level.MoveLimit;
        public int MovesLeft => MoveLimit - Moves;

        public PuzzleStatus Status
        {
            get
            {
                if (State.IsSolved) return PuzzleStatus.Solved;
                if (Moves >= MoveLimit) return PuzzleStatus.OutOfMoves;
                if (_deadEnd || !Rules.CanStillSolve(Board, State)) return PuzzleStatus.Stuck;
                return PuzzleStatus.Playing;
            }
        }

        public bool IsLost => Status == PuzzleStatus.OutOfMoves || Status == PuzzleStatus.Stuck;

        public PuzzleSession(LevelData level)
        {
            Level = level;
            (Board, Start) = Board.Parse(level.Rows);
            State = Start;
        }

        /// <returns>The result to animate, or null when the input was ignored (not playing, or nothing moved).</returns>
        public TiltResult Tilt(Tilt tilt)
        {
            if (Status != PuzzleStatus.Playing) return null;
            var result = Rules.Apply(Board, State, tilt);
            if (!result.Changed) return null;
            _history.Add(State);
            State = result.State;
            return result;
        }

        /// <summary>
        /// The next move of a shortest solution that fits in the moves left; null when there is none.
        /// When the search proves there is none (not just a search limit), the attempt becomes <see cref="PuzzleStatus.Stuck"/>.
        /// </summary>
        public Tilt? Hint()
        {
            if (Status != PuzzleStatus.Playing) return null;
            var sol = Solver.Solve(Board, State, MovesLeft, 200_000);
            if (sol.Solved && sol.Moves.Count > 0) return sol.Moves[0];
            if (!sol.HitLimit) _deadEnd = true;
            return null;
        }

        /// <summary>
        /// Move count of the latest earlier state from which the level can still be finished within the move limit
        /// (0 = the start). Pure, so it can run off the main thread; pass the result to <see cref="RewindTo"/>.
        /// </summary>
        public int FindRewindPoint(int maxStatesPerCheck = 150_000)
        {
            for (int moves = _history.Count - 1; moves > 0; moves--)
            {
                var s = _history[moves];
                if (!Rules.CanStillSolve(Board, s)) continue;
                if (Solver.Solve(Board, s, MoveLimit - moves, maxStatesPerCheck).Solved) return moves;
            }
            return 0;
        }

        /// <summary>Goes back to the state after <paramref name="moves"/> moves; later moves are forgotten.</summary>
        public void RewindTo(int moves)
        {
            if (moves < 0 || moves >= _history.Count) return;
            State = _history[moves];
            _history.RemoveRange(moves, _history.Count - moves);
            _deadEnd = false;
        }

        public int Stars => Level.StarsFor(Moves);
    }
}
