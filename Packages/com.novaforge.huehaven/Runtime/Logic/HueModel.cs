using System;
using System.Collections.Generic;

namespace NovaForge.HueHaven
{
    /// <summary>Container behaviour. Everything except <see cref="Normal"/> is a special mechanic introduced gradually.</summary>
    public enum TubeKind
    {
        Normal,
        /// <summary>Unusable until a tube of colour <see cref="TubeDef.Param"/> is completed.</summary>
        Locked,
        /// <summary>Unusable until <see cref="TubeDef.Param"/> tubes are completed.</summary>
        Frozen,
        /// <summary>Only accepts liquid of colour <see cref="TubeDef.Param"/>.</summary>
        Restricted,
        /// <summary>Valve: liquid can only be poured into it.</summary>
        InOnly,
        /// <summary>Valve: liquid can only be poured out of it.</summary>
        OutOnly,
    }

    public enum GameMode { Relax, Challenge, Master, Daily, Event }

    public sealed class TubeDef
    {
        public TubeKind Kind;
        /// <summary>Colours from the bottom up.</summary>
        public int[] Layers = Array.Empty<int>();
        /// <summary>Per layer: concealed until it becomes the top layer.</summary>
        public bool[] Hidden = Array.Empty<bool>();
        public int Param = -1;

        public TubeDef Clone() => new TubeDef { Kind = Kind, Layers = (int[])Layers.Clone(), Hidden = (bool[])Hidden.Clone(), Param = Param };
    }

    public sealed class LevelDef
    {
        public GameMode Mode;
        public int Number;
        public string Id = "";
        public ulong Seed;
        public int Colors;
        public int Capacity = 4;
        public TubeDef[] Tubes = Array.Empty<TubeDef>();
        /// <summary>0 = unlimited.</summary>
        public int MoveLimit;
        /// <summary>A verified solution (pairs of from / to tube indices).</summary>
        public List<(int from, int to)> Solution = new List<(int, int)>();
        /// <summary>Generator's difficulty estimate, 0 (trivial) .. 1 (very hard).</summary>
        public float Difficulty;

        public bool Uses(TubeKind kind)
        {
            foreach (var t in Tubes) if (t.Kind == kind) return true;
            return false;
        }

        public bool HasHidden
        {
            get
            {
                foreach (var t in Tubes) foreach (var h in t.Hidden) if (h) return true;
                return false;
            }
        }
    }
}
