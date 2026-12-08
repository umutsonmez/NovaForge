using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace NovaForge.HueHaven.Tests
{
    public class HueMetaTests
    {
        [Test]
        public void StringsAreUniqueAndTranslated()
        {
            var seen = new HashSet<string>();
            foreach (var (key, en, tr) in HueStrings.All)
            {
                Assert.IsTrue(seen.Add(key), "duplicate key " + key);
                Assert.IsFalse(string.IsNullOrWhiteSpace(en), key);
                Assert.IsFalse(string.IsNullOrWhiteSpace(tr), key);
                Assert.AreEqual(Placeholders(en), Placeholders(tr), "placeholders differ: " + key);
            }
            foreach (var w in HueWorlds.All)
            {
                Assert.IsNotNull(HueStrings.Get("en", HueStrings.WorldName(w.Id)), w.Id);
                Assert.IsNotNull(HueStrings.Get("tr", HueStrings.WorldDesc(w.Id)), w.Id);
                foreach (var s in w.Stages) Assert.IsNotNull(HueStrings.Get("tr", HueStrings.StageName(w.Id, s)), s);
            }
            foreach (var c in HueCosmetics.All) Assert.IsNotNull(HueStrings.Get("tr", HueStrings.CosmeticName(c.Id)), c.Id);
            foreach (var e in HueEvents.All) Assert.IsNotNull(HueStrings.Get("tr", HueStrings.EventName(e.Id)), e.Id);
            foreach (CosmeticSlot s in Enum.GetValues(typeof(CosmeticSlot))) Assert.IsNotNull(HueStrings.Get("en", HueStrings.SlotName(s)));
            foreach (Rarity r in Enum.GetValues(typeof(Rarity))) Assert.IsNotNull(HueStrings.Get("en", HueStrings.RarityName(r)));
            var tables = HueStrings.AsJsonTables().ToList();
            Assert.AreEqual(2, tables.Count);
            var trJson = Newtonsoft.Json.Linq.JObject.Parse(tables[1].Value);
            Assert.AreEqual("Renk Bahçesi", (string)trJson[HueStrings.AppName]);
        }

        private static string Placeholders(string s) =>
            string.Join(",", System.Text.RegularExpressions.Regex.Matches(s, @"\{\d\}").Select(m => m.Value).OrderBy(x => x));

        [Test]
        public void CosmeticsHaveStartersAndUnlockSources()
        {
            foreach (CosmeticSlot slot in Enum.GetValues(typeof(CosmeticSlot)))
                Assert.AreEqual(1, HueCosmetics.InSlot(slot).Count(c => c.Starter), slot.ToString());
            foreach (var c in HueCosmetics.All)
            {
                if (c.Starter) Assert.AreEqual(0, c.Price);
                else if (c.UnlockedBy == null) Assert.Greater(c.Price, 0, c.Id);
            }
            foreach (var e in HueEvents.All) Assert.IsNotNull(HueCosmetics.Find(e.Reward), e.Reward);
        }

        [Test]
        public void ProfileNormalizeEquipsStarters()
        {
            var p = new HueProfile { Owned = null, Equipped = null };
            p.Normalize();
            foreach (CosmeticSlot slot in Enum.GetValues(typeof(CosmeticSlot)))
                Assert.AreEqual(HueCosmetics.Starter(slot).Id, p.EquippedId(slot));
            Assert.IsFalse(p.Equip("bottle.flask"), "cannot equip what you do not own");
            p.Owned.Add("bottle.flask");
            Assert.IsTrue(p.Equip("bottle.flask"));
            p.Equipped["Palette"] = "bottle.flask"; // wrong slot after a bad save
            p.Normalize();
            Assert.AreEqual("palette.classic", p.EquippedId(CosmeticSlot.Palette));
        }

        [Test]
        public void ProgressUnlocksNextLevelAndKeepsBests()
        {
            var p = new HueProfile();
            p.Normalize();
            Assert.IsTrue(p.IsUnlocked(GameMode.Relax, 1));
            Assert.IsFalse(p.IsUnlocked(GameMode.Relax, 2));
            var l = HueLevels.Get(GameMode.Relax, 1);
            Assert.IsTrue(p.RecordWin(l, 2, 9, 40));
            Assert.IsFalse(p.RecordWin(l, 3, 12, 30));
            Assert.AreEqual(3, p.Stars(l.Id));
            Assert.AreEqual(9, p.Levels[l.Id].BestMoves);
            Assert.AreEqual(30, p.Levels[l.Id].BestSeconds);
            Assert.IsTrue(p.IsUnlocked(GameMode.Relax, 2));
        }

        [Test]
        public void DailyStreakFollowsCalendar()
        {
            var p = new HueProfile();
            Assert.IsTrue(p.CompleteDaily(20261231));
            Assert.IsFalse(p.CompleteDaily(20261231));
            Assert.IsTrue(p.CompleteDaily(20270101));
            Assert.AreEqual(2, p.DailyStreak);
            Assert.AreEqual(2, p.CurrentStreak(20270102));
            Assert.AreEqual(0, p.CurrentStreak(20270103), "missed a day");
            Assert.IsTrue(p.CompleteDaily(20270103));
            Assert.AreEqual(1, p.DailyStreak);
            Assert.AreEqual(2, p.DailyBestStreak);
            Assert.AreEqual(20260228, HueProfile.PreviousDay(20260301));
        }

        [Test]
        public void WorldsOpenInOrderAndCostsGrow()
        {
            var p = new HueProfile();
            var garden = HueWorlds.All[0];
            var greenhouse = HueWorlds.All[1];
            Assert.IsTrue(HueWorlds.IsUnlocked(p, garden));
            Assert.IsFalse(HueWorlds.IsUnlocked(p, greenhouse));
            Assert.IsFalse(HueWorlds.Restore(p, greenhouse));
            int last = 0;
            for (int i = 0; i < garden.Stages.Length; i++)
            {
                int cost = HueWorlds.NextCost(p, garden);
                Assert.Greater(cost, last);
                last = cost;
                Assert.IsTrue(HueWorlds.Restore(p, garden));
            }
            Assert.IsTrue(HueWorlds.IsComplete(p, garden));
            Assert.AreEqual(0, HueWorlds.NextCost(p, garden));
            Assert.IsTrue(HueWorlds.IsUnlocked(p, greenhouse));
            Assert.AreSame(greenhouse, HueWorlds.Current(p));
            Assert.Greater(greenhouse.TotalCost, garden.TotalCost);
        }

        [Test]
        public void SeasonalEventsWrapNewYear()
        {
            var winter = HueEvents.All[0];
            Assert.AreSame(winter, HueEvents.Active(new DateTime(2026, 12, 7)));
            Assert.AreSame(winter, HueEvents.Active(new DateTime(2027, 1, 10)));
            Assert.AreEqual("winter.2026", winter.Key(new DateTime(2027, 1, 10)));
            Assert.AreEqual(HueEvents.LevelNumber(winter, new DateTime(2026, 12, 7), 3), HueEvents.LevelNumber(winter, new DateTime(2027, 1, 10), 3));
            Assert.IsNull(HueEvents.Active(new DateTime(2026, 6, 1)));
            var lvl = HueLevels.Get(GameMode.Event, HueEvents.LevelNumber(winter, new DateTime(2026, 12, 7), 9));
            Assert.AreEqual(HueStatus.Playing, new HueGame(lvl).Status);
        }

        [Test]
        public void RewardsPayMoreForFirstClears()
        {
            var l = HueLevels.Get(GameMode.Relax, 5);
            Assert.Greater(HueRewards.Coins(l, 3, true), HueRewards.Coins(l, 3, false));
            Assert.Greater(HueRewards.Pigment(l, 3, true), HueRewards.Pigment(l, 1, true));
            Assert.Greater(HueRewards.Pigment(l, 1, false), 0);
        }
    }
}
