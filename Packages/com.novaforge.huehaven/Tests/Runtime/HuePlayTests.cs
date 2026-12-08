using System.Collections;
using NovaForge.Core.Data;
using NovaForge.Core.Economy;
using NovaForge.HueHaven.Unity;
using NovaForge.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace NovaForge.HueHaven.PlayTests
{
    /// <summary>End to end on the real scene: boot, every screen and popup, a full solved level, restoration, themes.</summary>
    public class HuePlayTests
    {
        private const string ScenePath = "Assets/HueHaven/HueHaven.unity";

        [UnitySetUp]
        public IEnumerator Load()
        {
            HueApp.StorageOverride = new InMemorySaveStorage();
            MainMenuView.AutoOpenGift = false;
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            yield return SceneManager.LoadSceneAsync(ScenePath);
#endif
            yield return WaitUntil(() => HueApp.Instance != null && HueApp.Instance.IsReady, "core ready");
            var nav = UIManager.Instance.Navigation;
            yield return WaitUntil(() => nav.CurrentScreen == HueViews.Main && !nav.IsBusy, "main menu", 15f);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            HueApp.StorageOverride = null;
            MainMenuView.AutoOpenGift = true;
            if (HueApp.Instance != null) Object.Destroy(HueApp.Instance.gameObject);
            var game = SceneManager.GetSceneByPath(ScenePath);
            var empty = SceneManager.CreateScene("HueTestsEmpty" + Random.Range(0, 99999));
            SceneManager.SetActiveScene(empty);
            if (game.IsValid() && game.isLoaded) yield return SceneManager.UnloadSceneAsync(game);
            yield return null;
        }

        private static IEnumerator WaitUntil(System.Func<bool> condition, string what, float timeout = 10f)
        {
            float end = Time.realtimeSinceStartup + timeout;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail($"Timed out waiting for {what} (screen={UIManager.Instance?.Navigation.CurrentScreen}, busy={UIManager.Instance?.Navigation.IsBusy}, popups={UIManager.Instance?.Navigation.OpenPopupCount})");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator PlayLevel1_WithSolution_WinsAndPays()
        {
            var app = HueApp.Instance;
            var nav = UIManager.Instance.Navigation;
            long coins = app.Balance(HueIds.Coin);
            app.Play(GameMode.Relax, 1);
            yield return WaitUntil(() => GameplayView.Current != null && GameplayView.Current.Game != null && !nav.IsBusy, "level 1 loaded");
            var view = GameplayView.Current;
            var board = view.Board;
            foreach (var (from, to) in view.Game.Level.Solution)
            {
                yield return WaitUntil(() => !board.IsAnimating, "pour finished");
                board.Tap(from);
                yield return null;
                Assert.AreEqual(from, board.SelectedTube, "tube selected");
                board.Tap(to);
                yield return null;
            }
            yield return WaitUntil(() => nav.IsPopupOpen(HueViews.Victory), "victory popup", 15f);
            Assert.AreEqual(HueStatus.Won, view.Game.Status);
            Assert.AreEqual(1, app.Profile.RelaxReached);
            Assert.Greater(app.Balance(HueIds.Coin), coins);
            Assert.Greater(app.Balance(HueIds.Pigment), 0);
        }

        [UnityTest]
        public IEnumerator Pour_DestinationRisingLayers_HaveIncomingColour()
        {
            var app = HueApp.Instance;
            var nav = UIManager.Instance.Navigation;
            app.Play(GameMode.Relax, 1);
            yield return WaitUntil(() => GameplayView.Current != null && GameplayView.Current.Game != null && !nav.IsBusy, "level 1 loaded");
            var view = GameplayView.Current;
            var board = view.Board;
            var (from, to) = view.Game.Level.Solution[0];
            int oldTo = view.Game.Count(to);
            board.Tap(from);
            yield return null;
            board.Tap(to);
            // Mid-pour the destination shows its fill rising into layer oldTo: that slot must already hold the poured colour.
            yield return WaitUntil(() => board.Tubes[to].Fill > oldTo + 0.05f, "destination filling");
            var expected = board.LiquidColor(view.Game.ColorAt(to, oldTo));
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) expected = expected.linear;
            var shown = (Color)board.Tubes[to].material.GetVectorArray("_Colors")[oldTo];
            Assert.That(Vector4.Distance(shown, expected), Is.LessThan(0.01f), $"layer {oldTo} colour during pour: {shown} vs {expected}");
        }

        [UnityTest]
        public IEnumerator RapidTaps_DuringPours_AreQueued_AndWin()
        {
            var app = HueApp.Instance;
            var nav = UIManager.Instance.Navigation;
            app.Play(GameMode.Relax, 8);
            yield return WaitUntil(() => GameplayView.Current != null && GameplayView.Current.Game != null && !nav.IsBusy, "level 8 loaded");
            while (nav.OpenPopupCount > 0)
            {
                yield return nav.HandleBackAsync();
                yield return WaitUntil(() => !nav.IsBusy, "popup closed");
            }
            var view = GameplayView.Current;
            var board = view.Board;
            // Every move tapped on consecutive frames, never waiting for an animation to finish.
            foreach (var (from, to) in view.Game.Level.Solution)
            {
                board.Tap(from);
                board.Tap(to);
                yield return null;
            }
            Assert.IsTrue(board.IsAnimating, "pours are still playing");
            yield return WaitUntil(() => nav.IsPopupOpen(HueViews.Victory), "victory after queued pours", 30f);
            Assert.AreEqual(HueStatus.Won, view.Game.Status);
            Assert.AreEqual(view.Game.Level.Solution.Count, view.Game.Moves);
        }

        [UnityTest]
        public IEnumerator UndoRestartHintAndExtraTube_Work()
        {
            var app = HueApp.Instance;
            var nav = UIManager.Instance.Navigation;
            app.Play(GameMode.Relax, 1);
            yield return WaitUntil(() => GameplayView.Current != null && GameplayView.Current.Game != null && !nav.IsBusy, "level loaded");
            var view = GameplayView.Current;
            var (from, to) = view.Game.Level.Solution[0];
            view.Board.Tap(from);
            yield return null;
            view.Board.Tap(to);
            yield return WaitUntil(() => !view.Board.IsAnimating, "pour");
            Assert.AreEqual(1, view.Game.Moves);
            Assert.IsTrue(view.Game.Undo());
            view.Board.Sync();
            Assert.AreEqual(0, view.Game.Moves);
            int tubes = view.Game.TubeCount;
            long tubeItems = app.Balance(HueIds.Tube);
            Assert.IsTrue(view.Game.AddTube());
            view.Board.Build(view.Game, app.Look);
            Assert.AreEqual(tubes + 1, view.Board.Tubes.Count);
            Assert.AreEqual(tubeItems, app.Balance(HueIds.Tube), "direct AddTube on the game does not spend items");
            view.Restart();
            Assert.AreEqual(tubes, view.Game.TubeCount, "restart drops extra tubes");
        }

        [UnityTest]
        public IEnumerator Gameplay_HasNoUndoOrRestart_StuckPopupAddsTube()
        {
            var app = HueApp.Instance;
            var nav = UIManager.Instance.Navigation;
            app.Play(GameMode.Relax, 3);
            yield return WaitUntil(() => GameplayView.Current != null && GameplayView.Current.Game != null && !nav.IsBusy, "level loaded");
            var view = GameplayView.Current;
            while (nav.OpenPopupCount > 0) { yield return nav.HandleBackAsync(); yield return WaitUntil(() => !nav.IsBusy, "popup closed"); }
            Transform tools = null;
            foreach (var tr in view.GetComponentsInChildren<Transform>(true)) if (tr.name == "Tools") tools = tr;
            Assert.IsNotNull(tools);
            Assert.AreEqual(2, tools.childCount, "only hint and tube tools");

            int tubes = view.Game.TubeCount;
            long owned = app.Balance(HueIds.Tube);
            NovaForge.Unity.NovaForgeApp.Core.Economy.Apply(new EconomyTransaction("test_tube", "test").Credit(HueIds.Tube, 1));
            nav.ShowPopupAsync(HueViews.Stuck, new StuckArgs { Game = view, NoMoves = true }, dismissible: false);
            yield return WaitUntil(() => nav.IsPopupOpen(HueViews.Stuck) && !nav.IsBusy, "stuck popup");
            var t = view.AddTubeAsync();
            yield return WaitUntil(() => t.IsCompleted, "add tube");
            Assert.IsTrue(t.Result);
            Assert.AreEqual(tubes + 1, view.Game.TubeCount);
            Assert.AreEqual(owned, app.Balance(HueIds.Tube), "owned tube spent");
            yield return nav.HandleBackAsync();
            yield return WaitUntil(() => !nav.IsPopupOpen(HueViews.Stuck) && !nav.IsBusy, "back restarts");
            Assert.AreEqual(tubes, view.Game.TubeCount, "back on a no-moves popup starts the level over");
        }

        [UnityTest]
        public IEnumerator EveryScreenAndPopup_Opens()
        {
            var nav = UIManager.Instance.Navigation;
            string[] screens = { HueViews.Modes, HueViews.WorldMap, HueViews.Daily, HueViews.Collection, HueViews.Rewards,
                HueViews.Achievements, HueViews.Shop, HueViews.Stats };
            foreach (var id in screens)
            {
                var push = nav.PushScreenAsync(id);
                yield return WaitUntil(() => push.IsCompleted, "push " + id);
                Assert.IsNull(push.Exception, id + ": " + push.Exception?.GetBaseException());
                Assert.AreEqual(id, nav.CurrentScreen);
                yield return null;
                nav.PopScreenAsync();
                yield return WaitUntil(() => nav.CurrentScreen == HueViews.Main && !nav.IsBusy, "back from " + id);
            }
            nav.PushScreenAsync(HueViews.Levels, GameMode.Relax);
            yield return WaitUntil(() => nav.CurrentScreen == HueViews.Levels && !nav.IsBusy, "levels");
            nav.PushScreenAsync(HueViews.World, "garden");
            yield return WaitUntil(() => nav.CurrentScreen == HueViews.World && !nav.IsBusy, "world");
            foreach (var id in new[] { HueViews.Settings, HueViews.Language, HueViews.Tutorial })
            {
                nav.ShowPopupAsync(id);
                yield return WaitUntil(() => nav.IsPopupOpen(id) && !nav.IsBusy, id);
                yield return nav.HandleBackAsync();
                yield return WaitUntil(() => !nav.IsPopupOpen(id) && !nav.IsBusy, "close " + id);
            }
        }

        [UnityTest]
        public IEnumerator Restoration_SpendsPigment_AndThemeSwitchRebuilds()
        {
            var app = HueApp.Instance;
            var nav = UIManager.Instance.Navigation;
            var garden = HueWorlds.All[0];
            int cost = HueWorlds.NextCost(app.Profile, garden);
            NovaForge.Unity.NovaForgeApp.Core.Economy.Apply(new EconomyTransaction("test_pigment", "test").Credit(HueIds.Pigment, cost));
            nav.PushScreenAsync(HueViews.World, garden.Id);
            yield return WaitUntil(() => nav.CurrentScreen == HueViews.World && !nav.IsBusy, "world");
            Assert.IsTrue(app.TryRestore(garden));
            Assert.AreEqual(1, HueWorlds.Restored(app.Profile, garden));
            Assert.AreEqual(0, app.Balance(HueIds.Pigment));
            Assert.IsFalse(app.TryRestore(garden), "no pigment left");
            app.SetDark(true);
            yield return null;
            Assert.IsTrue(HueUI.S.Dark);
            app.SetDark(false);
            yield return null;
            Assert.IsFalse(HueUI.S.Dark);
        }
    }
}
