using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NovaForge.Core;
using NovaForge.Core.Ads;
using NovaForge.Core.Economy;
using NovaForge.Core.Meta;
using NovaForge.Core.Progression;
using NovaForge.Core.Shop;
using NovaForge.Core.UI;
using NovaForge.UI;
using NovaForge.Unity;
using NovaForge.Unity.Audio;
using UnityEngine;
using UnityEngine.UI;
using CoreConfig = NovaForge.Core.Config.CoreConfig;
#if HUE_ADMOB
using NovaForge.Ads.AdMob;
#endif

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Theme, palette, dark mode, colour symbols or language changed: views rebuild.</summary>
    public readonly struct LookChanged { }

    /// <summary>What a win paid and changed, for the victory screen.</summary>
    public sealed class WinSummary
    {
        public LevelDef Level;
        public int Stars, Moves, Seconds, Coins, Pigment, Streak;
        public bool First, NewBest, DailyDone;
        public string RewardGrant;
    }

    /// <summary>Gameplay arguments.</summary>
    public sealed class PlayArgs
    {
        public GameMode Mode;
        public int Number;
        public PlayArgs(GameMode mode, int number) { Mode = mode; Number = number; }
    }

    public static class HueViews
    {
        public const string Splash = "splash", Main = ViewIds.MainMenu, Gameplay = ViewIds.Gameplay, Levels = "level_select",
            WorldMap = "world_map", World = "world", Modes = "modes", Daily = "daily", Collection = "collection",
            Rewards = "rewards", Achievements = "achievements", Settings = ViewIds.Settings, Language = "language",
            Pause = ViewIds.Pause, Victory = "victory", GameOver = "game_over", Stuck = "stuck", Shop = ViewIds.Shop, Stats = "statistics",
            Confirm = "hue_confirm", Tutorial = "tutorial";
    }

    public static class HueSounds
    {
        public const string Pour = "pour", Select = "select", Complete = "tube_done", Reject = "reject", Restore = "restore",
            Music = "music_main";
    }

    /// <summary>
    /// Hue Haven composition root. Core provides economy, saves, settings, statistics, missions, achievements, daily
    /// gifts, ads and localization; this class declares the game's content on top and owns the player profile.
    /// </summary>
    public sealed class HueApp : NovaForgeApp
    {
        public const string ExtraTubePlacement = "extra_tube";
        public const string HintPlacement = "hint";
        public const string DoublePlacement = "double_reward";
        public const string ExtraMovesPlacement = AdPlacements.ExtraMoves;
        public const int ExtraMoves = 5;
        public const int ChallengeUnlock = 12, MasterUnlock = 30;

        [SerializeField] private HueAssets assets;
        [SerializeField] private string privacyPolicyUrl = "";
        [SerializeField] private string supportEmail = "";
        [Tooltip("AdMobSettings asset. Empty = mock ads in development builds, no ads in release.")]
        [SerializeField] private ScriptableObject adMobSettings;
        [SerializeField] private Image background;
        [SerializeField] private Image popupDim;

        public static HueApp Instance { get; private set; }
        public static NovaForge.Core.Data.ISaveStorage StorageOverride;
        public static Func<DateTime> NowOverride;

        public HueProfile Profile { get; private set; } = new HueProfile();
        public bool IsReady { get; private set; }
        public string PrivacyUrl => privacyPolicyUrl;
        public string SupportEmail => supportEmail;

        private NovaForge.Core.Data.SaveSlot<HueProfile> _slot;
        private IDisposable _achSub, _settingsSub;
        private readonly Dictionary<string, Task<LevelDef>> _pending = new Dictionary<string, Task<LevelDef>>();
#if HUE_ADMOB
        private AdMobAdsProvider _admob;
#endif

        public DateTime Now => NowOverride != null ? NowOverride() : DateTime.Now;
        public int Today => HueLevels.DailyNumber(Now);

        protected override void Awake()
        {
            if (Instance == null) Instance = this;
            HueUI.A = assets;
            base.Awake();
        }

        protected override GameSetup CreateSetup()
        {
            var setup = new GameSetup
            {
                GameId = "huehaven",
                Storage = StorageOverride,
                DeviceLanguage = Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en",
                Economy = new EconomyDefinition()
                    .AddCurrency(HueIds.Coin, initial: 150, nameKey: HueStrings.Coins)
                    .AddCurrency(HueIds.Pigment, initial: 0, nameKey: HueStrings.PigmentName)
                    .AddItem(HueIds.Hint, initial: 3, max: 999, nameKey: HueStrings.Hints)
                    .AddItem(HueIds.Tube, initial: 2, max: 999, nameKey: HueStrings.Tubes),
                Levels = new ListLevelCatalog(Enumerable.Range(1, HueLevels.JourneyCount).Select(n => HueLevels.Id(GameMode.Relax, n))),
                LevelRewards = new StarBasedRewardPolicy(HueIds.Coin, perStar: 0, firstClearBonus: 0),
            };
            var local = new Dictionary<string, string>
            {
                // Daily gifts: coins, helpers and pigment over a week.
                [CoreConfig.DailyRewardsSchedule] = "[{\"coin\":40},{\"hint\":1},{\"coin\":80},{\"pigment\":25},{\"tube\":1},{\"coin\":150},{\"coin\":200,\"hint\":2,\"pigment\":40}]",
            };
            if (!string.IsNullOrEmpty(privacyPolicyUrl)) local[CoreConfig.PrivacyPolicyUrl] = privacyPolicyUrl;
            if (!string.IsNullOrEmpty(supportEmail)) local[CoreConfig.SupportEmail] = supportEmail;
            setup.LocalConfig = local;
            foreach (var table in HueStrings.AsJsonTables()) setup.LocalizationTables.Add(table);

            // Daily missions and weekly challenges (progress comes from statistics).
            setup.Missions.Add(new MissionDefinition("d.solve", HueIds.StatSolved, 3, RewardBundle.Of(HueIds.Coin, 60), MissionPeriod.Daily, HueStrings.MissionSolve));
            setup.Missions.Add(new MissionDefinition("d.stars", HueIds.StatStars, 8, RewardBundle.Of(HueIds.Pigment, 15), MissionPeriod.Daily, HueStrings.MissionStars));
            setup.Missions.Add(new MissionDefinition("d.tubes", HueIds.StatTubes, 30, RewardBundle.Of(HueIds.Hint, 1), MissionPeriod.Daily, HueStrings.MissionTubes));
            setup.Missions.Add(new MissionDefinition("d.daily", HueIds.StatDaily, 1, RewardBundle.Of(HueIds.Coin, 80), MissionPeriod.Daily, HueStrings.MissionDaily));
            setup.Missions.Add(new MissionDefinition("w.solve", HueIds.StatSolved, 30, RewardBundle.Of(HueIds.Coin, 300), MissionPeriod.Weekly, HueStrings.MissionSolve));
            setup.Missions.Add(new MissionDefinition("w.challenge", HueIds.StatChallenge, 5, RewardBundle.Of(HueIds.Pigment, 60), MissionPeriod.Weekly, HueStrings.MissionChallenge));
            setup.Missions.Add(new MissionDefinition("w.master", HueIds.StatMaster, 1, new RewardBundle().Add(HueIds.Coin, 200).Add(HueIds.Tube, 2), MissionPeriod.Weekly, HueStrings.MissionMaster));
            setup.Missions.Add(new MissionDefinition("w.stages", HueIds.StatStages, 3, RewardBundle.Of(HueIds.Coin, 250), MissionPeriod.Weekly, HueStrings.MissionStages));

            foreach (var a in Achievements) setup.Achievements.Add(a);

            foreach (var t in new[] { Tutorials.Basic, Tutorials.Tools, Tutorials.Hidden, Tutorials.Locked, Tutorials.Frozen, Tutorials.Restricted, Tutorials.Valves, Tutorials.Challenge, Tutorials.Master })
                setup.Tutorials.Add(new TutorialDefinition(t, new[] { Tutorials.Seen }));

            setup.ShopItems.Add(ShopItem.ForSoftCurrency("hints_3", ShopCategories.Hints, new[] { new ResourceAmount(HueIds.Coin, 150) }, RewardBundle.Of(HueIds.Hint, 3), sortOrder: 0));
            setup.ShopItems.Add(ShopItem.ForSoftCurrency("hints_10", ShopCategories.Hints, new[] { new ResourceAmount(HueIds.Coin, 420) }, RewardBundle.Of(HueIds.Hint, 10), sortOrder: 1));
            setup.ShopItems.Add(ShopItem.ForSoftCurrency("tubes_2", ShopCategories.Hints, new[] { new ResourceAmount(HueIds.Coin, 200) }, RewardBundle.Of(HueIds.Tube, 2), sortOrder: 2));
            setup.ShopItems.Add(ShopItem.ForSoftCurrency("tubes_6", ShopCategories.Hints, new[] { new ResourceAmount(HueIds.Coin, 520) }, RewardBundle.Of(HueIds.Tube, 6), sortOrder: 3));

            bool release = !Debug.isDebugBuild;
#if HUE_ADMOB
            if (adMobSettings is AdMobSettings admob)
            {
                _admob = new AdMobAdsProvider(admob, release, NovaForge.Core.Foundation.NullLog.Instance);
                setup.AdsProvider = _admob;
                setup.PrivacyOptions = _admob;
            }
#endif
            if (setup.AdsProvider == null && !release) setup.AdsProvider = new MockAdsProvider();
            return setup;
        }

        public static readonly AchievementDefinition[] Achievements =
        {
            new AchievementDefinition("ach.solved_1", HueIds.StatSolved, 1, RewardBundle.Of(HueIds.Coin, 20)),
            new AchievementDefinition("ach.solved_25", HueIds.StatSolved, 25, RewardBundle.Of(HueIds.Coin, 100)),
            new AchievementDefinition("ach.solved_100", HueIds.StatSolved, 100, RewardBundle.Of(HueIds.Coin, 300)),
            new AchievementDefinition("ach.solved_500", HueIds.StatSolved, 500, RewardBundle.Of(HueIds.Coin, 1000)),
            new AchievementDefinition("ach.perfect_25", HueIds.StatPerfect, 25, RewardBundle.Of(HueIds.Hint, 3)),
            new AchievementDefinition("ach.streak_7", HueIds.StatDailyStreak, 7, RewardBundle.Of(HueIds.Coin, 200)),
            new AchievementDefinition("ach.stages_6", HueIds.StatStages, 6, RewardBundle.Of(HueIds.Pigment, 40)),
            new AchievementDefinition("ach.worlds_all", HueIds.StatWorlds, 6, RewardBundle.Of(HueIds.Coin, 1500)),
            new AchievementDefinition("ach.challenge_10", HueIds.StatChallenge, 10, RewardBundle.Of(HueIds.Tube, 3)),
            new AchievementDefinition("ach.master_25", HueIds.StatMaster, 25, RewardBundle.Of(HueIds.Coin, 800)),
            new AchievementDefinition("ach.tubes_1000", HueIds.StatTubes, 1000, RewardBundle.Of(HueIds.Coin, 400)),
            new AchievementDefinition("ach.collector_10", HueIds.StatCosmetics, 10, RewardBundle.Of(HueIds.Pigment, 80)),
        };

        public static class Tutorials
        {
            public const string Basic = "hue_basic", Tools = "hue_tools", Hidden = "hue_hidden", Locked = "hue_locked", Frozen = "hue_frozen",
                Restricted = "hue_restricted", Valves = "hue_valves", Challenge = "hue_challenge", Master = "hue_master", Seen = "seen";
        }

        /// <summary>
        /// The store audience includes children (Google Play Families policy): every ad request is child-directed
        /// (no personalisation, general-audience ads only, no UMP consent form). Must be set before the ads SDK starts.
        /// </summary>
        public const bool ChildDirected = true;

        protected override void OnCoreBuilt(NovaForgeCore core)
        {
            core.Consent.SetChildDirected(ChildDirected);
#if HUE_ADMOB
            if (_admob != null)
            {
                _admob.Log = core.Log;
                AdMobConsentBridge.Connect(_admob, core.Consent);
            }
#endif
        }

        protected override void OnCoreReady(NovaForgeCore core)
        {
            _slot = new NovaForge.Core.Data.SaveSlot<HueProfile>(core.Saves, "hue_profile", HueProfile.Version, () => new HueProfile());
            Profile = _slot.Load().Data ?? new HueProfile();
            Profile.Normalize();
            Profile.SessionsPlayed++;
            SaveProfile();
            _achSub = core.Events.Subscribe<AchievementUnlocked>(e => GrantCosmetics(e.Achievement.Id));
            _settingsSub = core.Events.Subscribe<NovaForge.Core.Localization.LanguageChanged>(_ => ApplyLook());
            core.Statistics.SetMax(HueIds.StatCosmetics, Profile.Owned.Count);
            ApplyLook();
            if (AudioService.Instance != null) AudioService.Instance.PlayMusic(HueSounds.Music);
            IsReady = true;
            WarmUp(GameMode.Daily, Today);
            if (UIManager.Instance != null && UIManager.Instance.Navigation.CurrentScreen == HueViews.Splash) { /* splash moves on */ }
        }

        protected override void OnDestroy()
        {
            _achSub?.Dispose();
            _settingsSub?.Dispose();
            if (Instance == this) Instance = null;
            base.OnDestroy();
        }

        public void SaveProfile() => _slot?.Save(Profile);

        // ---------------------------------------------------------------- look

        public HueSkin Skin => HueStyle.Skin(Profile.EquippedId(CosmeticSlot.Theme), Profile.Dark);

        public BoardLook Look => new BoardLook
        {
            Palette = Profile.EquippedId(CosmeticSlot.Palette),
            Bottle = Profile.EquippedId(CosmeticSlot.Bottle),
            Liquid = Profile.EquippedId(CosmeticSlot.Liquid),
            Particles = Profile.EquippedId(CosmeticSlot.Particles),
            Dark = Profile.Dark,
            ColorBlind = Profile.ColorBlind,
            ReduceMotion = Profile.ReduceMotion,
        };

        /// <summary>Applies theme colours everywhere and rebuilds the visible views.</summary>
        public void ApplyLook()
        {
            HueUI.S = Skin;
            if (background != null)
            {
                background.color = HueUI.S.Background;
                var decor = background.GetComponent<HueBackground>();
                if (decor != null) decor.Apply(Profile.EquippedId(CosmeticSlot.Decor));
            }
            if (popupDim != null) popupDim.color = HueUI.S.Dim;
            var cam = Camera.main;
            if (cam != null) cam.backgroundColor = HueUI.S.Background;
            Core?.Events.Publish(new LookChanged());
        }

        // ---------------------------------------------------------------- levels

        /// <summary>Generates a level on a worker thread (cached). Fast for most levels; master levels take a moment.</summary>
        public Task<LevelDef> GetLevelAsync(GameMode mode, int number)
        {
            var id = HueLevels.Id(mode, number);
            if (_pending.TryGetValue(id, out var task) && !task.IsFaulted) return task;
            if (_pending.Count > 24) _pending.Clear();
            task = Task.Run(() => HueLevels.Get(mode, number));
            _pending[id] = task;
            return task;
        }

        public void WarmUp(GameMode mode, int number)
        {
            if (number >= 1 && number <= HueLevels.CountOf(mode)) GetLevelAsync(mode, number);
        }

        public int NextNumber(GameMode mode) => Math.Min(HueLevels.CountOf(mode), Profile.Reached(mode) + 1);

        public bool IsModeOpen(GameMode mode) => mode switch
        {
            GameMode.Challenge => Profile.RelaxReached >= ChallengeUnlock,
            GameMode.Master => Profile.RelaxReached >= MasterUnlock,
            _ => true,
        };

        /// <summary>Opens gameplay for a level.</summary>
        public void Play(GameMode mode, int number)
        {
            var nav = UIManager.Instance.Navigation;
            if (nav.CurrentScreen == HueViews.Gameplay && GameplayView.Current != null)
            {
                GameplayView.Current.Load(new PlayArgs(mode, number));
                return;
            }
            nav.PushScreenAsync(HueViews.Gameplay, new PlayArgs(mode, number)).Forget();
        }

        /// <summary>Records a win: progress, bests, coins, pigment, statistics, daily streak and event progress.</summary>
        public WinSummary CompleteLevel(HueGame game, int seconds)
        {
            var level = game.Level;
            int stars = game.Stars();
            bool hadRecord = Profile.Levels.TryGetValue(level.Id, out var old);
            int oldBest = hadRecord ? old.BestMoves : int.MaxValue;
            bool first = Profile.RecordWin(level, stars, game.Moves, seconds);
            var s = new WinSummary
            {
                Level = level, Stars = stars, Moves = game.Moves, Seconds = seconds, First = first,
                NewBest = hadRecord && game.Moves < oldBest,
                Coins = HueRewards.Coins(level, stars, first),
                Pigment = HueRewards.Pigment(level, stars, first),
            };
            if (level.Mode == GameMode.Daily && Profile.CompleteDaily(level.Number))
            {
                s.DailyDone = true;
                s.Streak = Profile.DailyStreak;
                s.Coins += HueRewards.DailyStreakBonus(Profile.DailyStreak);
                Core.Statistics.Increment(HueIds.StatDaily);
                Core.Statistics.SetMax(HueIds.StatDailyStreak, Profile.DailyBestStreak);
            }
            if (level.Mode == GameMode.Event && first)
            {
                var ev = HueEvents.Active(Now);
                if (ev != null)
                {
                    var key = ev.Key(Now);
                    Profile.EventProgress.TryGetValue(key, out var done);
                    Profile.EventProgress[key] = done + 1;
                    Core.Statistics.Increment(HueIds.StatEvent);
                    if (done + 1 >= ev.Levels) GrantCosmetics("event." + ev.Id);
                }
            }
            s.RewardGrant = "win:" + level.Id + ":" + Guid.NewGuid().ToString("N");
            var tx = new EconomyTransaction(s.RewardGrant, "level_win").Credit(HueIds.Coin, s.Coins).Credit(HueIds.Pigment, s.Pigment);
            Core.Economy.Apply(tx);
            var st = Core.Statistics;
            st.Increment(HueIds.StatSolved);
            st.Increment(HueIds.StatStars, stars);
            st.Increment(HueIds.StatMoves, game.Moves);
            st.Increment(HueIds.StatSeconds, seconds);
            st.Increment(HueIds.StatTubes, level.Colors);
            st.Increment(CoreStats.CoinsEarned, s.Coins);
            if (stars == 3) st.Increment(HueIds.StatPerfect);
            if (level.Mode == GameMode.Challenge) st.Increment(HueIds.StatChallenge);
            if (level.Mode == GameMode.Master) st.Increment(HueIds.StatMaster);
            SaveProfile();
            Core.Analytics?.Log("hue_level_win", new Dictionary<string, object>
            {
                ["level"] = level.Id, ["stars"] = stars, ["moves"] = game.Moves, ["seconds"] = seconds, ["assists"] = game.Assists,
            });
            return s;
        }

        /// <summary>Doubles the coins of a win (rewarded video).</summary>
        public void GrantDouble(WinSummary s) =>
            Core.Economy.Apply(new EconomyTransaction(s.RewardGrant + ":double", "double_reward").Credit(HueIds.Coin, s.Coins));

        // ---------------------------------------------------------------- worlds and cosmetics

        public long Balance(string id) => Core.Economy.GetBalance(id);

        public bool TryRestore(WorldDef w)
        {
            int cost = HueWorlds.NextCost(Profile, w);
            if (cost <= 0 || !HueWorlds.IsUnlocked(Profile, w)) return false;
            var tx = new EconomyTransaction("restore:" + w.Id + ":" + HueWorlds.Restored(Profile, w), "restore").Debit(HueIds.Pigment, cost);
            if (Core.Economy.Apply(tx) != TransactionStatus.Success) return false;
            HueWorlds.Restore(Profile, w);
            Core.Statistics.Increment(HueIds.StatStages);
            if (HueWorlds.IsComplete(Profile, w)) Core.Statistics.Increment(HueIds.StatWorlds);
            SaveProfile();
            return true;
        }

        public bool TryBuy(Cosmetic c)
        {
            if (c == null || c.Price <= 0 || Profile.Owned.Contains(c.Id)) return false;
            var tx = new EconomyTransaction("cosmetic:" + c.Id, "cosmetic").Debit(HueIds.Coin, c.Price);
            if (Core.Economy.Apply(tx) != TransactionStatus.Success) return false;
            Profile.Owned.Add(c.Id);
            Core.Statistics.SetMax(HueIds.StatCosmetics, Profile.Owned.Count);
            SaveProfile();
            return true;
        }

        public void Equip(Cosmetic c)
        {
            if (!Profile.Equip(c.Id)) return;
            SaveProfile();
            ApplyLook();
        }

        private void GrantCosmetics(string source)
        {
            bool any = false;
            foreach (var c in HueCosmetics.GrantedBy(source)) any |= Profile.Owned.Add(c.Id);
            if (!any) return;
            Core.Statistics.SetMax(HueIds.StatCosmetics, Profile.Owned.Count);
            SaveProfile();
        }

        // ---------------------------------------------------------------- helpers used by views

        public void SetDark(bool on) { Profile.Dark = on; SaveProfile(); ApplyLook(); }
        public void SetColorBlind(bool on) { Profile.ColorBlind = on; SaveProfile(); ApplyLook(); }
        public void SetReduceMotion(bool on) { Profile.ReduceMotion = on; SaveProfile(); }

        /// <summary>Spends one of a helper item, or offers a rewarded video. True when the helper may be used.</summary>
        public async Task<bool> UseHelperAsync(string item, string placement)
        {
            if (Balance(item) > 0)
            {
                var tx = new EconomyTransaction(item + ":" + Guid.NewGuid().ToString("N"), item + "_use").Debit(item, 1);
                return Core.Economy.Apply(tx) == TransactionStatus.Success;
            }
            return await RewardedAsync(placement);
        }

        public async Task<bool> RewardedAsync(string placement)
        {
            var ads = Core.Ads;
            if (ads == null || !ads.IsRewardedAvailable(placement))
            {
                HueToast.Show(Core.Localization.Get(HueStrings.AdUnavailable));
                return false;
            }
            bool granted = false;
            var outcome = await ads.ShowRewardedAsync(placement, _ => granted = true);
            if (outcome == RewardedAdOutcome.RewardGranted || granted)
            {
                Core.Statistics.Increment(CoreStats.RewardedAdsWatched);
                return true;
            }
            return false;
        }

        /// <summary>Interstitial between levels (frequency and first-session rules come from Core's ad policy).</summary>
        public Task ShowBreakAdAsync() => Core.Ads != null ? Core.Ads.TryShowInterstitialAsync(AdPlacements.LevelEnd) : Task.CompletedTask;

        public static void Sfx(string id)
        {
            if (AudioService.Instance != null) AudioService.Instance.PlaySfx(id);
        }
    }
}
