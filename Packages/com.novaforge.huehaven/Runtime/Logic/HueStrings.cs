using System.Collections.Generic;
using System.Text;

namespace NovaForge.HueHaven
{
    /// <summary>
    /// Every player-facing Hue Haven string in English and Turkish. Keys are constants so code never carries text;
    /// <see cref="AsJsonTables"/> feeds Core's LocalizationService. Tests check both languages have every key.
    /// </summary>
    public static class HueStrings
    {
        public const string En = "en", Tr = "tr";

        public const string AppName = "hue.app_name";
        public const string Tagline = "hue.tagline";
        public const string Play = "hue.play";
        public const string Continue = "hue.continue";
        public const string LevelN = "hue.level_n";
        public const string Moves = "hue.moves";
        public const string MovesLeft = "hue.moves_left";
        public const string Undo = "hue.undo";
        public const string Restart = "hue.restart";
        public const string Hint = "hue.hint";
        public const string AddTube = "hue.add_tube";
        public const string Pause = "hue.pause";
        public const string Resume = "hue.resume";
        public const string Home = "hue.home";
        public const string Settings = "hue.settings";
        public const string Back = "hue.back";
        public const string Close = "hue.close";
        public const string Free = "hue.free";
        public const string WatchAd = "hue.watch_ad";
        public const string Owned = "hue.owned";
        public const string Equip = "hue.equip";
        public const string Equipped = "hue.equipped";
        public const string Locked = "hue.locked";
        public const string Claim = "hue.claim";
        public const string Claimed = "hue.claimed";
        public const string Coins = "hue.coins";
        public const string PigmentName = "hue.pigment";
        public const string Hints = "hue.hints";
        public const string Tubes = "hue.tubes";

        public const string ModeSelect = "hue.mode_select";
        public const string ModeRelax = "hue.mode_relax";
        public const string ModeRelaxDesc = "hue.mode_relax_desc";
        public const string ModeChallenge = "hue.mode_challenge";
        public const string ModeChallengeDesc = "hue.mode_challenge_desc";
        public const string ModeMaster = "hue.mode_master";
        public const string ModeMasterDesc = "hue.mode_master_desc";
        public const string ModeLockedMaster = "hue.mode_locked_master";
        public const string ModeLockedChallenge = "hue.mode_locked_challenge";
        public const string LevelSelect = "hue.level_select";
        public const string Progress = "hue.progress";

        public const string Victory = "hue.victory";
        public const string VictoryLines = "hue.victory_lines";
        public const string Next = "hue.next";
        public const string Replay = "hue.replay";
        public const string DoubleReward = "hue.double_reward";
        public const string NewBest = "hue.new_best";
        public const string GameOver = "hue.game_over";
        public const string GameOverText = "hue.game_over_text";
        public const string TryAgain = "hue.try_again";
        public const string ExtraMoves = "hue.extra_moves";
        public const string NoMoves = "hue.no_moves";
        public const string NoHintFound = "hue.no_hint";
        public const string Stuck = "hue.stuck";
        public const string StuckText = "hue.stuck_text";
        public const string DeadEndText = "hue.dead_end_text";
        public const string StuckLastTube = "hue.stuck_last_tube";
        public const string WatchAdTube = "hue.watch_ad_tube";
        public const string UseTube = "hue.use_tube";
        public const string KeepTrying = "hue.keep_trying";
        public const string NoHints = "hue.no_hints";
        public const string TubeLimit = "hue.tube_limit";
        public const string BuyHints = "hue.buy_hints";
        public const string BuyTubes = "hue.buy_tubes";
        public const string NotEnoughCoins = "hue.not_enough_coins";
        public const string AdUnavailable = "hue.ad_unavailable";
        public const string HardLevel = "hue.hard_level";
        public const string RestartConfirm = "hue.restart_confirm";

        public const string TutBasicTitle = "hue.tut_basic_title";
        public const string TutBasic1 = "hue.tut_basic_1";
        public const string TutBasic2 = "hue.tut_basic_2";
        public const string TutToolsTitle = "hue.tut_tools_title";
        public const string TutTools = "hue.tut_tools";
        public const string TutHiddenTitle = "hue.tut_hidden_title";
        public const string TutHidden = "hue.tut_hidden";
        public const string TutLockedTitle = "hue.tut_locked_title";
        public const string TutLocked = "hue.tut_locked";
        public const string TutFrozenTitle = "hue.tut_frozen_title";
        public const string TutFrozen = "hue.tut_frozen";
        public const string TutRestrictedTitle = "hue.tut_restricted_title";
        public const string TutRestricted = "hue.tut_restricted";
        public const string TutValvesTitle = "hue.tut_valves_title";
        public const string TutValves = "hue.tut_valves";
        public const string TutChallengeTitle = "hue.tut_challenge_title";
        public const string TutChallenge = "hue.tut_challenge";
        public const string TutMasterTitle = "hue.tut_master_title";
        public const string TutMaster = "hue.tut_master";
        public const string GotIt = "hue.got_it";
        public const string FrozenLeft = "hue.frozen_left";

        public const string Worlds = "hue.worlds";
        public const string WorldMap = "hue.world_map";
        public const string Restore = "hue.restore";
        public const string RestoreCost = "hue.restore_cost";
        public const string Restored = "hue.restored";
        public const string WorldLocked = "hue.world_locked";
        public const string WorldComplete = "hue.world_complete";
        public const string StageN = "hue.stage_n";
        public const string NeedPigment = "hue.need_pigment";
        public const string RestoreHint = "hue.restore_hint";

        public const string Daily = "hue.daily";
        public const string DailyPuzzle = "hue.daily_puzzle";
        public const string DailyDesc = "hue.daily_desc";
        public const string DailyDone = "hue.daily_done";
        public const string DailyStreak = "hue.daily_streak";
        public const string DailyReward = "hue.daily_reward";
        public const string Today = "hue.today";
        public const string Event = "hue.event";
        public const string EventProgress = "hue.event_progress";
        public const string EventReward = "hue.event_reward";
        public const string EventDone = "hue.event_done";
        public const string EventNone = "hue.event_none";

        public const string Rewards = "hue.rewards";
        public const string LoginRewards = "hue.login_rewards";
        public const string DayN = "hue.day_n";
        public const string DailyMissions = "hue.daily_missions";
        public const string WeeklyChallenges = "hue.weekly_challenges";
        public const string Achievements = "hue.achievements";
        public const string Collection = "hue.collection";
        public const string Shop = "hue.shop";
        public const string Statistics = "hue.statistics";
        public const string Language = "hue.language";
        public const string RemoveAds = "hue.remove_ads";
        public const string RemoveAdsDesc = "hue.remove_ads_desc";
        public const string StoreUnavailable = "hue.store_unavailable";
        public const string Restore_Purchases = "hue.restore_purchases";
        public const string Purchased = "hue.purchased";
        public const string Unlocked = "hue.unlocked";
        public const string UnlockBy = "hue.unlock_by";
        public const string Price = "hue.price";
        public const string Boosters = "hue.boosters";
        public const string Cosmetics = "hue.cosmetics";
        public const string HintPack = "hue.hint_pack";
        public const string TubePack = "hue.tube_pack";
        public const string Preview = "hue.preview";

        public const string Music = "hue.music";
        public const string Sound = "hue.sound";
        public const string Haptics = "hue.haptics";
        public const string DarkMode = "hue.dark_mode";
        public const string ColorBlind = "hue.color_blind";
        public const string ReduceMotion = "hue.reduce_motion";
        public const string Privacy = "hue.privacy";
        public const string PrivacyOptions = "hue.privacy_options";
        public const string Support = "hue.support";
        public const string Version = "hue.version";
        public const string Display = "hue.display";
        public const string Audio = "hue.audio";
        public const string About = "hue.about";

        public const string StatSolved = "hue.stat_solved";
        public const string StatStars = "hue.stat_stars";
        public const string StatPerfect = "hue.stat_perfect";
        public const string StatTubes = "hue.stat_tubes";
        public const string StatMoves = "hue.stat_moves";
        public const string StatTime = "hue.stat_time";
        public const string StatFastest = "hue.stat_fastest";
        public const string StatDailyBest = "hue.stat_daily_best";
        public const string StatStages = "hue.stat_stages";
        public const string StatChallenge = "hue.stat_challenge";
        public const string StatMaster = "hue.stat_master";
        public const string StatCosmetics = "hue.stat_cosmetics";
        public const string Minutes = "hue.minutes";
        public const string Seconds = "hue.seconds";
        public const string PersonalBests = "hue.personal_bests";
        public const string Overview = "hue.overview";

        public const string MissionSolve = "hue.m_solve";
        public const string MissionStars = "hue.m_stars";
        public const string MissionTubes = "hue.m_tubes";
        public const string MissionDaily = "hue.m_daily";
        public const string MissionChallenge = "hue.m_challenge";
        public const string MissionMaster = "hue.m_master";
        public const string MissionStages = "hue.m_stages";

        public const string Splash = "hue.splash";
        public const string ConfirmTitle = "hue.confirm_title";
        public const string Yes = "hue.yes";
        public const string No = "hue.no";
        public const string Rarity = "hue.rarity";

        public static string WorldName(string id) => "hue.world." + id;
        public static string WorldDesc(string id) => "hue.world_desc." + id;
        public static string StageName(string world, string stage) => "hue.stage." + world + "." + stage;
        public static string CosmeticName(string id) => "hue.cos." + id;
        public static string SlotName(CosmeticSlot slot) => "hue.slot." + slot.ToString().ToLowerInvariant();
        public static string RarityName(Rarity r) => "hue.rarity." + r.ToString().ToLowerInvariant();
        public static string AchievementName(string id) => "hue." + id;
        public static string AchievementDesc(string id) => "hue." + id + ".desc";
        public static string EventName(string id) => "hue.event." + id;

        private static readonly List<(string key, string en, string tr)> Rows = new List<(string, string, string)>
        {
            (AppName, "Hue Haven", "Renk Bahçesi"),
            (Tagline, "Sort. Discover. Create.", "Ayır. Keşfet. Renklendir."),
            (Play, "Play", "Oyna"),
            (Continue, "Continue · Level {0}", "Devam · Bölüm {0}"),
            (LevelN, "Level {0}", "Bölüm {0}"),
            (Moves, "{0} moves", "{0} hamle"),
            (MovesLeft, "{0} moves left", "{0} hamle kaldı"),
            (Undo, "Undo", "Geri al"),
            (Restart, "Restart", "Baştan"),
            (Hint, "Hint", "İpucu"),
            (AddTube, "Tube", "Tüp"),
            (Pause, "Paused", "Duraklatıldı"),
            (Resume, "Resume", "Devam et"),
            (Home, "Home", "Ana menü"),
            (Settings, "Settings", "Ayarlar"),
            (Back, "Back", "Geri"),
            (Close, "Close", "Kapat"),
            (Free, "Free", "Ücretsiz"),
            (WatchAd, "Watch ad", "Reklam izle"),
            (Owned, "Owned", "Sahipsin"),
            (Equip, "Use", "Kullan"),
            (Equipped, "In use", "Kullanılıyor"),
            (Locked, "Locked", "Kilitli"),
            (Claim, "Claim", "Al"),
            (Claimed, "Claimed", "Alındı"),
            (Coins, "Coins", "Altın"),
            (PigmentName, "Pigment", "Pigment"),
            (Hints, "Hints", "İpucu"),
            (Tubes, "Extra tubes", "Ek tüp"),

            (ModeSelect, "Modes", "Modlar"),
            (ModeRelax, "Journey", "Yolculuk"),
            (ModeRelaxDesc, "No limits. Sort at your own pace.", "Sınır yok. Kendi temponda ayır."),
            (ModeChallenge, "Challenge", "Meydan Okuma"),
            (ModeChallengeDesc, "Finish within a move limit.", "Hamle sınırı içinde bitir."),
            (ModeMaster, "Master", "Usta"),
            (ModeMasterDesc, "Deeper tubes, many colours, every mechanic.", "Derin tüpler, çok renk, tüm mekanikler."),
            (ModeLockedChallenge, "Opens after level {0}", "{0}. bölümden sonra açılır"),
            (ModeLockedMaster, "Opens after level {0}", "{0}. bölümden sonra açılır"),
            (LevelSelect, "Levels", "Bölümler"),
            (Progress, "{0} / {1}", "{0} / {1}"),

            (Victory, "Beautifully sorted", "Kusursuz ayrıldı"),
            (VictoryLines, "{0} moves · {1}", "{0} hamle · {1}"),
            (Next, "Next", "Sonraki"),
            (Replay, "Replay", "Tekrar"),
            (DoubleReward, "Double reward", "Ödülü ikiye katla"),
            (NewBest, "New personal best", "Yeni kişisel rekor"),
            (GameOver, "Out of moves", "Hamle bitti"),
            (GameOverText, "So close. Try again or take a few extra moves.", "Çok yaklaştın. Tekrar dene ya da birkaç ek hamle al."),
            (TryAgain, "Try again", "Tekrar dene"),
            (ExtraMoves, "+{0} moves", "+{0} hamle"),
            (NoMoves, "No moves left. Add a tube or start over.", "Hamle kalmadı. Tüp ekle ya da baştan başla."),
            (NoHintFound, "No way forward from here. Add a tube or start over.", "Buradan çıkış yok. Tüp ekle ya da baştan başla."),
            (Stuck, "Stuck", "Takıldın"),
            (StuckText, "No moves left. Add an empty tube to keep going, or start the level over.", "Hamle kalmadı. Devam etmek için boş tüp ekle ya da bölüme baştan başla."),
            (DeadEndText, "This board can no longer be solved. Add an empty tube, or start the level over.", "Bu dizilim artık çözülemiyor. Boş tüp ekle ya da bölüme baştan başla."),
            (StuckLastTube, "You have used both extra tubes. Start the level over.", "İki ek tüpü de kullandın. Bölüme baştan başla."),
            (WatchAdTube, "Watch ad: +1 tube", "Reklam izle: +1 tüp"),
            (UseTube, "Use a tube ({0} left)", "Tüp kullan ({0} kaldı)"),
            (KeepTrying, "Keep trying", "Denemeye devam et"),
            (NoHints, "No hints left.", "İpucun kalmadı."),
            (TubeLimit, "Two extra tubes per level.", "Bölüm başına en fazla iki ek tüp."),
            (BuyHints, "Get 3 hints", "3 ipucu al"),
            (BuyTubes, "Get 2 tubes", "2 tüp al"),
            (NotEnoughCoins, "Not enough coins.", "Yeterli altın yok."),
            (AdUnavailable, "No video available right now.", "Şu an video yok."),
            (HardLevel, "Hard level", "Zor bölüm"),
            (RestartConfirm, "Start this level over?", "Bölüme baştan başlansın mı?"),

            (TutBasicTitle, "Pour to sort", "Dökerek ayır"),
            (TutBasic1, "Tap a tube to pick it up.", "Almak için bir tüpe dokun."),
            (TutBasic2, "Tap another tube to pour. Colour must match the top, or the tube must be empty.", "Dökmek için başka bir tüpe dokun. Üstteki renk aynı olmalı ya da tüp boş olmalı."),
            (TutToolsTitle, "Your tools", "Araçların"),
            (TutTools, "Pours can't be taken back, so plan ahead. Stuck? Ask for a hint or add an empty tube.", "Dökülen geri alınmaz, önceden düşün. Takılırsan ipucu iste ya da boş tüp ekle."),
            (TutHiddenTitle, "Hidden colours", "Gizli renkler"),
            (TutHidden, "Shaded layers hide their colour. Pour from above to reveal them.", "Gölgeli katmanların rengi gizli. Üstünden dökerek ortaya çıkar."),
            (TutLockedTitle, "Locked tube", "Kilitli tüp"),
            (TutLocked, "A locked tube opens when the colour on its lock is fully sorted.", "Kilitli tüp, kilidindeki renk tamamen ayrılınca açılır."),
            (TutFrozenTitle, "Frozen tube", "Donmuş tüp"),
            (TutFrozen, "A frozen tube thaws after you complete the shown number of tubes.", "Donmuş tüp, gösterilen sayıda tüpü tamamlayınca çözülür."),
            (TutRestrictedTitle, "Single-colour tube", "Tek renk tüpü"),
            (TutRestricted, "This tube only accepts the colour of its ring.", "Bu tüp yalnızca halkasındaki rengi kabul eder."),
            (TutValvesTitle, "Valves", "Vanalar"),
            (TutValves, "Arrow up: pour out only. Arrow down: pour in only.", "Yukarı ok: yalnızca dökülür. Aşağı ok: yalnızca doldurulur."),
            (TutChallengeTitle, "Challenge", "Meydan Okuma"),
            (TutChallenge, "Each level has a move limit. Plan before you pour.", "Her bölümün hamle sınırı var. Dökmeden önce planla."),
            (TutMasterTitle, "Master", "Usta"),
            (TutMaster, "Five layers per tube and many colours. Take your time.", "Tüp başına beş katman ve çok renk. Acele etme."),
            (GotIt, "Got it", "Anladım"),
            (FrozenLeft, "{0}", "{0}"),

            (Worlds, "Worlds", "Dünyalar"),
            (WorldMap, "Restore the world", "Dünyayı canlandır"),
            (Restore, "Restore", "Canlandır"),
            (RestoreCost, "Restore · {0}", "Canlandır · {0}"),
            (Restored, "Restored", "Canlandı"),
            (WorldLocked, "Restore the previous world to open", "Açmak için önceki dünyayı canlandır"),
            (WorldComplete, "Fully restored", "Tamamen canlandı"),
            (StageN, "{0} of {1}", "{0} / {1}"),
            (NeedPigment, "Solve puzzles to earn pigment.", "Pigment kazanmak için bulmaca çöz."),
            (RestoreHint, "Every solved puzzle brings pigment.", "Çözdüğün her bulmaca pigment kazandırır."),

            (Daily, "Daily", "Günlük"),
            (DailyPuzzle, "Daily puzzle", "Günün bulmacası"),
            (DailyDesc, "One puzzle, the same for everyone today.", "Bugün herkes için aynı bulmaca."),
            (DailyDone, "Solved today. A new one arrives tomorrow.", "Bugün çözüldü. Yenisi yarın geliyor."),
            (DailyStreak, "{0} day streak", "{0} günlük seri"),
            (DailyReward, "+{0} coins · {1} day streak", "+{0} altın · {1} günlük seri"),
            (Today, "Today", "Bugün"),
            (Event, "Event", "Etkinlik"),
            (EventProgress, "{0} / {1} puzzles", "{0} / {1} bulmaca"),
            (EventReward, "Reward: {0}", "Ödül: {0}"),
            (EventDone, "Event complete", "Etkinlik tamamlandı"),
            (EventNone, "No event right now. Seasonal events return regularly.", "Şu an etkinlik yok. Mevsim etkinlikleri düzenli gelir."),

            (Rewards, "Rewards", "Ödüller"),
            (LoginRewards, "Daily gifts", "Günlük hediyeler"),
            (DayN, "Day {0}", "Gün {0}"),
            (DailyMissions, "Daily missions", "Günlük görevler"),
            (WeeklyChallenges, "Weekly challenges", "Haftalık hedefler"),
            (Achievements, "Achievements", "Başarımlar"),
            (Collection, "Collection", "Koleksiyon"),
            (Shop, "Shop", "Mağaza"),
            (Statistics, "Statistics", "İstatistikler"),
            (Language, "Language", "Dil"),
            (RemoveAds, "Remove ads", "Reklamları kaldır"),
            (RemoveAdsDesc, "No more interstitial ads. Rewarded videos stay optional.", "Geçiş reklamları kalkar. Ödüllü videolar isteğe bağlı kalır."),
            (StoreUnavailable, "Not available yet", "Henüz yok"),
            (Restore_Purchases, "Restore purchases", "Satın alımları geri yükle"),
            (Purchased, "Purchased", "Satın alındı"),
            (Unlocked, "Unlocked", "Açıldı"),
            (UnlockBy, "Unlock: {0}", "Kilidi aç: {0}"),
            (Price, "{0}", "{0}"),
            (Boosters, "Helpers", "Yardımcılar"),
            (Cosmetics, "Styles", "Stiller"),
            (HintPack, "{0} hints", "{0} ipucu"),
            (TubePack, "{0} extra tubes", "{0} ek tüp"),
            (Preview, "Preview", "Önizleme"),

            (Music, "Music", "Müzik"),
            (Sound, "Sound effects", "Ses efektleri"),
            (Haptics, "Vibration", "Titreşim"),
            (DarkMode, "Dark mode", "Karanlık mod"),
            (ColorBlind, "Colour symbols", "Renk sembolleri"),
            (ReduceMotion, "Reduce motion", "Hareketi azalt"),
            (Privacy, "Privacy policy", "Gizlilik politikası"),
            (PrivacyOptions, "Privacy choices", "Gizlilik tercihleri"),
            (Support, "Support", "Destek"),
            (Version, "Version {0}", "Sürüm {0}"),
            (Display, "Display", "Görünüm"),
            (Audio, "Sound", "Ses"),
            (About, "About", "Hakkında"),

            (StatSolved, "Puzzles solved", "Çözülen bulmaca"),
            (StatStars, "Stars earned", "Kazanılan yıldız"),
            (StatPerfect, "Perfect solves", "Kusursuz çözüm"),
            (StatTubes, "Tubes completed", "Tamamlanan tüp"),
            (StatMoves, "Total pours", "Toplam dökme"),
            (StatTime, "Time sorting", "Ayırma süresi"),
            (StatFastest, "Fastest solve", "En hızlı çözüm"),
            (StatDailyBest, "Best daily streak", "En iyi günlük seri"),
            (StatStages, "Stages restored", "Canlanan aşama"),
            (StatChallenge, "Challenge levels", "Meydan okuma bölümü"),
            (StatMaster, "Master levels", "Usta bölümü"),
            (StatCosmetics, "Styles collected", "Toplanan stil"),
            (Minutes, "{0} min", "{0} dk"),
            (Seconds, "{0} s", "{0} sn"),
            (PersonalBests, "Personal bests", "Kişisel rekorlar"),
            (Overview, "Overview", "Genel"),

            (MissionSolve, "Solve {0} puzzles", "{0} bulmaca çöz"),
            (MissionStars, "Earn {0} stars", "{0} yıldız kazan"),
            (MissionTubes, "Complete {0} tubes", "{0} tüp tamamla"),
            (MissionDaily, "Solve the daily puzzle", "Günün bulmacasını çöz"),
            (MissionChallenge, "Win {0} challenge levels", "{0} meydan okuma kazan"),
            (MissionMaster, "Win a master level", "Bir usta bölümü kazan"),
            (MissionStages, "Restore {0} stages", "{0} aşama canlandır"),

            (Splash, "Sort. Discover. Create.", "Ayır. Keşfet. Renklendir."),
            (ConfirmTitle, "Are you sure?", "Emin misin?"),
            (Yes, "Yes", "Evet"),
            (No, "No", "Hayır"),
            (Rarity, "Rarity", "Nadirlik"),

            ("hue.world.garden", "Colour Garden", "Renk Bahçesi"),
            ("hue.world.greenhouse", "Magical Greenhouse", "Büyülü Sera"),
            ("hue.world.coast", "Coastal Village", "Sahil Köyü"),
            ("hue.world.atelier", "Art Atelier", "Sanat Atölyesi"),
            ("hue.world.crystal", "Crystal Valley", "Kristal Vadi"),
            ("hue.world.paradise", "Botanical Paradise", "Botanik Cennet"),
            ("hue.world_desc.garden", "A quiet garden waiting for its colours.", "Renklerini bekleyen sessiz bir bahçe."),
            ("hue.world_desc.greenhouse", "Glass, light and rare blooms.", "Cam, ışık ve nadir çiçekler."),
            ("hue.world_desc.coast", "Painted houses by a calm sea.", "Sakin denizin kıyısında boyalı evler."),
            ("hue.world_desc.atelier", "A studio full of half-finished art.", "Yarım kalmış eserlerle dolu bir atölye."),
            ("hue.world_desc.crystal", "Cold light between the peaks.", "Zirveler arasında soğuk bir ışık."),
            ("hue.world_desc.paradise", "Where every colour comes home.", "Bütün renklerin yuvası."),

            ("hue.stage.garden.path", "Stone path", "Taş yol"),
            ("hue.stage.garden.fountain", "Fountain", "Çeşme"),
            ("hue.stage.garden.beds", "Flower beds", "Çiçek tarhları"),
            ("hue.stage.garden.trees", "Trees", "Ağaçlar"),
            ("hue.stage.garden.arbor", "Rose arbor", "Gül kemeri"),
            ("hue.stage.garden.butterflies", "Butterflies", "Kelebekler"),
            ("hue.stage.greenhouse.frame", "Iron frame", "Demir çatı"),
            ("hue.stage.greenhouse.ferns", "Ferns", "Eğrelti otları"),
            ("hue.stage.greenhouse.orchids", "Orchids", "Orkideler"),
            ("hue.stage.greenhouse.vines", "Vines", "Sarmaşıklar"),
            ("hue.stage.greenhouse.lanterns", "Lanterns", "Fenerler"),
            ("hue.stage.greenhouse.glass", "Stained glass", "Vitray"),
            ("hue.stage.coast.sea", "Sea", "Deniz"),
            ("hue.stage.coast.houses", "Houses", "Evler"),
            ("hue.stage.coast.boats", "Boats", "Tekneler"),
            ("hue.stage.coast.lighthouse", "Lighthouse", "Deniz feneri"),
            ("hue.stage.coast.awnings", "Awnings", "Tenteler"),
            ("hue.stage.coast.gulls", "Gulls", "Martılar"),
            ("hue.stage.atelier.walls", "Walls", "Duvarlar"),
            ("hue.stage.atelier.easel", "Easel", "Şövale"),
            ("hue.stage.atelier.canvas", "Canvas", "Tuval"),
            ("hue.stage.atelier.shelves", "Paint shelves", "Boya rafları"),
            ("hue.stage.atelier.window", "Window", "Pencere"),
            ("hue.stage.atelier.rug", "Rug", "Halı"),
            ("hue.stage.crystal.valley", "Valley", "Vadi"),
            ("hue.stage.crystal.river", "River", "Nehir"),
            ("hue.stage.crystal.crystals", "Crystals", "Kristaller"),
            ("hue.stage.crystal.peaks", "Peaks", "Zirveler"),
            ("hue.stage.crystal.aurora", "Aurora", "Kutup ışığı"),
            ("hue.stage.crystal.stars", "Stars", "Yıldızlar"),
            ("hue.stage.paradise.lagoon", "Lagoon", "Lagün"),
            ("hue.stage.paradise.palms", "Palms", "Palmiyeler"),
            ("hue.stage.paradise.blooms", "Blooms", "Çiçekler"),
            ("hue.stage.paradise.falls", "Waterfall", "Şelale"),
            ("hue.stage.paradise.birds", "Birds", "Kuşlar"),
            ("hue.stage.paradise.rainbow", "Rainbow", "Gökkuşağı"),

            ("hue.slot.bottle", "Bottles", "Şişeler"),
            ("hue.slot.liquid", "Liquid effects", "Sıvı efektleri"),
            ("hue.slot.palette", "Palettes", "Paletler"),
            ("hue.slot.theme", "Themes", "Temalar"),
            ("hue.slot.particles", "Particles", "Parçacıklar"),
            ("hue.slot.decor", "Decorations", "Süslemeler"),
            ("hue.rarity.common", "Common", "Yaygın"),
            ("hue.rarity.rare", "Rare", "Nadir"),
            ("hue.rarity.epic", "Epic", "Destansı"),
            ("hue.rarity.legendary", "Legendary", "Efsanevi"),

            ("hue.cos.bottle.classic", "Classic", "Klasik"),
            ("hue.cos.bottle.slender", "Slender", "İnce"),
            ("hue.cos.bottle.flask", "Flask", "Balon"),
            ("hue.cos.bottle.square", "Prism", "Prizma"),
            ("hue.cos.bottle.royal", "Royal", "Kraliyet"),
            ("hue.cos.liquid.still", "Still", "Durgun"),
            ("hue.cos.liquid.gloss", "Gloss", "Parlak"),
            ("hue.cos.liquid.shimmer", "Shimmer", "Işıltı"),
            ("hue.cos.liquid.aurora", "Aurora", "Aurora"),
            ("hue.cos.palette.classic", "Classic", "Klasik"),
            ("hue.cos.palette.nordic", "Nordic", "İskandinav"),
            ("hue.cos.palette.pastel", "Pastel", "Pastel"),
            ("hue.cos.palette.earth", "Earth", "Toprak"),
            ("hue.cos.palette.jewel", "Jewel", "Mücevher"),
            ("hue.cos.palette.winter", "Winter Bloom", "Kış Çiçeği"),
            ("hue.cos.theme.ivory", "Ivory", "Fildişi"),
            ("hue.cos.theme.sage", "Sage", "Adaçayı"),
            ("hue.cos.theme.sand", "Sand", "Kum"),
            ("hue.cos.theme.mist", "Mist", "Sis"),
            ("hue.cos.theme.dusk", "Dusk", "Alacakaranlık"),
            ("hue.cos.particles.sparkle", "Sparkle", "Pırıltı"),
            ("hue.cos.particles.petals", "Petals", "Taç yaprakları"),
            ("hue.cos.particles.bubbles", "Bubbles", "Kabarcıklar"),
            ("hue.cos.particles.stars", "Stardust", "Yıldız tozu"),
            ("hue.cos.decor.none", "None", "Yok"),
            ("hue.cos.decor.leaves", "Leaves", "Yapraklar"),
            ("hue.cos.decor.waves", "Waves", "Dalgalar"),
            ("hue.cos.decor.blossom", "Blossom", "Çiçek dalı"),
            ("hue.cos.decor.constellation", "Constellation", "Takımyıldız"),

            ("hue.event.winter", "Winter Bloom", "Kış Çiçeği"),
            ("hue.event.spring", "Spring Garden", "Bahar Bahçesi"),
            ("hue.event.summer", "Summer Coast", "Yaz Kıyısı"),
            ("hue.event.autumn", "Autumn Atelier", "Sonbahar Atölyesi"),

            ("hue.ach.solved_1", "First pour", "İlk dökme"),
            ("hue.ach.solved_1.desc", "Solve your first puzzle.", "İlk bulmacanı çöz."),
            ("hue.ach.solved_25", "Steady hand", "Sakin el"),
            ("hue.ach.solved_25.desc", "Solve 25 puzzles.", "25 bulmaca çöz."),
            ("hue.ach.solved_100", "Colour keeper", "Renk bekçisi"),
            ("hue.ach.solved_100.desc", "Solve 100 puzzles.", "100 bulmaca çöz."),
            ("hue.ach.solved_500", "Hue master", "Renk ustası"),
            ("hue.ach.solved_500.desc", "Solve 500 puzzles.", "500 bulmaca çöz."),
            ("hue.ach.perfect_25", "Flawless", "Kusursuz"),
            ("hue.ach.perfect_25.desc", "Earn three stars 25 times.", "25 kez üç yıldız kazan."),
            ("hue.ach.streak_7", "Daily ritual", "Günlük ritüel"),
            ("hue.ach.streak_7.desc", "Reach a 7 day daily puzzle streak.", "7 günlük bulmaca serisine ulaş."),
            ("hue.ach.stages_6", "First bloom", "İlk çiçek"),
            ("hue.ach.stages_6.desc", "Restore 6 stages.", "6 aşama canlandır."),
            ("hue.ach.worlds_all", "Haven restored", "Cennet canlandı"),
            ("hue.ach.worlds_all.desc", "Restore all six worlds.", "Altı dünyanın hepsini canlandır."),
            ("hue.ach.challenge_10", "Under pressure", "Baskı altında"),
            ("hue.ach.challenge_10.desc", "Win 10 challenge levels.", "10 meydan okuma kazan."),
            ("hue.ach.master_25", "Grand master", "Büyük usta"),
            ("hue.ach.master_25.desc", "Win 25 master levels.", "25 usta bölümü kazan."),
            ("hue.ach.tubes_1000", "Thousand tubes", "Bin tüp"),
            ("hue.ach.tubes_1000.desc", "Complete 1000 tubes.", "1000 tüp tamamla."),
            ("hue.ach.collector_10", "Collector", "Koleksiyoncu"),
            ("hue.ach.collector_10.desc", "Own 10 styles.", "10 stile sahip ol."),
        };

        public static IEnumerable<string> Keys
        {
            get { foreach (var r in Rows) yield return r.key; }
        }

        public static string Get(string language, string key)
        {
            foreach (var r in Rows)
                if (r.key == key) return language == Tr ? r.tr : r.en;
            return null;
        }

        /// <summary>One JSON object per language for Core's localization tables.</summary>
        public static IEnumerable<KeyValuePair<string, string>> AsJsonTables()
        {
            yield return new KeyValuePair<string, string>(En, Json(false));
            yield return new KeyValuePair<string, string>(Tr, Json(true));
        }

        public static IReadOnlyList<(string key, string en, string tr)> All => Rows;

        private static string Json(bool tr)
        {
            var sb = new StringBuilder("{");
            for (int i = 0; i < Rows.Count; i++)
            {
                if (i > 0) sb.Append(',');
                Quote(sb, Rows[i].key);
                sb.Append(':');
                Quote(sb, tr ? Rows[i].tr : Rows[i].en);
            }
            return sb.Append('}').ToString();
        }

        private static void Quote(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }
    }
}
