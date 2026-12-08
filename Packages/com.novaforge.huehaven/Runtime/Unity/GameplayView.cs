using System;
using System.Threading.Tasks;
using NovaForge.Core.UI;
using NovaForge.UI;
using NovaForge.Unity.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>
    /// The puzzle screen. Top: pause, level and progress, settings. Centre: the tubes. Bottom: hint and extra tube
    /// (no undo or restart: a stuck board opens <see cref="StuckView"/>). Args: <see cref="PlayArgs"/>.
    /// </summary>
    public sealed class GameplayView : HueView
    {
        public static GameplayView Current { get; private set; }

        private PlayArgs _args;
        private HueGame _game;
        private BoardView _board;
        private TMP_Text _title, _sub, _hintCount, _tubeCount, _coach;
        private Image _progress;
        private Button _hint, _tube;
        private float _seconds;
        private bool _finished, _loading;
        private int _loadToken;

        public HueGame Game => _game;
        public BoardView Board => _board;
        public bool IsLoading => _loading;

        protected override void OnShowing(object args)
        {
            Current = this;
            if (args is PlayArgs p) _args = p;
            base.OnShowing(args);
        }

        protected override void OnHidden()
        {
            base.OnHidden();
            if (Current == this) Current = null;
        }

        /// <summary>Loads another level in place (next level, replay).</summary>
        public void Load(PlayArgs args)
        {
            _args = args;
            _game = null;
            Rebuild();
        }

        protected override void Build(RectTransform root, object args)
        {
            if (_args == null) _args = new PlayArgs(GameMode.Relax, App.NextNumber(GameMode.Relax));

            // ---- top bar
            var top = HueUI.Band(HueUI.Rect(root, "Top"), 1f, -20f, 170f, 40f);
            var pause = HueUI.IconButton(top, HueIcons.Pause, OpenPause, 120f);
            HueUI.Place((RectTransform)pause.transform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(120, 120));
            var settings = HueUI.IconButton(top, HueIcons.Settings, () => Navigation.ShowPopupAsync(HueViews.Settings).Forget(), 120f);
            HueUI.Place((RectTransform)settings.transform, new Vector2(1, 0.5f), Vector2.zero, new Vector2(120, 120));
            var center = HueUI.Fill(HueUI.Rect(top, "Center"), 150, 0, 150, 0);
            HueUI.Column(center, 6, 0, 6, 0, TextAnchor.MiddleCenter);
            _title = HueUI.Fit(HueUI.Label(center, "", 54f, Weight.Display));
            HueUI.Size(_title, -1, 72);
            _sub = HueUI.Fit(HueUI.Label(center, "", 34f, Weight.Body, S.Muted));
            HueUI.Size(_sub, -1, 44);
            _progress = HueUI.Bar(center, 0f, S.Accent, 10f);
            HueUI.Size(_progress, -1, 10);
            ((RectTransform)_progress.transform).sizeDelta = new Vector2(300, 10);
            var barWrap = _progress.gameObject.AddComponent<LayoutElement>();
            barWrap.preferredWidth = 300;

            // ---- bottom tools
            var tools = HueUI.Band(HueUI.Rect(root, "Tools"), 0f, 40f, 230f, 60f);
            HueUI.Row(tools, 180, 0, TextAnchor.MiddleCenter, false);
            _hint = Tool(tools, HueIcons.Hint, L(HueStrings.Hint), () => OnHint().Forget(), out _hintCount);
            _tube = Tool(tools, HueIcons.Add, L(HueStrings.AddTube), () => OnAddTube().Forget(), out _tubeCount);

            // ---- coach line (tutorial text) above the tools
            _coach = HueUI.Label(root, "", 40f, Weight.Bold, S.Text);
            HueUI.Band(_coach.rectTransform, 0f, 300f, 120f, 80f);
            _coach.gameObject.SetActive(false);

            // ---- board
            var area = HueUI.Fill(HueUI.Rect(root, "Board"), 40, 260, 40, 320);
            _board = area.gameObject.AddComponent<BoardView>();
            _board.Poured += OnPoured;
            _board.Rejected += _ => HueApp.Sfx(HueSounds.Reject);
            _board.Selected += _ => { HueApp.Sfx(HueSounds.Select); Haptics.Play(HapticStrength.Light); };

            if (_game != null && _game.Level.Id == HueLevels.Id(_args.Mode, _args.Number))
            {
                // Rebuilt for a theme change: keep the game, redraw it.
                Canvas.ForceUpdateCanvases();
                _board.Build(_game, App.Look);
                RefreshHud();
                return;
            }
            StartLoad().Forget();
        }

        private Button Tool(Transform parent, string glyph, string label, Action onClick, out TMP_Text badge)
        {
            var col = HueUI.Rect(parent, "Tool");
            // Fixed-size round buttons, centred: the label must not stretch the column across the bar.
            HueUI.Column(col, 10, 0, 0, 0, TextAnchor.MiddleCenter).childForceExpandWidth = false;
            HueUI.Size(col, 220, -1, 0);
            var holder = HueUI.Rect(col, "Holder");
            HueUI.Size(holder, 132, 132);
            var b = HueUI.IconButton(holder, glyph, onClick, 132f);
            HueUI.Fill((RectTransform)b.transform);
            var l = HueUI.Fit(HueUI.Label(col, label, 30f, Weight.Bold, S.Muted));
            HueUI.Size(l, -1, 40);
            badge = null;
            if (glyph == HueIcons.Hint || glyph == HueIcons.Add)
            {
                var dot = HueUI.Circle(holder, "Badge", S.Primary, 52f);
                HueUI.Place(dot.rectTransform, new Vector2(1, 1), new Vector2(6, 6), new Vector2(52, 52), new Vector2(0.5f, 0.5f));
                badge = HueUI.Label(dot.transform, "0", 28f, Weight.Bold, S.OnPrimary);
                HueUI.Fill(badge.rectTransform);
            }
            return b;
        }

        private async Task StartLoad()
        {
            int token = ++_loadToken;
            _loading = true;
            _finished = false;
            _title.text = Title(_args);
            _sub.text = "…";
            var level = await App.GetLevelAsync(_args.Mode, _args.Number);
            if (this == null || token != _loadToken || !gameObject.activeInHierarchy) return;
            _game = new HueGame(level);
            _seconds = 0f;
            _loading = false;
            Canvas.ForceUpdateCanvases();
            _board.Build(_game, App.Look);
            RefreshHud();
            App.WarmUp(_args.Mode, _args.Number + 1);
            ShowTutorials(level);
        }

        private string Title(PlayArgs a) => a.Mode switch
        {
            GameMode.Daily => L(HueStrings.DailyPuzzle),
            GameMode.Event => HueEvents.Active(App.Now) is SeasonalEvent ev ? L(HueStrings.EventName(ev.Id)) : L(HueStrings.Event),
            GameMode.Challenge => L(HueStrings.ModeChallenge) + " · " + a.Number,
            GameMode.Master => L(HueStrings.ModeMaster) + " · " + a.Number,
            _ => F(HueStrings.LevelN, a.Number),
        };

        private void Update()
        {
            if (_game == null || _finished || !IsVisible) return;
            if (Navigation != null && Navigation.OpenPopupCount == 0) _seconds += Time.unscaledDeltaTime;
        }

        private void RefreshHud()
        {
            if (_game == null) return;
            _title.text = Title(_args);
            if (HueLevels.IsHard(_args.Mode, _args.Number)) _title.text += "  ·  " + L(HueStrings.HardLevel);
            _sub.text = _game.MoveLimit > 0 ? F(HueStrings.MovesLeft, _game.MovesLeft) : F(HueStrings.Moves, _game.Moves);
            _sub.color = _game.MoveLimit > 0 && _game.MovesLeft <= 3 ? S.Danger : S.Muted;
            float p = _game.Level.Colors > 0 ? _game.CompletedCount / (float)_game.Level.Colors : 0f;
            var fill = (RectTransform)_progress.transform.Find("Fill");
            if (fill != null)
            {
                fill.gameObject.SetActive(p > 0.001f);
                fill.anchorMax = new Vector2(Mathf.Clamp01(p), 1);
            }
            _tube.interactable = !_finished && _game.CanAddTube;
            SetAlpha(_tube, _tube.interactable);
            if (_hintCount != null) _hintCount.text = Count(App.Balance(HueIds.Hint));
            if (_tubeCount != null) _tubeCount.text = Count(App.Balance(HueIds.Tube));
        }

        private static string Count(long n) => n > 0 ? n.ToString() : "+";

        private static void SetAlpha(Button b, bool on)
        {
            var cg = (b.TryGetComponent<CanvasGroup>(out var existing) ? existing : b.gameObject.AddComponent<CanvasGroup>());
            cg.alpha = on ? 1f : 0.4f;
        }

        // ---------------------------------------------------------------- play

        private void OnPoured(PourResult r)
        {
            HueApp.Sfx(r.Completed ? HueSounds.Complete : HueSounds.Pour);
            Haptics.Play(r.Completed ? HapticStrength.Medium : HapticStrength.Light);
            RefreshHud();
            Coach();
            if (_game.Status == HueStatus.Won) FinishWin().Forget();
            else if (_game.Status == HueStatus.OutOfMoves) FinishOutOfMoves().Forget();
            else if (!_game.HasMove) ShowStuck(noMoves: true).Forget();
            else ProbeDeadEnd().Forget();
        }

        /// <summary>Solver budget for the background dead-end check after each pour.</summary>
        public const int DeadEndNodeLimit = 200_000;

        /// <summary>
        /// Pours cannot be undone, so after each pour a worker thread checks the position can still be won; if not,
        /// the stuck popup offers an empty tube or a fresh start.
        /// </summary>
        private async Task ProbeDeadEnd()
        {
            var game = _game;
            int moves = game.Moves, tubes = game.TubeCount;
            var probe = game.SolvableProbe(DeadEndNodeLimit);
            bool solvable = await Task.Run(probe);
            if (solvable || this == null || _game != game || game.Moves != moves || game.TubeCount != tubes) return;
            await ShowStuck(noMoves: false);
        }

        private async Task ShowStuck(bool noMoves)
        {
            var game = _game;
            int token = _loadToken, moves = game.Moves;
            while (this != null && _board.IsAnimating) await Task.Yield();
            if (this == null || token != _loadToken || _game != game || game.Moves != moves) return;
            if (_finished || game.Status != HueStatus.Playing) return;
            if (Navigation.IsPopupOpen(HueViews.Stuck)) return;
            AudioService.Instance?.PlaySfx(SoundIds.Lose);
            await Navigation.ShowPopupAsync(HueViews.Stuck, new StuckArgs { Game = this, NoMoves = noMoves }, dismissible: false);
        }

        private async Task FinishWin()
        {
            _finished = true;
            RefreshHud();
            int token = _loadToken;
            while (this != null && _board.IsAnimating) await Task.Yield();
            await Task.Delay(App.Profile.ReduceMotion ? 150 : 450);
            if (this == null || token != _loadToken) return;
            var summary = App.CompleteLevel(_game, Mathf.RoundToInt(_seconds));
            AudioService.Instance?.PlaySfx(SoundIds.Win);
            Haptics.Play(HapticStrength.Medium);
            await Navigation.ShowPopupAsync(HueViews.Victory, summary, dismissible: false);
        }

        private async Task FinishOutOfMoves()
        {
            int token = _loadToken;
            while (this != null && _board.IsAnimating) await Task.Yield();
            if (this == null || token != _loadToken || _game.Status != HueStatus.OutOfMoves) return;
            AudioService.Instance?.PlaySfx(SoundIds.Lose);
            await Navigation.ShowPopupAsync(HueViews.GameOver, this, dismissible: false);
        }

        /// <summary>Continue after a rewarded video (from the game over popup).</summary>
        public void AddMoves()
        {
            _game.AddMoves(HueApp.ExtraMoves);
            RefreshHud();
        }

        public void Restart()
        {
            if (_game == null) return;
            _game = new HueGame(_game.Level);
            _seconds = 0f;
            _finished = false;
            _board.Build(_game, App.Look);
            RefreshHud();
            Coach();
        }

        private async Task OnHint()
        {
            if (_game == null || _finished || _board.IsAnimating) return;
            var level = _game;
            var move = await Task.Run(() => level.Hint());
            if (this == null || _game != level) return;
            if (!move.HasValue)
            {
                ShowStuck(noMoves: !_game.HasMove).Forget();
                return;
            }
            if (!await App.UseHelperAsync(HueIds.Hint, HueApp.HintPlacement)) return;
            if (this == null || _game != level) return;
            _game.CountAssist();
            _board.ShowHint(move.Value.from, move.Value.to);
            RefreshHud();
        }

        private async Task OnAddTube() => await AddTubeAsync();

        /// <summary>Adds an empty tube, paid with one of the player's tubes or a rewarded video. Also used by <see cref="StuckView"/>.</summary>
        public async Task<bool> AddTubeAsync()
        {
            if (_game == null || _finished || _board.IsAnimating) return false;
            if (!_game.CanAddTube)
            {
                HueToast.Show(L(HueStrings.TubeLimit));
                return false;
            }
            var game = _game;
            if (!await App.UseHelperAsync(HueIds.Tube, HueApp.ExtraTubePlacement)) return false;
            if (this == null || _game != game) return false;
            _game.AddTube();
            _board.Build(_game, App.Look);
            RefreshHud();
            return true;
        }

        private void OpenPause() => Navigation.ShowPopupAsync(HueViews.Pause, this).Forget();

        public override bool HandleBack()
        {
            OpenPause();
            return true;
        }

        public void GoHome()
        {
            _loadToken++;
            Navigation.ResetToAsync(HueViews.Main).Forget();
        }

        public PlayArgs Args => _args;

        // ---------------------------------------------------------------- tutorials

        private void ShowTutorials(LevelDef level)
        {
            string id = null, title = null, text = null, icon = null;
            var tutorials = Core.Tutorials;
            bool Need(string t) => !tutorials.IsCompleted(t);
            if (level.Mode == GameMode.Relax && level.Number == 1) { Coach(); return; }
            if (level.Mode == GameMode.Relax && level.Number == 2 && Need(HueApp.Tutorials.Tools))
                (id, title, text, icon) = (HueApp.Tutorials.Tools, HueStrings.TutToolsTitle, HueStrings.TutTools, HueIcons.Hint);
            else if (level.HasHidden && Need(HueApp.Tutorials.Hidden))
                (id, title, text, icon) = (HueApp.Tutorials.Hidden, HueStrings.TutHiddenTitle, HueStrings.TutHidden, HueIcons.Visibility);
            else if (level.Uses(TubeKind.Locked) && Need(HueApp.Tutorials.Locked))
                (id, title, text, icon) = (HueApp.Tutorials.Locked, HueStrings.TutLockedTitle, HueStrings.TutLocked, HueIcons.Lock);
            else if (level.Uses(TubeKind.Frozen) && Need(HueApp.Tutorials.Frozen))
                (id, title, text, icon) = (HueApp.Tutorials.Frozen, HueStrings.TutFrozenTitle, HueStrings.TutFrozen, HueIcons.Snow);
            else if (level.Uses(TubeKind.Restricted) && Need(HueApp.Tutorials.Restricted))
                (id, title, text, icon) = (HueApp.Tutorials.Restricted, HueStrings.TutRestrictedTitle, HueStrings.TutRestricted, HueIcons.Block);
            else if ((level.Uses(TubeKind.OutOnly) || level.Uses(TubeKind.InOnly)) && Need(HueApp.Tutorials.Valves))
                (id, title, text, icon) = (HueApp.Tutorials.Valves, HueStrings.TutValvesTitle, HueStrings.TutValves, HueIcons.ArrowUp);
            else if (level.Mode == GameMode.Challenge && Need(HueApp.Tutorials.Challenge))
                (id, title, text, icon) = (HueApp.Tutorials.Challenge, HueStrings.TutChallengeTitle, HueStrings.TutChallenge, HueIcons.Timer);
            else if (level.Mode == GameMode.Master && Need(HueApp.Tutorials.Master))
                (id, title, text, icon) = (HueApp.Tutorials.Master, HueStrings.TutMasterTitle, HueStrings.TutMaster, HueIcons.Premium);
            if (id == null) return;
            if (tutorials.TryStart(id)) tutorials.Advance(HueApp.Tutorials.Seen);
            Navigation.ShowPopupAsync(HueViews.Tutorial, new TutorialArgs { TitleKey = title, TextKey = text, Icon = icon }).Forget();
        }

        /// <summary>First level: step-by-step coach text and the next move highlighted.</summary>
        private void Coach()
        {
            bool guided = _args.Mode == GameMode.Relax && _args.Number == 1 && _game != null && _game.Status == HueStatus.Playing;
            _coach.gameObject.SetActive(guided);
            if (!guided)
            {
                if (_args.Number == 1 && _game != null && _game.Status == HueStatus.Won && Core.Tutorials.TryStart(HueApp.Tutorials.Basic))
                    Core.Tutorials.Advance(HueApp.Tutorials.Seen);
                return;
            }
            _coach.text = L(_game.Moves == 0 ? HueStrings.TutBasic1 : HueStrings.TutBasic2);
            var level = _game;
            Task.Run(() => level.Hint()).ContinueWith(t =>
            {
                if (t.Result.HasValue) Main(() => { if (_game == level && !_board.IsAnimating) _board.ShowHint(t.Result.Value.from, t.Result.Value.to); });
            });
        }

        private static readonly System.Collections.Generic.Queue<Action> MainQueue = new System.Collections.Generic.Queue<Action>();

        private static void Main(Action a)
        {
            lock (MainQueue) MainQueue.Enqueue(a);
        }

        private void LateUpdate()
        {
            lock (MainQueue)
                while (MainQueue.Count > 0)
                {
                    var a = MainQueue.Dequeue();
                    try { a(); } catch (Exception e) { Debug.LogException(e); }
                }
        }
    }
}
