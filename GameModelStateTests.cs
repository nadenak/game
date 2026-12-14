using System;
using Game.Models;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture]
    public class GameModelStateTests
    {
        private FakeRecordStorage storage;
        private GameModel model;

        [SetUp]
        public void SetUp()
        {
            storage = new FakeRecordStorage();
            model = new GameModel(new Random(1), storage);
        }

        [Test]
        public void ShouldMoveItemsOnlyAfterStart()
        {
            var itemBeforeStart = TestHelper.CreateItem(0, 100, ItemType.Clothes);
            TestHelper.AddItem(model, itemBeforeStart);

            model.Update();

            Assert.That(itemBeforeStart.Y, Is.EqualTo(100));

            model.Start();
            var itemAfterStart = TestHelper.CreateItem(0, 100, ItemType.Clothes);
            TestHelper.AddItem(model, itemAfterStart);

            model.Update();

            Assert.That(itemAfterStart.Y, Is.EqualTo(104));
        }

        [Test]
        public void ShouldFreezeOnPause()
        {
            model.Start();
            var item = TestHelper.CreateItem(0, 100, ItemType.Clothes);
            TestHelper.AddItem(model, item);

            model.TogglePause();
            model.Update();
            Assert.That(item.Y, Is.EqualTo(100));

            model.TogglePause();
            model.Update();
            Assert.That(item.Y, Is.EqualTo(104));
        }

        [Test]
        public void ShouldOpenAndCloseScreens()
        {
            model.OpenRules();
            Assert.That(model.IsRulesScreenOpen, Is.True);

            model.OpenChoice();
            Assert.That(model.IsChoiceScreenOpen, Is.True);
            Assert.That(model.IsRulesScreenOpen, Is.False);

            model.GoBack();
            Assert.That(model.IsChoiceScreenOpen, Is.False);

            model.Start();
            model.OpenRules();
            Assert.That(model.IsRulesScreenOpen, Is.False);
        }

        [Test]
        public void ShouldSelectDollAndWardrobe()
        {
            model.SelectDoll(2);
            model.SelectWardrobe(1);

            Assert.That(model.SelectedDoll, Is.EqualTo(2));
            Assert.That(model.SelectedWardrobe, Is.EqualTo(1));

            model.Start();
            model.SelectDoll(0);
            model.SelectWardrobe(0);

            Assert.That(model.SelectedDoll, Is.EqualTo(2));
            Assert.That(model.SelectedWardrobe, Is.EqualTo(1));
        }

        [Test]
        public void ShouldIgnoreWrongSelection()
        {
            model.SelectDoll(1);
            model.SelectWardrobe(1);

            model.SelectDoll(-1);
            model.SelectDoll(GameModel.DollCount);
            model.SelectWardrobe(-1);
            model.SelectWardrobe(GameModel.WardrobeCount);

            Assert.That(model.SelectedDoll, Is.EqualTo(1));
            Assert.That(model.SelectedWardrobe, Is.EqualTo(1));
        }

        [Test]
        public void ShouldKeepSelectionOnNewGame()
        {
            model.SelectDoll(2);
            model.SelectWardrobe(1);
            model.Start();
            TestHelper.LoseAllLives(model);

            model.Start();

            Assert.That(model.SelectedDoll, Is.EqualTo(2));
            Assert.That(model.SelectedWardrobe, Is.EqualTo(1));
        }

        [TestCase(20, 5)]
        [TestCase(1000, 20)]
        public void ShouldIncreaseSpeedWithScore(int score, int expectedSpeed)
        {
            model.Start();
            TestHelper.CatchItem(model, ItemType.Clothes, score);
            var item = TestHelper.CreateItem(0, 100, ItemType.Clothes);
            TestHelper.AddItem(model, item);

            model.Update();

            Assert.That(item.Y, Is.EqualTo(100 + expectedSpeed));
        }

        [Test]
        public void ShouldSpawnMoreOftenWhenFaster()
        {
            model.Start();
            var slowSteps = CountStepsUntilItemAppears();

            TestHelper.CatchItem(model, ItemType.Clothes, 1000);
            var fastSteps = CountStepsUntilItemAppears();

            Assert.That(fastSteps, Is.LessThan(slowSteps));
        }

        [Test]
        public void ShouldEndGameWithoutLives()
        {
            model.Start();

            TestHelper.LoseAllLives(model);

            Assert.That(model.Lives, Is.EqualTo(0));
            Assert.That(model.IsGameOver, Is.True);
            Assert.That(model.IsRunning, Is.False);
        }

        [Test]
        public void ShouldStartNewGameFromScratch()
        {
            model.Start();
            TestHelper.CatchItem(model, ItemType.Clothes, 5);
            TestHelper.LoseAllLives(model);

            model.Start();

            Assert.That(model.IsRunning, Is.True);
            Assert.That(model.IsGameOver, Is.False);
            Assert.That(model.Score, Is.EqualTo(0));
            Assert.That(model.Lives, Is.EqualTo(GameModel.MaxLives));
            Assert.That(model.Items, Is.Empty);
        }

        [Test]
        public void ShouldSaveNewRecord()
        {
            storage.Record = 5;
            model = TestHelper.CreateStartedModel(storage);
            TestHelper.CatchItem(model, ItemType.Clothes, 7);

            TestHelper.LoseAllLives(model);

            Assert.That(model.IsNewRecord, Is.True);
            Assert.That(model.Record, Is.EqualTo(7));
            Assert.That(storage.Record, Is.EqualTo(7));
            Assert.That(storage.SaveCount, Is.EqualTo(1));
        }

        [Test]
        public void ShouldKeepRecordWhenScoreIsLower()
        {
            storage.Record = 10;
            model = TestHelper.CreateStartedModel(storage);
            TestHelper.CatchItem(model, ItemType.Clothes, 7);

            TestHelper.LoseAllLives(model);

            Assert.That(model.IsNewRecord, Is.False);
            Assert.That(model.Record, Is.EqualTo(10));
            Assert.That(storage.SaveCount, Is.EqualTo(0));
        }

        private int CountStepsUntilItemAppears()
        {
            TestHelper.ClearItems(model);
            var steps = 0;
            while (model.Items.Count == 0 && steps < 1000)
            {
                model.Update();
                steps++;
            }

            return steps;
        }
    }
}
