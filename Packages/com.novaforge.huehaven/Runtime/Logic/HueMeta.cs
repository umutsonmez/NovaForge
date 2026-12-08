using System;
using System.Collections.Generic;

namespace NovaForge.HueHaven
{
    /// <summary>Resource and stat ids shared by the game and its tests.</summary>
    public static class HueIds
    {
        public const string Coin = "coin";
        public const string Pigment = "pigment";
        public const string Hint = "hint";
        public const string Tube = "tube";

        // Statistics (Core PlayerStatistics keys).
        public const string StatSolved = "hue.solved";
        public const string StatStars = "hue.stars";
        public const string StatTubes = "hue.tubes_completed";
        public const string StatDaily = "hue.daily_solved";
        public const string StatDailyStreak = "hue.daily_streak_best";
        public const string StatChallenge = "hue.challenge_solved";
        public const string StatMaster = "hue.master_solved";
        public const string StatStages = "hue.stages_restored";
        public const string StatWorlds = "hue.worlds_restored";
        public const string StatPerfect = "hue.perfect";
        public const string StatCosmetics = "hue.cosmetics_owned";
        public const string StatEvent = "hue.event_solved";
        public const string StatMoves = "hue.moves";
        public const string StatSeconds = "hue.seconds";
    }

    // ------------------------------------------------------------------ save

    /// <summary>Best result on one level.</summary>
    public sealed class LevelRecord
    {
        public int Stars;
        public int BestMoves;
        public int BestSeconds;
    }

    /// <summary>
    /// Everything Hue Haven stores beyond Core's own slots (economy, settings, statistics, missions). Versioned through
    /// Core's SaveManager; <see cref="Normalize"/> repairs anything missing in older or damaged saves.
    /// </summary>
    public sealed class HueProfile
    {
        public const int Version = 1;

        public Dictionary<string, LevelRecord> Levels = new Dictionary<string, LevelRecord>();
        /// <summary>Highest solved number per mode (journey / challenge / master).</summary>
        public int RelaxReached, ChallengeReached, MasterReached;
        public Dictionary<string, int> WorldStages = new Dictionary<string, int>();
        public HashSet<string> Owned = new HashSet<string>();
        public Dictionary<string, string> Equipped = new Dictionary<string, string>();
        public bool Dark;
        public bool ColorBlind;
        public bool ReduceMotion;
        public HashSet<string> SeenTutorials = new HashSet<string>();
        public int DailyLastDay;
        public int DailyStreak;
        public int DailyBestStreak;
        public List<int> DailyDone = new List<int>();
        public Dictionary<string, int> EventProgress = new Dictionary<string, int>();
        public int FastestSeconds;
        public int SessionsPlayed;

        public void Normalize()
        {
            Levels ??= new Dictionary<string, LevelRecord>();
            WorldStages ??= new Dictionary<string, int>();
            Owned ??= new HashSet<string>();
            Equipped ??= new Dictionary<string, string>();
            SeenTutorials ??= new HashSet<string>();
            DailyDone ??= new List<int>();
            EventProgress ??= new Dictionary<string, int>();
            foreach (var c in HueCosmetics.All)
                if (c.Starter) Owned.Add(c.Id);
            foreach (CosmeticSlot slot in Enum.GetValues(typeof(CosmeticSlot)))
                if (!Equipped.TryGetValue(slot.ToString(), out var id) || HueCosmetics.Find(id)?.Slot != slot || !Owned.Contains(id))
                    Equipped[slot.ToString()] = HueCosmetics.Starter(slot).Id;
            if (DailyDone.Count > 120) DailyDone.RemoveRange(0, DailyDone.Count - 120);
        }

        public int Reached(GameMode mode) => mode switch
        {
            GameMode.Relax => RelaxReached,
            GameMode.Challenge => ChallengeReached,
            GameMode.Master => MasterReached,
            _ => 0,
        };

        public bool IsUnlocked(GameMode mode, int number) => mode switch
        {
            GameMode.Relax or GameMode.Challenge or GameMode.Master => number >= 1 && number <= Reached(mode) + 1,
            _ => true,
        };

        public int Stars(string levelId) => Levels.TryGetValue(levelId, out var r) ? r.Stars : 0;

        /// <summary>Stores a win. Returns true the first time this level is solved.</summary>
        public bool RecordWin(LevelDef level, int stars, int moves, int seconds)
        {
            bool first = !Levels.TryGetValue(level.Id, out var r);
            if (first) Levels[level.Id] = r = new LevelRecord { BestMoves = int.MaxValue, BestSeconds = int.MaxValue };
            r.Stars = Math.Max(r.Stars, stars);
            r.BestMoves = Math.Min(r.BestMoves, moves);
            r.BestSeconds = Math.Min(r.BestSeconds, Math.Max(1, seconds));
            switch (level.Mode)
            {
                case GameMode.Relax: RelaxReached = Math.Max(RelaxReached, level.Number); break;
                case GameMode.Challenge: ChallengeReached = Math.Max(ChallengeReached, level.Number); break;
                case GameMode.Master: MasterReached = Math.Max(MasterReached, level.Number); break;
            }
            if (seconds > 0 && (FastestSeconds == 0 || seconds < FastestSeconds)) FastestSeconds = seconds;
            return first;
        }

        public string EquippedId(CosmeticSlot slot) => Equipped.TryGetValue(slot.ToString(), out var id) ? id : HueCosmetics.Starter(slot).Id;
        public Cosmetic EquippedItem(CosmeticSlot slot) => HueCosmetics.Find(EquippedId(slot)) ?? HueCosmetics.Starter(slot);

        public bool Equip(string id)
        {
            var c = HueCosmetics.Find(id);
            if (c == null || !Owned.Contains(id)) return false;
            Equipped[c.Slot.ToString()] = id;
            return true;
        }

        // ---- daily puzzle

        public bool IsDailyDone(int day) => DailyDone.Contains(day);

        /// <summary>Marks a day solved. Streak continues from yesterday. Returns false when already solved.</summary>
        public bool CompleteDaily(int day)
        {
            if (IsDailyDone(day)) return false;
            DailyDone.Add(day);
            DailyStreak = DailyLastDay == PreviousDay(day) ? DailyStreak + 1 : 1;
            DailyLastDay = day;
            DailyBestStreak = Math.Max(DailyBestStreak, DailyStreak);
            return true;
        }

        /// <summary>Streak shown today: broken if yesterday's puzzle was missed.</summary>
        public int CurrentStreak(int today) => DailyLastDay == today || DailyLastDay == PreviousDay(today) ? DailyStreak : 0;

        public static int PreviousDay(int yyyymmdd)
        {
            var d = FromDay(yyyymmdd).AddDays(-1);
            return HueLevels.DailyNumber(d);
        }

        public static DateTime FromDay(int yyyymmdd) => new DateTime(yyyymmdd / 10000, yyyymmdd / 100 % 100, yyyymmdd % 100);
    }

    // ------------------------------------------------------------------ rewards

    public static class HueRewards
    {
        /// <summary>Coins paid for a win (first clears pay more, replays a little).</summary>
        public static int Coins(LevelDef level, int stars, bool first)
        {
            int baseCoins = level.Mode switch
            {
                GameMode.Master => 40,
                GameMode.Challenge => 25,
                GameMode.Daily => 50,
                GameMode.Event => 35,
                _ => 10,
            };
            int c = first ? baseCoins + stars * 5 : Math.Max(2, stars * 2);
            if (first && HueLevels.IsHard(level.Mode, level.Number)) c += 20;
            return c;
        }

        /// <summary>Pigment for world restoration: every win pays, first clears pay more.</summary>
        public static int Pigment(LevelDef level, int stars, bool first)
        {
            int p = first ? 5 + stars * 2 : 1 + stars / 2;
            if (level.Mode == GameMode.Master || level.Mode == GameMode.Daily) p += 6;
            else if (level.Mode == GameMode.Challenge || level.Mode == GameMode.Event) p += 3;
            if (first && HueLevels.IsHard(level.Mode, level.Number)) p += 5;
            return p;
        }

        /// <summary>Daily puzzle streak bonus (coins).</summary>
        public static int DailyStreakBonus(int streak) => Math.Min(7, Math.Max(1, streak)) * 15;
    }

    // ------------------------------------------------------------------ worlds

    public sealed class WorldDef
    {
        public string Id;
        public int Index;
        /// <summary>Stage ids in restoration order (localized as world.{id}.{stage}).</summary>
        public string[] Stages;
        public int StageCost(int stage) => 30 + Index * 20 + stage * (12 + Index * 4);
        public int TotalCost
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < Stages.Length; i++) sum += StageCost(i);
                return sum;
            }
        }
    }

    /// <summary>The six places the player brings back to colour with pigment earned from puzzles.</summary>
    public static class HueWorlds
    {
        public static readonly WorldDef[] All =
        {
            new WorldDef { Id = "garden", Index = 0, Stages = new[] { "path", "fountain", "beds", "trees", "arbor", "butterflies" } },
            new WorldDef { Id = "greenhouse", Index = 1, Stages = new[] { "frame", "ferns", "orchids", "vines", "lanterns", "glass" } },
            new WorldDef { Id = "coast", Index = 2, Stages = new[] { "sea", "houses", "boats", "lighthouse", "awnings", "gulls" } },
            new WorldDef { Id = "atelier", Index = 3, Stages = new[] { "walls", "easel", "canvas", "shelves", "window", "rug" } },
            new WorldDef { Id = "crystal", Index = 4, Stages = new[] { "valley", "river", "crystals", "peaks", "aurora", "stars" } },
            new WorldDef { Id = "paradise", Index = 5, Stages = new[] { "lagoon", "palms", "blooms", "falls", "birds", "rainbow" } },
        };

        public static WorldDef Find(string id) => Array.Find(All, w => w.Id == id);

        public static int Restored(HueProfile p, WorldDef w) => p.WorldStages.TryGetValue(w.Id, out var s) ? Math.Min(s, w.Stages.Length) : 0;
        public static bool IsComplete(HueProfile p, WorldDef w) => Restored(p, w) >= w.Stages.Length;

        /// <summary>The first world is open; each next one opens when the previous is fully restored.</summary>
        public static bool IsUnlocked(HueProfile p, WorldDef w) => w.Index == 0 || IsComplete(p, All[w.Index - 1]);

        /// <summary>World the player is working on (first unlocked and not complete), or the last one.</summary>
        public static WorldDef Current(HueProfile p)
        {
            foreach (var w in All) if (IsUnlocked(p, w) && !IsComplete(p, w)) return w;
            return All[All.Length - 1];
        }

        public static int NextCost(HueProfile p, WorldDef w) => IsComplete(p, w) ? 0 : w.StageCost(Restored(p, w));

        /// <summary>Advances one stage. The caller pays <see cref="NextCost"/> first.</summary>
        public static bool Restore(HueProfile p, WorldDef w)
        {
            if (!IsUnlocked(p, w) || IsComplete(p, w)) return false;
            p.WorldStages[w.Id] = Restored(p, w) + 1;
            return true;
        }

        public static int TotalRestored(HueProfile p)
        {
            int n = 0;
            foreach (var w in All) n += Restored(p, w);
            return n;
        }
    }

    // ------------------------------------------------------------------ cosmetics

    public enum CosmeticSlot { Bottle, Liquid, Palette, Theme, Particles, Decor }
    public enum Rarity { Common, Rare, Epic, Legendary }

    public sealed class Cosmetic
    {
        public string Id;
        public CosmeticSlot Slot;
        public Rarity Rarity;
        /// <summary>Coin price; 0 = not sold (starter, achievement or event reward).</summary>
        public int Price;
        public bool Starter;
        /// <summary>Achievement or event id that grants it, or null.</summary>
        public string UnlockedBy;
    }

    /// <summary>Purely visual items. Nothing here changes how a puzzle plays.</summary>
    public static class HueCosmetics
    {
        public static int PriceOf(Rarity r) => r switch { Rarity.Common => 250, Rarity.Rare => 600, Rarity.Epic => 1200, _ => 2500 };

        private static Cosmetic C(string id, CosmeticSlot slot, Rarity rarity, bool starter = false, string unlockedBy = null) =>
            new Cosmetic { Id = id, Slot = slot, Rarity = rarity, Starter = starter, UnlockedBy = unlockedBy, Price = starter || unlockedBy != null ? 0 : PriceOf(rarity) };

        public static readonly Cosmetic[] All =
        {
            C("bottle.classic", CosmeticSlot.Bottle, Rarity.Common, starter: true),
            C("bottle.slender", CosmeticSlot.Bottle, Rarity.Common),
            C("bottle.flask", CosmeticSlot.Bottle, Rarity.Rare),
            C("bottle.square", CosmeticSlot.Bottle, Rarity.Epic),
            C("bottle.royal", CosmeticSlot.Bottle, Rarity.Legendary, unlockedBy: "ach.worlds_all"),

            C("liquid.still", CosmeticSlot.Liquid, Rarity.Common, starter: true),
            C("liquid.gloss", CosmeticSlot.Liquid, Rarity.Rare),
            C("liquid.shimmer", CosmeticSlot.Liquid, Rarity.Epic),
            C("liquid.aurora", CosmeticSlot.Liquid, Rarity.Legendary, unlockedBy: "ach.master_25"),

            C("palette.classic", CosmeticSlot.Palette, Rarity.Common, starter: true),
            C("palette.nordic", CosmeticSlot.Palette, Rarity.Common),
            C("palette.pastel", CosmeticSlot.Palette, Rarity.Rare),
            C("palette.earth", CosmeticSlot.Palette, Rarity.Rare),
            C("palette.jewel", CosmeticSlot.Palette, Rarity.Epic),
            C("palette.winter", CosmeticSlot.Palette, Rarity.Legendary, unlockedBy: "event.winter"),

            C("theme.ivory", CosmeticSlot.Theme, Rarity.Common, starter: true),
            C("theme.sage", CosmeticSlot.Theme, Rarity.Common),
            C("theme.sand", CosmeticSlot.Theme, Rarity.Rare),
            C("theme.mist", CosmeticSlot.Theme, Rarity.Rare),
            C("theme.dusk", CosmeticSlot.Theme, Rarity.Epic),

            C("particles.sparkle", CosmeticSlot.Particles, Rarity.Common, starter: true),
            C("particles.petals", CosmeticSlot.Particles, Rarity.Rare),
            C("particles.bubbles", CosmeticSlot.Particles, Rarity.Rare),
            C("particles.stars", CosmeticSlot.Particles, Rarity.Epic, unlockedBy: "ach.streak_7"),

            C("decor.none", CosmeticSlot.Decor, Rarity.Common, starter: true),
            C("decor.leaves", CosmeticSlot.Decor, Rarity.Common),
            C("decor.waves", CosmeticSlot.Decor, Rarity.Rare),
            C("decor.blossom", CosmeticSlot.Decor, Rarity.Epic),
            C("decor.constellation", CosmeticSlot.Decor, Rarity.Legendary, unlockedBy: "ach.solved_500"),
        };

        public static Cosmetic Find(string id) => Array.Find(All, c => c.Id == id);
        public static Cosmetic Starter(CosmeticSlot slot) => Array.Find(All, c => c.Slot == slot && c.Starter);

        public static IEnumerable<Cosmetic> InSlot(CosmeticSlot slot)
        {
            foreach (var c in All) if (c.Slot == slot) yield return c;
        }

        /// <summary>Items granted by an achievement or event id.</summary>
        public static IEnumerable<Cosmetic> GrantedBy(string source)
        {
            foreach (var c in All) if (c.UnlockedBy == source) yield return c;
        }
    }

    // ------------------------------------------------------------------ seasonal events

    public sealed class SeasonalEvent
    {
        public string Id;
        /// <summary>Inclusive start / end as month*100+day (may wrap over new year).</summary>
        public int Start, End;
        public int Levels = 10;
        public string Reward;

        public bool IsActive(DateTime date)
        {
            int md = date.Month * 100 + date.Day;
            return Start <= End ? md >= Start && md <= End : md >= Start || md <= End;
        }

        /// <summary>Season key: the year the event started (so each winter has its own progress).</summary>
        public string Key(DateTime date) => Id + "." + (Start > End && date.Month * 100 + date.Day <= End ? date.Year - 1 : date.Year);
    }

    public static class HueEvents
    {
        public static readonly SeasonalEvent[] All =
        {
            new SeasonalEvent { Id = "winter", Start = 1201, End = 115, Reward = "palette.winter" },
            new SeasonalEvent { Id = "spring", Start = 320, End = 430, Reward = "theme.sage" },
            new SeasonalEvent { Id = "summer", Start = 701, End = 815, Reward = "decor.waves" },
            new SeasonalEvent { Id = "autumn", Start = 1001, End = 1110, Reward = "palette.earth" },
        };

        public static SeasonalEvent Active(DateTime date) => Array.Find(All, e => e.IsActive(date));

        /// <summary>Event level number: unique per season and step, so levels differ every year.</summary>
        public static int LevelNumber(SeasonalEvent e, DateTime date, int step)
        {
            int season = Array.IndexOf(All, e);
            int year = int.Parse(e.Key(date).Substring(e.Id.Length + 1));
            return (year % 1000) * 1000 + season * 100 + step;
        }
    }
}
